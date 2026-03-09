namespace WpfMaster.App.Helpers
{
    public static class UrlTokenExtractor
    {
        public static string? ExtractAccessToken(string url)
        {
            var idx = url.IndexOf('#');
            if (idx < 0) return null;
            var fragment = url[(idx + 1)..];
            foreach (var pair in fragment.Split('&'))
            {
                var kv = pair.Split('=', 2);
                if (kv.Length == 2 && kv[0] == "access_token") return kv[1];
            }
            return null;
        }
    }
}
