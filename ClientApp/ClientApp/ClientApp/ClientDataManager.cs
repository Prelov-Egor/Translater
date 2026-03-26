using System;
using System.Collections.Generic;
using System.IO;

namespace ClientApp
{
    public static class ClientDataManager
    {
        const string DataFile = "clientdata.txt";

        public static User RememberedUser { get; private set; }
        public static List<string> History { get; } = new List<string>();
        public static List<string> Favorites { get; } = new List<string>();

        public static void Load()
        {
            if (!File.Exists(DataFile)) return;
            var lines = File.ReadAllLines(DataFile);
            // Первая строка — пользователь
            if (lines.Length >= 1 && !string.IsNullOrWhiteSpace(lines[0]))
            {
                var parts = lines[0].Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 3)
                    RememberedUser = new User
                    {
                        Login = parts[0],
                        Password = parts[1],
                        Role = parts[2]
                    };
            }
            // Остальные — сначала история, потом «---», потом избранное
            int sep = Array.IndexOf(lines, "---");
            int startHist = sep >= 0 ? 1 : 1;
            int endHist = sep >= 0 ? sep : lines.Length;
            for (int i = startHist; i < endHist; i++)
                if (!string.IsNullOrWhiteSpace(lines[i]))
                    History.Add(lines[i]);

            if (sep >= 0)
            {
                for (int i = sep + 1; i < lines.Length; i++)
                    if (!string.IsNullOrWhiteSpace(lines[i]))
                        Favorites.Add(lines[i]);
            }
        }

        public static void Save()
        {
            using (var w = new StreamWriter(DataFile, false))
            {
                if (RememberedUser != null)
                    w.WriteLine($"{RememberedUser.Login}|{RememberedUser.Password}|{RememberedUser.Role}");
                else
                    w.WriteLine();

                // разделитель
                w.WriteLine("---");

                foreach (var h in History)
                    w.WriteLine(h);
                w.WriteLine("---");
                foreach (var f in Favorites)
                    w.WriteLine(f);
            }
        }

        public static void SetRememberMe(User u)
        {
            RememberedUser = u;
            Save();
        }

        public static void ClearRememberMe()
        {
            RememberedUser = null;
            Save();
        }
    }
}
