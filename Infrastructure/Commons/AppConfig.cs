namespace Infrastructure.Commons
{
    public class AppConfig
    {
        public EmailServiceConfig EmailServiceConfig { get; set; }
        public FrontendConfig FrontendConfig { get; set; }
        public JwtConfig JwtConfig { get; set; }
    }

    public class ExternalClient
    {
        public required string InternalSecret { get; set; }
        public required string ExternalClientId { get; set; }
        public required string ExternalClientSecret { get; set; }
        public required string RedirectUri { get; set; }
        public required string PostLogoutRedirectUri { get; set; }
        public required string AllowedCorsOrigin { get; set; }
    }

    public class EmailServiceConfig
    {
        public required string ConnectionString { get; set; }
        public required string Sender { get; set; }
    }

    public class FrontendConfig
    {
        public string Url { get; set; }
    }

    public class JwtConfig
    {
        public required string SigningKey { get; set; }
        public required string Issuer { get; set; }
        public required string Audience { get; set; }
        public string Modulus { get; set; }
        public string Exponent { get; set; }
        public int TokenExpirationInMinutes { get; set; }
    }

    public class MinIOConfig
    {
        public const string SectionKey = "MinIOConfig";
        public required string EndPoint { get; set; }
        public required string AccessKey { get; set; }
        public required string SecretKey { get; set; }
        public bool UseSSL { get; set; }
    }

    public class InternalClientConfig
    {
        public const string SectionKey = "InternalClientConfig";
        public required GenerateTestCaseApiOptions GenerateTestCaseApiOptions { get; set; }
        public required GradeSubmissionApiOptions GradeSubmissionApiOptions { get; set; }
        public required GradeSQLSubmissionApiOptions GradeSQLSubmissionApiOptions { get; set; }
    }

    public class GenerateTestCaseApiOptions
    {
        public required string ApiBaseUrl { get; set; }
    }

    public class GradeSubmissionApiOptions
    {
        public required string ApiBaseUrl { get; set; }
    }
    public class GradeSQLSubmissionApiOptions
    {
        public required string ApiBaseUrl { get; set; }
    }
}