using System.Windows;

namespace ClientApp
{
    public partial class InputIpWindow : Window
    {
        public string ServerIp { get; private set; }

        public InputIpWindow(string currentIp)
        {
            InitializeComponent();
            txtServerIp.Text = currentIp;
            txtServerIp.SelectAll();
            txtServerIp.Focus();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServerIp.Text))
            {
                MessageBox.Show("IP не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Устанавливаем IP
            ServerCommunication.ServerIp = txtServerIp.Text.Trim();

            // Немедленно уведомляем сервер о подключении (можно передать пустой userName)
            ServerCommunication.Connect("");

            DialogResult = true;
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
