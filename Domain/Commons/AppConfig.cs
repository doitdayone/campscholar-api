namespace Domain.Commons
{
    public class StorageConfig
    {
        public const string SectionKey = "StorageConfig";
        public required Container Container { get; set; }
    }

    public class Container
    {
        public required string Problems { get; set; }
        public required string Avatars { get; set; }
    }
}