using System.Windows;

namespace ClientApp
{
    public partial class MessageWindow : Window
    {
        public MessageWindow()
        {
            InitializeComponent();
        }

        // Доступ к тексту из MainWindow
        public string MessageText => txtMessage.Text.Trim();

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageText))
            {
                MessageBox.Show("Введите текст сообщения.");
                return;
            }
            if (App.Current.Properties["User"] is User u)
            {
                ServerCommunication.SendMessage(u.Login, MessageText);
                MessageBox.Show("Сообщение отправлено.");
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Нужна авторизация.");
            }
        }
    }
}
