namespace Core.Helpers
{
    public static class PathHelper
    {
        public static void EnsureDirExists(string dir)
        {
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }

        public static string ParseToMdFileName(string name)
        {
            return string.Format("{0}.md", name);
        }

        public static async Task WriteAllBytesAsync(string dest, byte[] data)
        {
            EnsureDirExists(Path.GetDirectoryName(dest));
            await File.WriteAllBytesAsync(dest, data).ConfigureAwait(false);
        }
    }
}
