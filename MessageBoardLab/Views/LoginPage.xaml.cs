using System;
using System.Threading.Tasks;
using Xamarin.Forms;
using MessageBoardLab.Services;
using MessageBoardLab.Views;

namespace MessageBoardLab.Views
{
    public partial class LoginPage : ContentPage
    {
        private Button _loginButton; // Сохраняем ссылку на кнопку

        public LoginPage()
        {
            InitializeComponent();

            // Находим кнопку после инициализации компонентов
            _loginButton = this.FindByName<Button>("LoginButton");
        }

        private void OnEntryTextChanged(object sender, EventArgs e)
        {
            UpdateLoginButtonState();
        }

        private void UpdateLoginButtonState()
        {
            if (_loginButton != null)
            {
                _loginButton.IsEnabled = !string.IsNullOrWhiteSpace(UsernameEntry.Text) &&
                                       !string.IsNullOrWhiteSpace(PasswordEntry.Text);
            }
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var username = UsernameEntry.Text?.Trim();
            var password = PasswordEntry.Text;

            // Показать индикатор загрузки
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            ErrorLabel.IsVisible = false;

            // Блокируем кнопку на время авторизации
            if (sender is Button button)
            {
                button.IsEnabled = false;
            }

            // Имитация задержки сети
            await Task.Delay(500);

            var authService = AuthService.Instance;
            bool isAuthenticated = authService.Login(username, password);

            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;

            if (isAuthenticated)
            {
                ErrorLabel.Text = "";
                ErrorLabel.IsVisible = false;

                // Переход на главную страницу
                await Navigation.PushAsync(new MainPage());

                // Удалить страницу логина из стека навигации
                Navigation.RemovePage(this);
            }
            else
            {
                ErrorLabel.Text = "Неверное имя пользователя или пароль";
                ErrorLabel.IsVisible = true;

                // Анимация ошибки
                await UsernameEntry.TranslateTo(-5, 0, 50);
                await UsernameEntry.TranslateTo(5, 0, 50);
                await UsernameEntry.TranslateTo(0, 0, 50);

                // Разблокировать кнопку
                if (sender is Button btn)
                {
                    btn.IsEnabled = true;
                }
                UpdateLoginButtonState(); // Обновить состояние кнопки
            }
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            UsernameEntry.Text = "";
            PasswordEntry.Text = "";
            ErrorLabel.IsVisible = false;
            UpdateLoginButtonState();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Если уже авторизован, перейти на главную
            if (AuthService.Instance.IsAuthenticated)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PushAsync(new MainPage());
                    Navigation.RemovePage(this);
                });
            }
        }
    }
}