using System.Collections.Generic;

namespace ClientApp
{
    public static class UserManager
    {
        private static Dictionary<string, User> users = new Dictionary<string, User>();

        public static bool RegisterUser(string login, string password, string role)
        {
            if (users.ContainsKey(login.ToLower()))
                return false;
            var user = new User { Login = login, Password = password, Role = role };
            users.Add(login.ToLower(), user);
            return true;
        }

        public static User ValidateUser(string login, string password)
        {
            if (users.TryGetValue(login.ToLower(), out User user))
            {
                if (user.Password == password)
                    return user;
            }
            return null;
        }

        // Для тестирования можно предзаполнить аккаунтами
        public static void SeedTestUsers()
        {
            RegisterUser("admin", "admin123", "admin");
            RegisterUser("user", "user123", "user");
        }
    }
}
