using System;
using System.Windows.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace MauiApp1.ViewModel
{
    public class MainPageViewModel : BaseViewModel
    {
        private string _username;
        private string _password;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand CreditCommand { get; }

        public MainPageViewModel()
        {
            LoginCommand = new Command(async () => await OnLoginClicked());
            ClearCommand = new Command(OnClearClicked);
            CreditCommand = new Command(OnCreditClicked);
        }

        private async Task OnLoginClicked()
        {
            if (!string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password))
            {
                if (Username == "admin" && Password == "senha@admin")
                {
                    await Application.Current.MainPage.DisplayAlert("Login", "Logado com sucesso!", "OK");
                    await Application.Current.MainPage.Navigation.PushAsync(new View.TaskPage());
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Login", "Usuário ou senha inválidos!", "OK");
                }
            }
        }

        private void OnClearClicked()
        {
            Username = string.Empty;
            Password = string.Empty;
        }

        private async void OnCreditClicked()
        {
            await Application.Current.MainPage.DisplayAlert("Créditos", "Aluno: Vinnicius Oliveira Rodrigues", "OK");
        }
    }
}
