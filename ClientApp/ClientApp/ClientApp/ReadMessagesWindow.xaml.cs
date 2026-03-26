using System.Windows;

namespace ClientApp
{
    public partial class ReadMessagesWindow : Window
    {
        public ReadMessagesWindow()
        {
            InitializeComponent();
            var msgs = ServerCommunication.GetMessages();
            foreach (var m in msgs) lstMsgs.Items.Add(m);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int idx = lstMsgs.SelectedIndex;
            if (idx >= 0 && ServerCommunication.DeleteMessage(idx))
            {
                lstMsgs.Items.RemoveAt(idx);
                MessageBox.Show("Удалено.");
            }
        }
    }
}
