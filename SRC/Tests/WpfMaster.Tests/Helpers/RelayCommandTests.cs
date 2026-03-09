using FluentAssertions;
using WpfMaster.Demo.Helpers;

namespace WpfMaster.Tests.Helpers
{
    public class RelayCommandTests
    {
        [Fact]
        public void Execute_CallsExecuteAction()
        {
            bool called = false;
            var cmd = new RelayCommand(() => called = true);
            cmd.Execute(null);
            called.Should().BeTrue();
        }

        [Fact]
        public void CanExecute_ReturnsTrueByDefault()
        {
            var cmd = new RelayCommand(() => { });
            cmd.CanExecute(null).Should().BeTrue();
        }

        [Fact]
        public void CanExecute_UsesProvidedFunction()
        {
            bool allow = false;
            var cmd = new RelayCommand(() => { }, canExecute: () => allow);
            cmd.CanExecute(null).Should().BeFalse();
            allow = true;
            cmd.CanExecute(null).Should().BeTrue();
        }

        [Fact]
        public void RaiseCanExecuteChanged_FiresEvent()
        {
            var cmd = new RelayCommand(() => { });
            bool fired = false;
            cmd.CanExecuteChanged += (_, _) => fired = true;
            cmd.RaiseCanExecuteChanged();
            fired.Should().BeTrue();
        }
    }
}
