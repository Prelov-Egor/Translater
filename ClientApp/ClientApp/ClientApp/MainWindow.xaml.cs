using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ClientApp
{
    public partial class MainWindow : Window
    {
        private bool isEnglishToRussian = true;
        private HistoryManager historyManager = new HistoryManager();
        private FavoritesManager favoritesManager = new FavoritesManager();

        // Карта категорий: основная → подкатегории
        private Dictionary<string, List<string>> categoryMap = new Dictionary<string, List<string>>()
        {
            { "Mathematics", new List<string> { "Algebra", "Calculus", "Geometry" } },
            { "Informatics", new List<string> { "Programming", "Algorithms", "Data Structures" } },
            { "Physics",     new List<string> { "Mechanics", "Optics", "Electromagnetism" } },
            { "Electronics", new List<string> { "Circuits", "Signals", "Digital" } },
            { "Engineering", new List<string> { "Civil", "Mechanical", "Electrical" } }
        };

        public MainWindow()
        {
            // 1) Сначала спрашиваем IP у пользователя
            InputIpWindow ipWnd = new InputIpWindow("127.0.0.1");
            bool? dlg = ipWnd.ShowDialog();
            if (dlg != true)
            {
                Application.Current.Shutdown();
                return;
            }
            var ip = ipWnd.ServerIp?.Trim();
            if (!string.IsNullOrWhiteSpace(ip))
            {
                ServerCommunication.ServerIp = ip;
            }
            // иначе оставляем тот, что был по умолчанию ("127.0.0.1")


            // 2) Загружаем UI
            InitializeComponent();

            // 3) Локальные данные
            ClientDataManager.Load();
            foreach (string h in ClientDataManager.History)
                historyManager.AddToHistory(h);
            foreach (string f in ClientDataManager.Favorites)
                favoritesManager.AddFavorite(f);

            // 4) Инициализируем всё
            UpdateAccountUI();
            UpdateHistoryUI();
            UpdateFavoritesUI();
        }

        // Перевод
        private void Translate_Click(object sender, RoutedEventArgs e)
        {
            string term = txtTerm.Text.Trim();
            if (string.IsNullOrEmpty(term))
            {
                MessageBox.Show("Введите термин для перевода.");
                return;
            }

            string response = ServerCommunication.Translate(term, isEnglishToRussian);
            if (response.Trim() == "Перевод не найден")
            {
                Swap_Click(null, null);
                response = ServerCommunication.Translate(term, isEnglishToRussian);
            }

            string[] lines = response.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            txtTranslation.Text = lines[0];
            txtExtra.Text = lines.Length > 1
                ? string.Join("\n", lines, 1, lines.Length - 1)
                : "";

            historyManager.AddToHistory(term);
            ClientDataManager.History.Add(term);
            ClientDataManager.Save();
            UpdateHistoryUI();
        }

        // Swap
        private void Swap_Click(object sender, RoutedEventArgs e)
        {
            isEnglishToRussian = !isEnglishToRussian;
            txtTerm.Clear();
            txtTranslation.Clear();
            txtExtra.Clear();
            lstSuggestions.Items.Clear();

            if (isEnglishToRussian)
            {
                LanguageLabelLeft.Text = "English";
                LanguageLabelRight.Text = "Русский";
                lblInput.Text = "Ввод (английский)";
                lblOutput.Text = "Перевод (русский)";
            }
            else
            {
                LanguageLabelLeft.Text = "Русский";
                LanguageLabelRight.Text = "English";
                lblInput.Text = "Ввод (русский)";
                lblOutput.Text = "Перевод (английский)";
            }
        }

        // Автодополнение
        private void txtTerm_TextChanged(object sender, TextChangedEventArgs e)
        {
            string prefix = txtTerm.Text.Trim();
            lstSuggestions.Items.Clear();
            if (string.IsNullOrEmpty(prefix)) return;

            List<string> suggestions = ServerCommunication.AutoComplete(prefix, isEnglishToRussian);
            foreach (string s in suggestions)
                lstSuggestions.Items.Add(s);
        }

        private void lstSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstSuggestions.SelectedItem == null) return;
            txtTerm.Text = lstSuggestions.SelectedItem.ToString();
            lstSuggestions.Items.Clear();
        }

        // Категории
        private void cmbMainCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cmbSubCategory.Items.Clear();
            var ci = cmbMainCategory.SelectedItem as ComboBoxItem;
            if (ci == null) return;
            string main = ci.Content.ToString();
            if (!categoryMap.ContainsKey(main)) return;
            foreach (string sub in categoryMap[main])
                cmbSubCategory.Items.Add(new ComboBoxItem { Content = sub });
            if (cmbSubCategory.Items.Count > 0)
                cmbSubCategory.SelectedIndex = 0;
        }

        private void cmbSubCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var mainCi = cmbMainCategory.SelectedItem as ComboBoxItem;
            var subCi = cmbSubCategory.SelectedItem as ComboBoxItem;
            if (mainCi == null || subCi == null) return;

            string cat = $"{mainCi.Content}>{subCi.Content}";
            lstSuggestions.Items.Clear();
            foreach (string t in ServerCommunication.CategorySearch(cat, isEnglishToRussian))
                lstSuggestions.Items.Add(t);
        }

        // История
        private void UpdateHistoryUI()
        {
            lstHistory.Items.Clear();
            foreach (string h in historyManager.SearchHistory)
                lstHistory.Items.Add(h);
        }
        private void lstHistory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstHistory.SelectedItem == null) return;
            txtTerm.Text = lstHistory.SelectedItem.ToString();
            Translate_Click(null, null);
        }

        // Избранное
        private void UpdateFavoritesUI()
        {
            lstFavorites.Items.Clear();
            foreach (string f in favoritesManager.Favorites)
                lstFavorites.Items.Add(f);
        }
        private void lstFavorites_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstFavorites.SelectedItem == null) return;
            txtTerm.Text = lstFavorites.SelectedItem.ToString();
            Translate_Click(null, null);
        }
        private void AddFavorite_Click(object sender, RoutedEventArgs e)
        {
            string term = txtTerm.Text.Trim();
            if (string.IsNullOrEmpty(term))
            {
                MessageBox.Show("Сначала введите термин.");
                return;
            }
            favoritesManager.AddFavorite(term);
            ClientDataManager.Favorites.Add(term);
            ClientDataManager.Save();
            UpdateFavoritesUI();
        }

        // Аккаунт
        private void btnAccount_Click(object sender, RoutedEventArgs e)
        {
            User u = App.Current.Properties["User"] as User;
            if (u == null)
            {
                LoginWindow lw = new LoginWindow();
                if (lw.ShowDialog() == true)
                {
                    u = lw.LoggedInUser;
                    App.Current.Properties["User"] = u;
                    UpdateAccountUI();
                }
            }
            else
            {
                AccountWindow aw = new AccountWindow();
                aw.ShowDialog();
                UpdateAccountUI();
            }
        }

        private void UpdateAccountUI()
        {
            User u = App.Current.Properties["User"] as User;
            if (u != null)
            {
                string initials = u.Login.Length >= 2
                    ? u.Login.Substring(0, 2).ToUpper()
                    : u.Login.ToUpper();
                btnAccount.Content = initials;

                if (u.Role == "admin")
                {
                    btnManageTerms.Visibility = Visibility.Visible;
                    btnReadMessages.Visibility = Visibility.Visible;
                    btnMessageAdmin.Visibility = Visibility.Collapsed;
                }
                else
                {
                    btnManageTerms.Visibility = Visibility.Collapsed;
                    btnReadMessages.Visibility = Visibility.Collapsed;
                    btnMessageAdmin.Visibility = Visibility.Visible;
                }
            }
            else
            {
                btnAccount.Content = "Войти";
                btnManageTerms.Visibility = Visibility.Collapsed;
                btnReadMessages.Visibility = Visibility.Collapsed;
                btnMessageAdmin.Visibility = Visibility.Collapsed;
            }
        }

        private void btnManageTerms_Click(object sender, RoutedEventArgs e)
        {
            TermsManagementWindow wnd = new TermsManagementWindow(categoryMap);
            wnd.ShowDialog();
        }
        private void btnMessageAdmin_Click(object sender, RoutedEventArgs e)
        {
            MessageWindow mw = new MessageWindow();
            mw.ShowDialog();
        }
        private void btnReadMessages_Click(object sender, RoutedEventArgs e)
        {
            ReadMessagesWindow rw = new ReadMessagesWindow();
            rw.ShowDialog();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            string login = App.Current.Properties["User"] is User u
                ? u.Login
                : string.Empty;

            try
            {
                ServerCommunication.Disconnect(login);
            }
            catch (Exception ex)
            {
                // В случае ошибки всё равно выходим, но сообщим об этом
                MessageBox.Show($"Не удалось отправить команду DISCONNECT: {ex.Message}",
                                "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            Application.Current.Shutdown();
        }


    }
}
