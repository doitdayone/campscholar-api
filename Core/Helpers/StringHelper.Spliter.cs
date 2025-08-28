namespace Core.Helpers
{
    public static partial class StringHelper
    {
        public static List<string> StringToList(string data)
        {
            return string.IsNullOrEmpty(data) ? new List<string>() : data.Split(',').ToList();
        }

        public static string ListToString(List<string> data)
        {
            return string.Join(",", data);
        }
    }
}
