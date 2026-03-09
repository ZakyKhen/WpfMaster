using Xunit;
using WpfMaster.App.Services;
using WpfMaster.App.Models;
using System.Text.Json;
using System.Threading.Tasks;

namespace WpfMaster.Tests
{
    public class ApiServiceTests
    {
        [Fact]
        public async Task GetSocialLoginUrlAsync_ReturnsValidUrl()
        {
            // Arrange
            var apiService = new ApiService();
            var provider = "google";

            // Act
            var url = await apiService.GetSocialLoginUrlAsync(provider);

            // Assert
            Assert.NotNull(url);
            Assert.Contains("supabase.co", url);
            Assert.Contains("provider=google", url);
            Assert.Contains("redirect_to", url);
        }

        [Fact]
        public void AdminUserDto_DeserializesClassIdAndClassName_FromJson()
        {
            // Simulates API response with class association
            var json = """{"id":1,"username":"student1","email":"s@x.com","roleId":3,"role":"User","classId":5,"className":"כיתה א׳","createdAt":"2026-03-01T12:00:00Z"}""";
            var dto = JsonSerializer.Deserialize<AdminUserDto>(json);
            Assert.NotNull(dto);
            Assert.Equal(5, dto.ClassId);
            Assert.Equal("כיתה א׳", dto.ClassName);
        }

        [Fact]
        public void AdminUserDto_DeserializesNullClass_FromJson()
        {
            var json = """{"id":2,"username":"teacher1","email":"t@x.com","roleId":2,"role":"Teacher","classId":null,"className":null,"createdAt":"2026-03-01T12:00:00Z"}""";
            var dto = JsonSerializer.Deserialize<AdminUserDto>(json);
            Assert.NotNull(dto);
            Assert.Null(dto.ClassId);
            Assert.Null(dto.ClassName);
        }
    }
}
