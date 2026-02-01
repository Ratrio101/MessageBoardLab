using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using MessageBoardLab.Views;
using MessageBoardLab.Services;

namespace MessageBoardLab.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Скрыть кнопку админа если пользователь не администратор
            if (!AuthService.Instance.IsAdmin)
            {
                AdminButton.IsVisible = false;
                AdminLabel.IsVisible = false;
                AdminDescription.IsVisible = false;
            }
        }
        private async void OnAdminButtonClicked(object sender, EventArgs e)
        {
            if (AuthService.Instance.IsAdmin)
            {
                await Navigation.PushAsync(new AdminPage());
            }
            else
            {
                await DisplayAlert("Доступ запрещен", "У вас нет прав администратора", "OK");
            }
        }

        private async void OnSearchButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SearchPage());
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert("Выход",
                "Вы действительно хотите выйти из системы?",
                "Да", "Нет");

            if (confirm)
            {
                AuthService.Instance.Logout();

                // Перейти на страницу логина
                await Navigation.PushAsync(new LoginPage());

                // Удалить все страницы из стека
                var existingPages = Navigation.NavigationStack;
                for (int i = existingPages.Count - 2; i >= 0; i--)
                {
                    Navigation.RemovePage(existingPages[i]);
                }
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Обновить приветствие
            var currentUser = AuthService.Instance.CurrentUser;
            if (currentUser != null)
            {
                WelcomeLabel.Text = $"Добро пожаловать, {currentUser.Username}!";

                if (currentUser.IsAdmin)
                {
                    UserRoleLabel.Text = "Роль: Администратор";
                    UserRoleLabel.TextColor = Color.FromHex("#2196F3");
                }
                else
                {
                    UserRoleLabel.Text = "Роль: Пользователь";
                    UserRoleLabel.TextColor = Color.FromHex("#4CAF50");
                }
            }
        }
    }
}
