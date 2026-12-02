
using System.Windows;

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
            string email = EmailTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))

            {
                MessageBox.Show("Please enter email and password.");
                return;
            }

            if (RoleComboBox.SelectedIndex == 1)
            {
                OwnerWindow ownerWindow = new OwnerWindow();

                ownerWindow.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show("Student Dashboard will be created next.");
            }
        }

    }
}