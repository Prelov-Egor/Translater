using System.Windows;
using System.Collections.Generic;

namespace ClientApp
{
    /// <summary>
    /// Окно управления списком терминов для администратора.
    /// </summary>
    public partial class TermsManagementWindow : Window
    {
        private readonly Dictionary<string, List<string>> _categoryMap;

        public TermsManagementWindow(Dictionary<string, List<string>> categoryMap)
        {
            InitializeComponent();
            _categoryMap = categoryMap;
            LoadTerms();
        }

        private void LoadTerms()
        {
            var list = ServerCommunication.GetAllTerms();
            termsGrid.ItemsSource = list;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new EditTermWindow(_categoryMap);
            if (wnd.ShowDialog() == true)
            {
                // Уже вызвано AddTerm внутри EditTermWindow
                LoadTerms();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (termsGrid.SelectedItem is TermEntry sel)
            {
                var wnd = new EditTermWindow(sel, _categoryMap);
                if (wnd.ShowDialog() == true)
                {
                    // Уже вызвано EditTerm внутри EditTermWindow
                    LoadTerms();
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (termsGrid.SelectedItem is TermEntry sel)
            {
                if (MessageBox.Show($"Удалить «{sel.English}»?", "Подтвердите",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    ServerCommunication.DeleteTerm(sel.English);
                    LoadTerms();
                }
            }
        }
    }
}
