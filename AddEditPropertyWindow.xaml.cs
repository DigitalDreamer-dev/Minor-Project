using Microsoft.Win32;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PGHostelLocator
{
    public partial class AddEditPropertyWindow : Window
    {
        public PropertyItem ResultProperty { get; private set; }
        private readonly ObservableCollection<string> _selectedPhotos = new ObservableCollection<string>();

        public AddEditPropertyWindow(PropertyItem existing = null)
        {
            InitializeComponent();
            PhotoPreviewList.ItemsSource = _selectedPhotos;

            if (existing != null)
            {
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
            TxtRoomSize.Text = p.RoomSizeSqFt.ToString();
            TxtRent.Text = p.MonthlyRent.ToString("0");
            TxtTotalRooms.Text = p.TotalRooms.ToString();
            TxtAvailableRooms.Text = p.AvailableRooms.ToString();
            TxtMapUrl.Text = p.MapUrl;

            SelectComboByText(CmbPropertyType, p.PropertyType);
            SelectComboByText(CmbRoomType, p.RoomType);
            SelectComboByText(CmbAcType, p.AcType);

            if (p.ImagePaths != null)
            {
                foreach (var path in p.ImagePaths)
                    _selectedPhotos.Add(path);
                UpdatePhotoHint();
            }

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

        private void BtnUploadPhotos_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Property & Vacant Room Photos",
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                Multiselect = true
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string file in dialog.FileNames)
                {
                    if (_selectedPhotos.Count >= 5)
                    {
                        MessageBox.Show("You can upload up to 5 photos per listing.", "Limit Reached", MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                    }
                    if (!_selectedPhotos.Contains(file))
                        _selectedPhotos.Add(file);
                }
                UpdatePhotoHint();
            }
        }

        private void BtnRemovePhoto_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is string path)
            {
                _selectedPhotos.Remove(path);
                UpdatePhotoHint();
            }
        }

        private void UpdatePhotoHint()
        {
            TxtPhotoCountHint.Text = _selectedPhotos.Count == 0
                ? "Supported formats: JPG, PNG (Max 5 photos)"
                : $"{_selectedPhotos.Count} photo(s) attached (Building & Vacant Room)";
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

            if (!int.TryParse(TxtRoomSize.Text, out int roomSize) || roomSize < 40)
            {
                MessageBox.Show("Please enter a valid room area in square feet (e.g., 150).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                MessageBox.Show("Vacant rooms must be between 0 and Total Rooms.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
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
            ResultProperty.RoomSizeSqFt = roomSize;
            ResultProperty.MonthlyRent = rent;
            ResultProperty.TotalRooms = totalRooms;
            ResultProperty.AvailableRooms = availRooms;
            ResultProperty.FacilitiesSummary = facilities.Count > 0 ? string.Join(" • ", facilities) : "Basic Amenities";
            ResultProperty.ImagePaths = _selectedPhotos.ToList();
            ResultProperty.OwnerName = string.IsNullOrWhiteSpace(SessionManager.FullName) ? "Owner" : SessionManager.FullName;
            ResultProperty.OwnerPhone = string.IsNullOrWhiteSpace(SessionManager.Phone) ? "" : SessionManager.Phone;
            ResultProperty.MapUrl = TxtMapUrl.Text.Trim();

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