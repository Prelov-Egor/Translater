using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace DictionaryServer
{
    public static class AccountManager
    {
        public static Dictionary<string, string> UserAccounts { get; private set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public static Dictionary<string, string> AdminAccounts { get; private set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static string usersFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users.txt");
        private static string adminsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Admins.txt");

        public static void EnsureAccountFilesExist()
        {
            if (!File.Exists(usersFile))
            {
                File.WriteAllText(usersFile, "#Логин,Пароль" + Environment.NewLine);
                Console.WriteLine($"Создан файл обычных пользователей: {usersFile}");
            }
            if (!File.Exists(adminsFile))
            {
                File.WriteAllText(adminsFile, "#Логин,Пароль" + Environment.NewLine);
                Console.WriteLine($"Создан файл администраторов: {adminsFile}");
            }
        }

        public static void LoadAccounts()
        {
            EnsureAccountFilesExist();

            foreach (var line in File.ReadAllLines(usersFile))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;
                var parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    // Нормализуем логин: убираем лишние пробелы (в середине и по краям)
                    string login = NormalizeLogin(parts[0]);
                    string password = parts[1].Trim();
                    if (!UserAccounts.ContainsKey(login))
                        UserAccounts.Add(login, password);
                }
            }

            foreach (var line in File.ReadAllLines(adminsFile))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;
                var parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    string login = NormalizeLogin(parts[0]);
                    string password = parts[1].Trim();
                    if (!AdminAccounts.ContainsKey(login))
                        AdminAccounts.Add(login, password);
                }
            }

            // Дополнительный отладочный вывод (уберите, когда убедитесь в корректности)
            Console.WriteLine("Пользовательские аккаунты:");
            foreach (var kvp in UserAccounts)
            {
                Console.WriteLine($"[{kvp.Key}] - {kvp.Value}");
            }
            Console.WriteLine("Аккаунты администраторов:");
            foreach (var kvp in AdminAccounts)
            {
                Console.WriteLine($"[{kvp.Key}] - {kvp.Value}");
            }
        }

        // Метод нормализации логина: обрезает начало и конец и заменяет последовательности пробелов на один пробел.
        private static string NormalizeLogin(string loginRaw)
        {
            if (string.IsNullOrWhiteSpace(loginRaw))
                return "";
            return Regex.Replace(loginRaw.Trim(), @"\s+", " ");
        }

        public static bool ValidateUser(string login, string password)
        {
            login = NormalizeLogin(login);
            password = password.Trim();
            return UserAccounts.TryGetValue(login, out string stored) && stored == password;
        }

        public static bool ValidateAdmin(string login, string password)
        {
            login = NormalizeLogin(login);
            password = password.Trim();
            return AdminAccounts.TryGetValue(login, out string stored) && stored == password;
        }

        public static bool RegisterUserAccount(string login, string password)
        {
            login = NormalizeLogin(login);
            password = password.Trim();

            if (UserAccounts.ContainsKey(login))
                return false;

            File.AppendAllText(usersFile, $"{login},{password}{Environment.NewLine}");
            UserAccounts.Add(login, password);
            return true;
        }

        public static bool RegisterAdminAccount(string login, string password)
        {
            login = NormalizeLogin(login);
            password = password.Trim();

            if (AdminAccounts.ContainsKey(login))
                return false;

            File.AppendAllText(adminsFile, $"{login},{password}{Environment.NewLine}");
            AdminAccounts.Add(login, password);
            return true;
        }
    }
}
