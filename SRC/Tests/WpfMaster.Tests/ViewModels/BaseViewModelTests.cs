using FluentAssertions;
using WpfMaster.Demo.ViewModels;

namespace WpfMaster.Tests.ViewModels
{
    public class BaseViewModelTests
    {
        private class TestViewModel : BaseViewModel
        {
            private string _name = string.Empty;
            public string Name
            {
                get => _name;
                set => SetProperty(ref _name, value);
            }
        }

        [Fact]
        public void SetProperty_SetsValue()
        {
            var vm = new TestViewModel();
            vm.Name = "Test";
            vm.Name.Should().Be("Test");
        }

        [Fact]
        public void SetProperty_RaisesPropertyChanged()
        {
            var vm = new TestViewModel();
            string? changedProp = null;
            vm.PropertyChanged += (_, e) => changedProp = e.PropertyName;
            vm.Name = "NewName";
            changedProp.Should().Be(nameof(TestViewModel.Name));
        }

        [Fact]
        public void SetProperty_ReturnsFalse_WhenValueUnchanged()
        {
            var vm = new TestViewModel();
            vm.Name = "Same";
            int count = 0;
            vm.PropertyChanged += (_, _) => count++;
            vm.Name = "Same";
            count.Should().Be(0);
        }
    }
}
