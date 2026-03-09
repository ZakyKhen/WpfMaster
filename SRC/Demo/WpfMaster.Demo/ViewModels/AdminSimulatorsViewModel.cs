using System.Collections.ObjectModel;

namespace WpfMaster.Demo.ViewModels
{
    public class SimulatorItem
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
    }

    public class AdminSimulatorsViewModel : BaseViewModel
    {
        public ObservableCollection<SimulatorItem> Simulators { get; } = new();

        public AdminSimulatorsViewModel()
        {
            Simulators.Add(new SimulatorItem { Name = "Layout Sandbox", Path = "simulators/layout_sandbox.html", Unit = "יחידה 2" });
            Simulators.Add(new SimulatorItem { Name = "Binding Simulator", Path = "simulators/binding_simulator.html", Unit = "יחידה 4" });
            Simulators.Add(new SimulatorItem { Name = "Converter Simulator", Path = "simulators/converter_simulator.html", Unit = "יחידה 4" });
            Simulators.Add(new SimulatorItem { Name = "Validation Simulator", Path = "simulators/validation_simulator.html", Unit = "יחידה 4" });
            Simulators.Add(new SimulatorItem { Name = "Styles & Resources", Path = "simulators/styles_resources_simulator.html", Unit = "יחידה 3" });
            Simulators.Add(new SimulatorItem { Name = "MVVM Simulator", Path = "simulators/mvvm_simulator.html", Unit = "יחידה 5" });
        }
    }
}
