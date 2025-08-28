namespace Core.IdentityServer.Constants.Authorization
{
    public static class ApiScope
    {
        public const string Read = $"{ApiResource.User}_read";
        public const string Write = $"{ApiResource.User}_write";
        public const string Update = $"{ApiResource.User}_update";
        public const string Delete = $"{ApiResource.User}_delete";

        public const string AdminRead = $"{ApiResource.Admin}_read";
        public const string AdminWrite = $"{ApiResource.Admin}_write";
        public const string AdminUpdate = $"{ApiResource.Admin}_update";
        public const string AdminDelete = $"{ApiResource.Admin}_delete";

        public const string InstructorRead = $"{ApiResource.Instructor}_read";
        public const string InstructorWrite = $"{ApiResource.Instructor}_write";
        public const string InstructorUpdate = $"{ApiResource.Instructor}_update";
        public const string InstructorDelete = $"{ApiResource.Instructor}_delete";

        public const string SupporterRead = $"{ApiResource.Supporter}_read";
        public const string SupporterWrite = $"{ApiResource.Supporter}_write";
        public const string SupporterUpdate = $"{ApiResource.Supporter}_update";
        public const string SupporterDelete = $"{ApiResource.Supporter}_delete";

        public const string UpdateProfilePassword = $"{ApiResource.User}_update_profile_password";

    }
}