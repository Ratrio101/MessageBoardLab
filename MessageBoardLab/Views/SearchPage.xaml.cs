using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MessageBoardLab.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MessageBoardLab.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SearchPage : ContentPage
    {
        private List<Message> _allMessages;

        public SearchPage()
        {
            InitializeComponent();
            // Добавить кнопку назад в заголовок
            if (Navigation != null && Navigation.NavigationStack.Count > 0)
            {
                NavigationPage.SetHasBackButton(this, true);
            }
            LoadSampleData();
        }
        private void LoadSampleData()
        {
            _allMessages = new List<Message>
            {
                new Message
                {
                    Id = 1,
                    Title = "Добро пожаловать!",
                    Content = "Это ваше первое сообщение в приложении.",
                    Keywords = new List<string> { "приветствие", "начало", "добро пожаловать" },
                    IsPublished = true,
                    Date = DateTime.Now.AddDays(-2)
                },
                new Message
                {
                    Id = 2,
                    Title = "Важное объявление",
                    Content = "Завтра технические работы с 10:00 до 12:00.",
                    Keywords = new List<string> { "техработы", "объявление", "важное" },
                    IsPublished = true,
                    Date = DateTime.Now.AddDays(-1)
                },
                new Message
                {
                    Id = 3,
                    Title = "Новое обновление",
                    Content = "Вышло новое обновление приложения с исправлением ошибок.",
                    Keywords = new List<string> { "обновление", "исправления", "новое" },
                    IsPublished = true,
                    Date = DateTime.Now
                },
                new Message
                {
                    Id = 4,
                    Title = "Черновик новости",
                    Content = "Это сообщение еще не опубликовано.",
                    Keywords = new List<string> { "черновик", "новость", "в разработке" },
                    IsPublished = false,
                    Date = DateTime.Now
                },
                new Message
                {
                    Id = 5,
                    Title = "Советы по использованию",
                    Content = "Используйте ключевые слова для быстрого поиска нужных сообщений.",
                    Keywords = new List<string> { "советы", "использование", "помощь", "поиск" },
                    IsPublished = true,
                    Date = DateTime.Now.AddHours(-2)
                }
            };
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            var searchTerm = SearchEntry.Text?.Trim().ToLower();
            var statusFilter = StatusPicker.SelectedIndex;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                DisplayAlert("Ошибка", "Введите ключевое слово для поиска", "OK");
                return;
            }

            var filteredMessages = _allMessages.Where(m =>
            {
                // Apply status filter
                if (statusFilter == 1 && !m.IsPublished) return false; // Only published
                if (statusFilter == 2 && m.IsPublished) return false; // Only unpublished

                // Search in keywords
                var keywordMatch = m.Keywords.Any(k =>
                    k.ToLower().Contains(searchTerm));

                // Search in title and content
                var contentMatch = m.Title.ToLower().Contains(searchTerm) ||
                                  m.Content.ToLower().Contains(searchTerm);

                return keywordMatch || contentMatch;
            }).ToList();

            ResultsListView.ItemsSource = filteredMessages;

            // Update labels
            CountLabel.Text = $"Найдено: {filteredMessages.Count}";

            if (filteredMessages.Count == 0)
            {
                ResultsLabel.Text = "Сообщения не найдены";
                ResultsLabel.TextColor = Color.Red;
            }
            else
            {
                ResultsLabel.Text = "Результаты поиска:";
                ResultsLabel.TextColor = Color.Green;
            }
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            SearchEntry.Text = string.Empty;
            StatusPicker.SelectedIndex = 0;
            ResultsListView.ItemsSource = null;
            ResultsLabel.Text = "Введите ключевое слово для поиска";
            ResultsLabel.TextColor = Color.Gray;
            CountLabel.Text = string.Empty;
        }
    }
}