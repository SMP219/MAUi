using PApp.Views;

namespace PApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("LandingPage", typeof(AdminView));
            Routing.RegisterRoute("StudentPage", typeof(StudentView));
            Routing.RegisterRoute("FacultyPage", typeof(FacultyView));
            Routing.RegisterRoute("LoginPage", typeof(MainPage));
            Routing.RegisterRoute("AttendanceSummary", typeof(AttendanceSummaryView));
            Routing.RegisterRoute("OutpassRequestPage", typeof(OutpassRequestView));
            Routing.RegisterRoute("SecurityGatePage", typeof(SecurityGateView));
        }
    }
}
