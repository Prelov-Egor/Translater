using System;
using System.IO;
using System.Windows;

namespace ClientApp
{
    public partial class AccountWindow : Window
    {
        // Файл, в котором хранится автологин
        private const string RememberFile = "remember.txt";

        public AccountWindow()
        {
            InitializeComponent();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            // 1) Сбрасываем текущего пользователя в свойствах приложения
            App.Current.Properties["User"] = null;

            // 2) Удаляем файл автологина, чтобы сбросить "Запомнить меня"
            try
            {
                if (File.Exists(RememberFile))
                    File.Delete(RememberFile);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось удалить файл автологина:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }

            // 3) Уведомляем пользователя и закрываем окно
            MessageBox.Show(
                "Вы вышли из аккаунта и автологин отключён.",
                "Выход",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
            this.Close();
        }
    }
}
