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
                OwnerWindow ownerWindow = new OwnerWindow();
                ownerWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Student Dashboard is being built next! Select 'PG / Hostel Owner' to preview the Owner Dashboard right now.",
                                "Student Login", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}