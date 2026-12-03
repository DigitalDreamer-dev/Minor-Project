using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PGHostelLocator
{
    public partial class AddEditPropertyWindow : Window
    {
        public PropertyItem ResultProperty { get; private set; }
        private readonly bool _isEditMode;

        public AddEditPropertyWindow(PropertyItem existing = null)
        {
            InitializeComponent();
            if (existing != null)
            {
                _isEditMode = true;
                ResultProperty = existing;
                TxtModalTitle.Text = "Update Property Details";
                BtnSave.Content = "Update Property";
                PopulateFields(existing);
            }
            else
            {
                ResultProperty = new PropertyItem();
            }
        }

        private void PopulateFields(PropertyItem p)
        {
            TxtName.Text = p.Name;
            TxtLocality.Text = p.Locality;
            TxtAddress.Text = p.Address;
            TxtRent.Text = p.MonthlyRent.ToString("0");
            TxtTotalRooms.Text = p.TotalRooms.ToString();
            TxtAvailableRooms.Text = p.AvailableRooms.ToString();

            SelectComboByText(CmbPropertyType, p.PropertyType);
            SelectComboByText(CmbRoomType, p.RoomType);
            SelectComboByText(CmbAcType, p.AcType);

            string fac = p.FacilitiesSummary ?? "";
            ChkWifi.IsChecked = fac.Contains("Wi-Fi");
            ChkFood.IsChecked = fac.Contains("Meals");
            ChkLaundry.IsChecked = fac.Contains("Laundry");
            ChkPower.IsChecked = fac.Contains("Power Backup");
            ChkParking.IsChecked = fac.Contains("Parking");
            ChkSecurity.IsChecked = fac.Contains("CCTV");
        }

        private void SelectComboByText(ComboBox combo, string value)
        {
            foreach (ComboBoxItem item in combo.Items)
            {
                if (item.Content?.ToString() == value)
                {
                    combo.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) ||
                string.IsNullOrWhiteSpace(TxtLocality.Text) ||
                string.IsNullOrWhiteSpace(TxtAddress.Text))
            {
                MessageBox.Show("Please fill in Property Name, Locality, and Full Address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtRent.Text, out decimal rent) || rent <= 0)
            {
                MessageBox.Show("Please enter a valid monthly rent amount.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtTotalRooms.Text, out int totalRooms) || totalRooms <= 0 ||
                !int.TryParse(TxtAvailableRooms.Text, out int availRooms) || availRooms < 0 || availRooms > totalRooms)
            {
                MessageBox.Show("Available rooms must be between 0 and Total Rooms.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var facilities = new List<string>();
            if (ChkWifi.IsChecked == true) facilities.Add("Wi-Fi");
            if (ChkFood.IsChecked == true) facilities.Add("Meals");
            if (ChkLaundry.IsChecked == true) facilities.Add("Laundry");
            if (ChkPower.IsChecked == true) facilities.Add("Power Backup");
            if (ChkParking.IsChecked == true) facilities.Add("Parking");
            if (ChkSecurity.IsChecked == true) facilities.Add("CCTV");

            ResultProperty.Name = TxtName.Text.Trim();
            ResultProperty.Locality = TxtLocality.Text.Trim();
            ResultProperty.Address = TxtAddress.Text.Trim();
            ResultProperty.PropertyType = (CmbPropertyType.SelectedItem as ComboBoxItem)?.Content.ToString();
            ResultProperty.RoomType = (CmbRoomType.SelectedItem as ComboBoxItem)?.Content.ToString();
            ResultProperty.AcType = (CmbAcType.SelectedItem as ComboBoxItem)?.Content.ToString();
            ResultProperty.MonthlyRent = rent;
            ResultProperty.TotalRooms = totalRooms;
            ResultProperty.AvailableRooms = availRooms;
            ResultProperty.FacilitiesSummary = facilities.Count > 0 ? string.Join(" • ", facilities) : "Basic Amenities";
            ResultProperty.OwnerName = "Rajesh Sharma";
            ResultProperty.OwnerPhone = "+91 98390 45120";

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}