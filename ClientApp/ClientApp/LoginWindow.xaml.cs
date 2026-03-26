using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace ClientApp
{
    public partial class LoginWindow : Window
    {
        private const string RememberFile = "remember.txt";

        public User LoggedInUser { get; private set; }

        /// <summary>
        /// Флаг “Запомнить меня”
        /// </summary>
        public bool ChkRememberIsChecked => chkRemember.IsChecked == true;

        public LoginWindow()
        {
            InitializeComponent();
            KeyDown += LoginWindow_KeyDown;

            // Переносим авто‑логин в Loaded
            Loaded += LoginWindow_Loaded;
        }

        private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Отписываемся, чтобы не вызываться повторно
            Loaded -= LoginWindow_Loaded;

            if (!File.Exists(RememberFile))
                return;

            try
            {
                var parts = File.ReadAllText(RememberFile).Split('|');
                if (parts.Length != 3)
                    return;

                var login = parts[0];
                var pass = parts[1];
                var isAdmin = bool.Parse(parts[2]);

                // Пытаться логиниться только если сервер доступен
                if (ServerCommunication.Login(login, pass, isAdmin))
                {
                    // Успешно зашли
                    LoggedInUser = new User
                    {
                        Login = login,
                        Password = pass,
                        Role = isAdmin ? "admin" : "user"
                    };

                    // Теперь можно установить DialogResult
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch
            {
                // Игнорируем ошибки чтения/парсинга и остаёмся на форме
            }
        }

        private void LoginWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) &&
                Keyboard.IsKeyDown(Key.LeftAlt) &&
                e.Key == Key.A)
            {
                chkAdmin.Visibility = Visibility.Visible;
                chkAdmin.IsChecked = true;
                chkAdmin.Content = "Админ‑режим активирован";
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var pass = txtPassword.Password.Trim();
            var isAdmin = chkAdmin.IsChecked == true;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Заполните оба поля.");
                return;
            }

            if (!ServerCommunication.Login(login, pass, isAdmin))
            {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }

            if (chkRemember.IsChecked == true)
                File.WriteAllText(RememberFile, $"{login}|{pass}|{isAdmin}");

            LoggedInUser = new User
            {
                Login = login,
                Password = pass,
                Role = isAdmin ? "admin" : "user"
            };

            this.DialogResult = true;
            this.Close();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var pass = txtPassword.Password.Trim();
            var isAdmin = chkAdmin.IsChecked == true;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Логин и пароль не должны быть пустыми.");
                return;
            }

            if (ServerCommunication.Register(login, pass, isAdmin))
                MessageBox.Show("Успешно зарегистрированы, теперь войдите.");
            else
                MessageBox.Show("Аккаунт с таким логином уже существует.");
        }
    }
}
