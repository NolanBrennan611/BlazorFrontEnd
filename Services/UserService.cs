using MyBlazorApp.Models;
using System.Collections.Generic;

namespace MyBlazorApp.Services
{
    public class UserService
    {
        public List<RegistrationModel> Users { get; } = new();

        // Session tracking properties
        public RegistrationModel? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;

        public void RegisterUser(RegistrationModel user)
        {
            Users.Add(user);
        }

        public Task<bool> Login(string email, string password)
        {
            var user = Users.Find(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}