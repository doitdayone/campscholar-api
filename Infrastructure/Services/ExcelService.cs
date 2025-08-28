using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.Classroom;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;


namespace Infrastructure.Services
{
    public class ExcelService : IExcelService
    {
        private readonly ISmartLogger _logger;

        public ExcelService(ISmartLogger logger)
        {
            _logger = logger;
        }

        public async Task<List<CreateUserRequest>> GetUsersFromExcelFileAsync(IFormFile file)
        {
            try
            {
                ValidateExcelFile(file);

                List<CreateUserRequest> datas = new List<CreateUserRequest>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    datas = ParseExcelFileToUsers(stream);

                    return datas;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(GetUsersFromExcelFileAsync));
                throw;
            }

            List<CreateUserRequest> ParseExcelFileToUsers(MemoryStream stream)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                var datas = new List<CreateUserRequest>();

                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                    ValidateExcelWorksheet(worksheet);

                    var rowCount = worksheet!.Dimension.Rows;
                    var columnCount = worksheet.Dimension.Columns;

                    if (columnCount < 4)
                        throw new DomainException("The worksheet must have at least 4 columns: Name, Code, Email and Role",
                                                        errorCode: ErrorCode.BadRequest,
                                                        httpCode: 400);

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var name = worksheet.Cells[row, 1].Text.Trim();
                        var code = worksheet.Cells[row, 2].Text.Trim().ToUpper();
                        var email = worksheet.Cells[row, 3].Text.Trim();
                        var role = worksheet.Cells[row, 4].Text.Trim();

                        if (!string.IsNullOrWhiteSpace(name) &&
                            !string.IsNullOrWhiteSpace(code) &&
                            !string.IsNullOrWhiteSpace(email) &&
                            Enum.TryParse<UserRole>(role, out var roleEnum))
                        {
                            datas.Add(new CreateUserRequest(name, code, email, roleEnum));
                        }
                        else
                        {
                            throw new DomainException($"Row {row} contains invalid or empty values.",
                                                        errorCode: ErrorCode.BadRequest,
                                                        httpCode: 400);
                        }
                    }
                }

                return datas;
            }
        }

        public byte[] CreateExcelFileWithPassword(IEnumerable<CreateUserRequest> userResults)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("User Results");

                // Add Title
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Code";
                worksheet.Cells[1, 3].Value = "Email";
                worksheet.Cells[1, 4].Value = "Role";
                worksheet.Cells[1, 5].Value = "Password";

                var row = 2;

                // Fill data into Excel
                foreach (var result in userResults)
                {
                    worksheet.Cells[row, 1].Value = result.Name;
                    worksheet.Cells[row, 2].Value = result.Code;
                    worksheet.Cells[row, 3].Value = result.Email;
                    worksheet.Cells[row, 4].Value = result.Role;
                    worksheet.Cells[row, 5].Value = result.InitialPassword;
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                return package.GetAsByteArray();
            }
        }

        public async Task<List<string>> GetStudentEmailsFromExcelFileAsync(IFormFile file)
        {
            try
            {
                ValidateExcelFile(file);

                List<string> datas;

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    datas = ParseExcelFileToStudents(stream);

                    return datas;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message, nameof(GetStudentEmailsFromExcelFileAsync));
                throw;
            }

            List<string> ParseExcelFileToStudents(MemoryStream stream)
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                var studentEmailsToImport = new List<string>();

                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                    ValidateExcelWorksheet(worksheet);

                    var rowCount = worksheet!.Dimension.Rows;
                    var columnCount = worksheet.Dimension.Columns;

                    if (columnCount < 1)
                        throw new DomainException("The worksheet must have at least 1 columns: Email",
                                                        errorCode: ErrorCode.BadRequest,
                                                        httpCode: 400);

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var email = worksheet.Cells[row, 1].Text.Trim();

                        if (!string.IsNullOrWhiteSpace(email))
                        {
                            studentEmailsToImport.Add(email);
                        }
                        else
                        {
                            throw new DomainException($"Row {row} contains invalid or empty values.",
                                                        errorCode: ErrorCode.BadRequest,
                                                        httpCode: 400);
                        }
                    }
                }

                return studentEmailsToImport;
            }
        }

        private static void ValidateExcelFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new DomainException("No file provided.", ErrorCode.BadRequest);

            // Validate file extension
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (fileExtension != ".xlsx" && fileExtension != ".xls")
                throw new DomainException("Invalid file type. Please upload an Excel file.", ErrorCode.BadRequest);
        }

        private static void ValidateExcelWorksheet(ExcelWorksheet? worksheet)
        {
            if (worksheet == null || worksheet.Dimension == null)
                throw new DomainException("The Excel file is empty or invalid.", errorCode: ErrorCode.ObjectEmpty, httpCode: 400);
        }

        public byte[] ExportClassroomScores(string className, List<TopicScoreResponse> topicScores)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                foreach (var topic in topicScores)
                {
                    var worksheet = package.Workbook.Worksheets.Add(topic.TopicName);

                    worksheet.Cells[1, 1].Value = "Student Code";
                    worksheet.Cells[1, 2].Value = "Student Name";

                    var problemHeaders = topic.StudentScores.FirstOrDefault()?.Scores.Select((p, index) => new { Index = index + 3, Name = p.ProblemName }).ToList();
                    int colIndex = 3;

                    foreach (var problem in problemHeaders!)
                    {
                        worksheet.Cells[1, problem.Index].Value = problem.Name;
                    }

                    int scoreColIndex = colIndex + problemHeaders.Count;
                    worksheet.Cells[1, scoreColIndex].Value = "Total Score (Raw)";
                    worksheet.Cells[1, scoreColIndex + 1].Value = "Score (10)";
                    worksheet.Cells[1, scoreColIndex + 2].Value = "Progress (%)";

                    int row = 2;
                    foreach (var student in topic.StudentScores)
                    {
                        worksheet.Cells[row, 1].Value = student.StudentCode;
                        worksheet.Cells[row, 2].Value = student.StudentName;

                        for (int i = 0; i < student.Scores.Count; i++)
                        {
                            worksheet.Cells[row, 3 + i].Value = $"{student.Scores[i].ScoreEarned} / {student.Scores[i].MaxScore}";
                        }

                        worksheet.Cells[row, scoreColIndex].Value = student.TotalScore;
                        worksheet.Cells[row, scoreColIndex + 1].Value = student.ScoreOutOf10;
                        worksheet.Cells[row, scoreColIndex + 2].Value = student.Progress;

                        row++;
                    }

                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                }

                return package.GetAsByteArray();
            }
        }

    }
}
