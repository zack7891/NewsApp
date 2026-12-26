namespace NewsApp
{
    public static partial class Settings
    {
        // The key lives in Settings.Local.cs, which git ignores.
        // Copy Settings.Local.cs.example to Settings.Local.cs and add your NewsAPI key.
        static partial void LoadNewsApiKey(ref string key);

        public static string NewsApiKey
        {
            get
            {
                string key = string.Empty;
                LoadNewsApiKey(ref key);
                return key;
            }
        }
    }
}
