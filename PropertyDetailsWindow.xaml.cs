using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace PGHostelLocator
{
    public partial class PropertyDetailsWindow : Window
    {
        private readonly PropertyItem _property;
        public BookingRequestItem CreatedRequest { get; private set; }

        public PropertyDetailsWindow(PropertyItem property)
        {
            InitializeComponent();
            _property = property;
            LoadDetails();
        }

        private void LoadDetails()
        {
            TxtPropName.Text = _property.Name;
            TxtPropType.Text = _property.PropertyType;
            TxtRoomSize.Text = _property.FormattedRoomSize;
            TxtFullAddress.Text = $"{_property.Address} ({_property.Locality})";
            TxtMapLocality.Text = _property.Locality;
            TxtRent.Text = _property.FormattedRent;
            TxtAvailability.Text = _property.AvailabilityText;
            TxtRoomSpecs.Text = $"{_property.RoomType} • {_property.AcType} • {_property.FormattedRoomSize}";
            TxtFacilities.Text = _property.FacilitiesSummary;
            TxtOwnerName.Text = _property.OwnerName;
            TxtOwnerPhone.Text = _property.OwnerPhone;

            if (_property.AvailableRooms == 0)
            {
                BtnSendRequest.IsEnabled = false;
                BtnSendRequest.Content = "Currently Full";
            }

            if (_property.ImagePaths != null && _property.ImagePaths.Count > 0)
            {
                GalleryThumbnails.ItemsSource = _property.ImagePaths;
                SetMainImage(_property.ImagePaths.First());
            }
        }

        private void SetMainImage(string path)
        {
            try
            {
                ImgMainPreview.Source = new BitmapImage(new Uri(path));
                ImgMainPreview.Visibility = Visibility.Visible;
                DefaultGalleryBanner.Visibility = Visibility.Collapsed;
            }
            catch
            {
                ImgMainPreview.Visibility = Visibility.Collapsed;
                DefaultGalleryBanner.Visibility = Visibility.Visible;
            }
        }

        private void Thumbnail_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is string path)
                SetMainImage(path);
        }

        private void BtnLocateOnMap_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = _property.EffectiveMapUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open browser for map: " + ex.Message, "Map Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSendRequest_Click(object sender, RoutedEventArgs e)
        {
            int studentId = SessionManager.CurrentUserId > 0 ? SessionManager.CurrentUserId : 4;
            string preferredRoom = $"{_property.RoomType} ({_property.AcType})";
            string remarks = TxtStudentRemarks.Text.Trim();

            int newRequestId = DatabaseHelper.CreateBookingRequest(_property.PropertyId, studentId, preferredRoom, remarks);

            CreatedRequest = new BookingRequestItem
            {
                RequestId = newRequestId,
                StudentName = string.IsNullOrWhiteSpace(SessionManager.FullName) ? "Student" : SessionManager.FullName,
                StudentPhone = SessionManager.Phone ?? "",
                CollegeCourse = "Student Applicant",
                PropertyName = _property.Name,
                PreferredRoom = preferredRoom,
                RequestDate = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt"),
                Remarks = remarks,
                Status = "Pending"
            };

            MessageBox.Show($"Booking inquiry sent to {_property.OwnerName}! You can track its status in 'My Requests'.",
                            "Inquiry Sent", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}