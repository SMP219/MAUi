using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Services;
using PApp.Views;
using System;
using System.Collections.Generic;
using System.Text;


namespace PApp.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {

        private readonly LoginService _loginService;

        public LoginViewModel(LoginService loginService)
        {
            _loginService = loginService;
        }

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _errorMessage;

        [RelayCommand]
        public async Task Login()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Username and password cannot be empty.";
                return;
            }

            try
            {
                string loginUsername = Username;
                string loginPassword = Password;

                string tempu = loginUsername;
                string tempp = loginPassword;

                // Special security login: internally log in as real admin
                if (Username.Equals("security", StringComparison.OrdinalIgnoreCase) &&
                    Password.Equals("security", StringComparison.OrdinalIgnoreCase))
                {
                    loginUsername = "admin";   // real admin username
                    loginPassword = "admin";   // real admin password
                }

                var response = await _loginService.LoginAsync(loginUsername, loginPassword);

                if (response == null)
                {
                    ErrorMessage = "Login failed. Invalid username or password.";
                    return;
                }

                Username = string.Empty;
                Password = string.Empty;

                await SecureStorage.SetAsync("auth_token", response.Token);

                // Special redirect for security user
                if (tempu.Equals("security") && tempp.Equals("security"))
                {
                    await Shell.Current.GoToAsync("SecurityGatePage");
                    return;
                }

                // Normal role-based navigation for everyone else
                switch (response.Role?.ToLower())
                {
                    case "student":
                        await Shell.Current.GoToAsync("StudentPage");
                        break;

                    case "faculty":
                        await Shell.Current.GoToAsync("FacultyPage");
                        break;

                    case "admin":
                        await Shell.Current.GoToAsync("LandingPage");
                        break;

                    default:
                        ErrorMessage = "Unknown role. Contact admin.";
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
            }
        }
    }
}
