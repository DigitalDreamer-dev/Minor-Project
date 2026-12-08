using System.Configuration;
using System.Data;
using System.Windows;

namespace PGHostelLocator
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            if (!DatabaseHelper.TestConnection(out string error))
            {
                MessageBox.Show($"Warning: Unable to connect to SQL Server.\n\nDetails: {error}",
                                "Database Connection Notice", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
