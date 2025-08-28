namespace Core.Constants
{
    public static class Languages
    {
        public static readonly string VI_VN = "vi-vn";
        public static readonly string EN_US = "en-us";

        public static readonly HashSet<string> SupportLangs = new HashSet<string>()
        {
            VI_VN,
            EN_US
        };

        public static bool IsSupported(string langCode)
        {
            return SupportLangs.Contains(langCode);
        }
    }
}
