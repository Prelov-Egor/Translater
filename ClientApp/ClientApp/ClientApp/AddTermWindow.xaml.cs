using System;
using System.Collections.Generic;
using System.Windows;

namespace ClientApp
{
    public partial class AddTermWindow : Window
    {
        private Dictionary<string, List<string>> _categoryMap;

        public AddTermWindow(Dictionary<string, List<string>> categoryMap)
        {
            InitializeComponent();
            _categoryMap = categoryMap;
            // заполняем cmbMainCat
            foreach (var main in _categoryMap.Keys)
                cmbMainCat.Items.Add(main);
            if (cmbMainCat.Items.Count > 0) cmbMainCat.SelectedIndex = 0;
        }

        private void cmbMainCat_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            cmbSubCat.Items.Clear();
            var main = cmbMainCat.SelectedItem as string;
            foreach (var sub in _categoryMap[main])
                cmbSubCat.Items.Add(sub);
            if (cmbSubCat.Items.Count > 0) cmbSubCat.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // валидируем
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) || string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show("English и Russian обязательны.");
                return;
            }
            var term = new TermEntry
            {
                English = txtEnglish.Text.Trim(),
                Russian = txtRussian.Text.Trim(),
                Alternatives = new List<string>(txtAlts.Text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)),
                Context = txtContext.Text.Trim(),
                Category = $"{cmbMainCat.SelectedItem}>{cmbSubCat.SelectedItem}"
            };
            var ok = ServerCommunication.AddTerm(term);
            MessageBox.Show(ok ? "Термин добавлен" : "Ошибка при добавлении");
            if (ok) this.DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
