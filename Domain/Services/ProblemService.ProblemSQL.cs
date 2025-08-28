using CleanBase.Core.Domain.Exceptions;
using Core.Clients;
using Core.Constants;
using Core.Enums;
using Core.ViewModels.Requests.Problem;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Domain.Services
{
    public partial class ProblemService
    {

        /// <summary>
        /// Creates a new schema in the Grade SQL Service.
        /// </summary>
        public async Task CreateSchemaAsync(ExcuteSQLRequest request)
        {
            ValidateRequest(request);

            var content = PrepareJsonContent(request);

            var response = await _gradeSQLClient.PostAsync("/api/database/create-schema", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Logger.Error("Failed to create schema. Response: {Error}", errorContent);
                throw new DomainException($"Failed to create schema for ProblemId: {request.ProblemId}", ErrorCode.BadRequest);
            }

            var currentProblem = await this.Repository.FindAsync(Guid.Parse(request.ProblemId)  );
            currentProblem.SQLCommand = request.SqlRaw;
            currentProblem.DataRecord = null;
            await this.Repository.UpdateAsync(currentProblem);

            await this.UnitOfWork.SaveChangesAsync();
        }

        /// <summary>
        /// Inserts data into the existing schema in the Grade SQL Service.
        /// </summary>
        public async Task InsertDataAsync(ExcuteSQLRequest request)
        {
            ValidateRequest(request);

            var content = PrepareJsonContent(request);

            var response = await _gradeSQLClient.PostAsync("/api/database/insert", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Logger.Error("Failed to insert data. Response: {Error}", errorContent);
                throw new DomainException($"Failed to insert data for ProblemId: {request.ProblemId}", ErrorCode.BadRequest);
            }

            var currentProblem = await this.Repository.FindAsync(Guid.Parse(request.ProblemId));
            currentProblem.DataRecord = request.SqlRaw;
            await this.Repository.UpdateAsync(currentProblem);

            await this.UnitOfWork.SaveChangesAsync();
        }

        /// <summary>
        /// Validates the SQL request for empty fields.
        /// </summary>
        private static void ValidateRequest(ExcuteSQLRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ProblemId))
            {
                throw new DomainException("ProblemId cannot be empty", ErrorCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.SqlRaw))
            {
                throw new DomainException("SQL statement cannot be empty", ErrorCode.BadRequest);
            }
        }

        /// <summary>
        /// Prepares the JSON content for HTTP requests.
        /// </summary>
        private static StringContent PrepareJsonContent(ExcuteSQLRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }
    }
}
