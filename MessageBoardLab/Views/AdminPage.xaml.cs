using System;
using System.Collections.ObjectModel;
using System.Linq;
using Xamarin.Forms;
using MessageBoardLab.Models;
using System.Collections.Generic;

namespace MessageBoardLab.Views
{
    public partial class AdminPage : ContentPage
    {
        private ObservableCollection<Message> _messages;
        private Message _selectedMessage;
        private int _nextId = 1;

        public AdminPage()
        {
            InitializeComponent();
            // Добавить кнопку назад в заголовок
            if (Navigation != null && Navigation.NavigationStack.Count > 0)
            {
                NavigationPage.SetHasBackButton(this, true);
            }
            _messages = new ObservableCollection<Message>();
            MessagesListView.ItemsSource = _messages;

            // Add some sample data
            LoadSampleData();
            UpdatePicker();
        }

        private void LoadSampleData()
        {
            _messages.Add(new Message
            {
                Id = _nextId++,
                Title = "Добро пожаловать!",
                Content = "Это ваше первое сообщение в приложении.",
                Keywords = new List<string> { "приветствие", "начало" },
                IsPublished = true
            });

            _messages.Add(new Message
            {
                Id = _nextId++,
                Title = "Важное объявление",
                Content = "Завтра технические работы с 10:00 до 12:00.",
                Keywords = new List<string> { "техработы", "объявление" },
                IsPublished = true
            });
        }

        private void UpdatePicker()
        {
            MessagePicker.Items.Clear();
            foreach (var message in _messages)
            {
                MessagePicker.Items.Add(message.ToString());
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text) ||
                string.IsNullOrWhiteSpace(ContentEntry.Text))
            {
                await DisplayAlert("Ошибка", "Заполните заголовок и текст сообщения", "OK");
                return;
            }

            var keywords = KeywordsEntry.Text?
                .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim())
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .ToList() ?? new List<string>();

            if (_selectedMessage == null)
            {
                // Add new message
                var newMessage = new Message
                {
                    Id = _nextId++,
                    Title = TitleEntry.Text,
                    Content = ContentEntry.Text,
                    Keywords = keywords,
                    IsPublished = PublishedSwitch.IsToggled
                };

                _messages.Add(newMessage);
                await DisplayAlert("Успех", "Сообщение добавлено", "OK");
            }
            else
            {
                // Update existing message
                _selectedMessage.Title = TitleEntry.Text;
                _selectedMessage.Content = ContentEntry.Text;
                _selectedMessage.Keywords = keywords;
                _selectedMessage.IsPublished = PublishedSwitch.IsToggled;

                await DisplayAlert("Успех", "Сообщение обновлено", "OK");
            }

            ClearForm();
            UpdatePicker();
            MessagesListView.SelectedItem = null;
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            TitleEntry.Text = string.Empty;
            ContentEntry.Text = string.Empty;
            KeywordsEntry.Text = string.Empty;
            PublishedSwitch.IsToggled = true;
            _selectedMessage = null;
            MessagePicker.SelectedIndex = -1;
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_selectedMessage == null)
            {
                await DisplayAlert("Ошибка", "Выберите сообщение для удаления", "OK");
                return;
            }

            var result = await DisplayAlert("Подтверждение",
                $"Вы действительно хотите удалить сообщение '{_selectedMessage.Title}'?",
                "Да", "Нет");

            if (!result) return;

            _messages.Remove(_selectedMessage);
            ClearForm();
            UpdatePicker();
            await DisplayAlert("Успех", "Сообщение удалено", "OK");
        }

        private void OnMessageSelected(object sender, EventArgs e)
        {
            var picker = (Picker)sender;
            if (picker.SelectedIndex >= 0 && picker.SelectedIndex < _messages.Count)
            {
                _selectedMessage = _messages[picker.SelectedIndex];
                LoadMessageToForm(_selectedMessage);
            }
        }

        private void OnMessageListItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Message message)
            {
                _selectedMessage = message;
                LoadMessageToForm(message);

                // Select in picker
                var index = _messages.IndexOf(message);
                if (index >= 0)
                {
                    MessagePicker.SelectedIndex = index;
                }
            }
        }

        private void LoadMessageToForm(Message message)
        {
            TitleEntry.Text = message.Title;
            ContentEntry.Text = message.Content;
            KeywordsEntry.Text = string.Join(", ", message.Keywords);
            PublishedSwitch.IsToggled = message.IsPublished;
        }
    }
}