using System;
using System.Collections.Generic;
using MessageBoardLab.Models;
using Xamarin.Forms;

namespace MessageBoardLab.Services
{
    public class AuthService
    {

        private static AuthService _instance;
        public static AuthService Instance => _instance ?? (_instance = new AuthService());

        private List<User> _users;
        public User CurrentUser { get; private set; }
        public bool IsAuthenticated => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        private AuthService()
        {
            InitializeUsers();
        }

        private void InitializeUsers()
        {
            // Предустановленные пользователи
            _users = new List<User>
            {
                new User("admin", "admin123", true),        // Администратор
                new User("user1", "user123"),               // Обычный пользователь
                new User("user2", "password123")            // Обычный пользователь
            };
        }

        public bool Login(string username, string password)
        {
            var user = _users.Find(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            if (user != null)
            {
                CurrentUser = user;
                return true;
            }

            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public void AddUser(string username, string password, bool isAdmin = false)
        {
            _users.Add(new User(username, password, isAdmin));
        }

    }
}