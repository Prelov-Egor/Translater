using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ClientApp
{
    public partial class EditTermWindow : Window
    {
        public TermEntry Term { get; private set; }
        private readonly Dictionary<string, List<string>> _categoryMap;
        private readonly bool _isNew;
        private readonly string _originalEnglish;

        // Редактирование существующего
        public EditTermWindow(TermEntry existing, Dictionary<string, List<string>> categoryMap)
        {
            InitializeComponent();
            _categoryMap = categoryMap;
            _isNew = false;
            _originalEnglish = existing.English;
            LoadCategories();

            txtEnglish.Text = existing.English;
            txtRussian.Text = existing.Russian;
            txtAlts.Text = string.Join(";", existing.Alternatives);
            txtContext.Text = existing.Context;

            var parts = existing.Category.Split('>');
            cmbMainCat.SelectedItem = parts[0];
            cmbMainCat_SelectionChanged(null, null);
            if (parts.Length > 1)
                cmbSubCat.SelectedItem = parts[1];
        }

        // Добавление нового
        public EditTermWindow(Dictionary<string, List<string>> categoryMap)
        {
            InitializeComponent();
            _categoryMap = categoryMap;
            _isNew = true;
            _originalEnglish = null;
            LoadCategories();
        }

        private void LoadCategories()
        {
            cmbMainCat.ItemsSource = _categoryMap.Keys;
        }

        private void cmbMainCat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbMainCat.SelectedItem is string main && _categoryMap.ContainsKey(main))
            {
                cmbSubCat.ItemsSource = _categoryMap[main];
                cmbSubCat.SelectedIndex = 0;
            }
            else
            {
                cmbSubCat.ItemsSource = null;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show("Поля English и Russian обязательны.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbMainCat.SelectedItem == null || cmbSubCat.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию и подкатегорию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Term = new TermEntry
            {
                English = txtEnglish.Text.Trim(),
                Russian = txtRussian.Text.Trim(),
                Alternatives = txtAlts.Text
                                   .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(a => a.Trim()).ToList(),
                Context = txtContext.Text.Trim(),
                Category = $"{cmbMainCat.SelectedItem}>{cmbSubCat.SelectedItem}"
            };

            bool ok = _isNew
                ? ServerCommunication.AddTerm(Term)
                : ServerCommunication.EditTerm(_originalEnglish, Term);

            if (!ok)
            {
                MessageBox.Show("Ошибка при сохранении на сервере.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
