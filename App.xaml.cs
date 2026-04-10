namespace VGSHA_human_machine_interface_design
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "VGSHA_human_machine_interface_design" };
        }
    }
}