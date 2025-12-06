using Microsoft.Extensions.DependencyInjection;

namespace PApp
{
    public partial class App : Application
    {
        public string PassCode { get; set; }
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}