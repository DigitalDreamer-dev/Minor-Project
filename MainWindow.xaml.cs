using System.Windows;
using System.Windows.Controls;

namespace PGHostelLocator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (role == "PG / Hostel Owner")
            {
                new OwnerWindow().Show();
            }
            else
            {
                new StudentWindow().Show();
            }
            this.Close();
        }
    }
}