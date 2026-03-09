using System.Globalization;
using System.Windows;
using System.Windows.Media;
using FluentAssertions;
using WpfMaster.Demo.Converters;

namespace WpfMaster.Tests.Converters
{
    public class BoolToVisibilityConverterTests
    {
        private readonly BoolToVisibilityConverter _conv = new();

        [Fact] public void True_ReturnsVisible()   => _conv.Convert(true,  null!, null!, CultureInfo.InvariantCulture).Should().Be(Visibility.Visible);
        [Fact] public void False_ReturnsCollapsed() => _conv.Convert(false, null!, null!, CultureInfo.InvariantCulture).Should().Be(Visibility.Collapsed);
        [Fact] public void Null_ReturnsCollapsed()  => _conv.Convert(null!, null!, null!, CultureInfo.InvariantCulture).Should().Be(Visibility.Collapsed);
    }

    public class InverseBoolToVisibilityConverterTests
    {
        private readonly InverseBoolToVisibilityConverter _conv = new();

        [Fact] public void True_ReturnsCollapsed() => _conv.Convert(true,  null!, null!, CultureInfo.InvariantCulture).Should().Be(Visibility.Collapsed);
        [Fact] public void False_ReturnsVisible()   => _conv.Convert(false, null!, null!, CultureInfo.InvariantCulture).Should().Be(Visibility.Visible);
    }

    public class StatusToColorConverterTests
    {
        private readonly StatusToColorConverter _conv = new();

        private SolidColorBrush Convert(string status) =>
            (SolidColorBrush)_conv.Convert(status, null!, null!, CultureInfo.InvariantCulture);

        [Fact] public void Active_ReturnsGreen()   => Convert("active").Color.G.Should().BeGreaterThan(150);
        [Fact] public void Warning_ReturnsOrange()  => Convert("warning").Color.R.Should().BeGreaterThan(200);
        [Fact] public void Expired_ReturnsRed()     => Convert("expired").Color.R.Should().BeGreaterThan(180);
        [Fact] public void Error_ReturnsRed()       => Convert("error").Color.R.Should().BeGreaterThan(180);
        [Fact] public void Unknown_ReturnsGray()    => Convert("unknown").Color.Should().Be(Colors.Gray);
    }

    public class RoleToIconConverterTests
    {
        private readonly RoleToIconConverter _conv = new();

        private string Convert(string role) =>
            (string)_conv.Convert(role, null!, null!, CultureInfo.InvariantCulture);

        [Fact] public void Admin_ReturnsCrown()   => Convert("Admin").Should().Be("👑");
        [Fact] public void User_ReturnsPerson()   => Convert("User").Should().Be("👤");
        [Fact] public void Guest_ReturnsEye()     => Convert("Guest").Should().Contain("👁");
        [Fact] public void Unknown_ReturnsPerson() => Convert("Manager").Should().Be("👤");
    }

    public class DateToDaysRemainingConverterTests
    {
        private readonly DateToDaysRemainingConverter _conv = new();

        private string Convert(DateTime date) =>
            (string)_conv.Convert(date, null!, null!, CultureInfo.InvariantCulture);

        [Fact] public void PastDate_ReturnExpired()   => Convert(DateTime.Today.AddDays(-1)).Should().Contain("פג תוקף");
        [Fact] public void Today_ReturnsToday()       => Convert(DateTime.Today).Should().Contain("היום");
        [Fact] public void Tomorrow_ReturnsTomorrow()  => Convert(DateTime.Today.AddDays(1)).Should().Contain("מחר");
        [Fact] public void In5Days_ReturnsYellow()    => Convert(DateTime.Today.AddDays(5)).Should().Contain("5");
        [Fact] public void In30Days_ReturnsGreen()    => Convert(DateTime.Today.AddDays(30)).Should().Contain("30");
        [Fact] public void NonDate_ReturnsDash()      => _conv.Convert("notadate", null!, null!, CultureInfo.InvariantCulture).Should().Be("—");
    }
}
