using Xunit;
using WpfMaster.App.Helpers;

namespace WpfMaster.Tests
{
    /// <summary>בדיקות יחידה לכניסה חיצונית — חילוץ access_token מה-URL.</summary>
    public class ExternalLoginTests
    {
        [Fact]
        public void ExtractAccessToken_FromCallbackUrl_ReturnsToken()
        {
            var url = "http://localhost:5261/api/auth/callback#access_token=eyJ123&refresh_token=abc&expires_in=3600";
            var token = UrlTokenExtractor.ExtractAccessToken(url);
            Assert.NotNull(token);
            Assert.Equal("eyJ123", token);
        }

        [Fact]
        public void ExtractAccessToken_NoFragment_ReturnsNull()
        {
            var url = "http://localhost:5261/api/auth/callback";
            var token = UrlTokenExtractor.ExtractAccessToken(url);
            Assert.Null(token);
        }

        [Fact]
        public void ExtractAccessToken_FragmentWithoutToken_ReturnsNull()
        {
            var url = "http://localhost:5261/api/auth/callback#refresh_token=abc";
            var token = UrlTokenExtractor.ExtractAccessToken(url);
            Assert.Null(token);
        }

        [Fact]
        public void ExtractAccessToken_EmptyUrl_ReturnsNull()
        {
            Assert.Null(UrlTokenExtractor.ExtractAccessToken(""));
        }

        [Fact]
        public void ExtractAccessToken_RealisticSupabaseUrl_ExtractsToken()
        {
            var url = "https://xxx.supabase.co/auth/v1/callback#access_token=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.xxx&refresh_token=yyy";
            var token = UrlTokenExtractor.ExtractAccessToken(url);
            Assert.NotNull(token);
            Assert.StartsWith("eyJ", token);
        }
    }
}
