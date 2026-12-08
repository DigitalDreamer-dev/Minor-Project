using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PGHostelLocator
{
    public partial class PropertyDetailsWindow : Window
    {
        private readonly PropertyItem _property;
        private List<string> _validPhotos = new List<string>();
        private int _currentPhotoIndex = 0;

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
                _validPhotos = _property.ImagePaths
                    .Where(p => !string.IsNullOrWhiteSpace(p) && (File.Exists(p) || p.StartsWith("http", StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (_validPhotos.Count > 0)
                {
                    GalleryThumbnails.ItemsSource = _validPhotos;
                    PhotoCounterBadge.Visibility = Visibility.Visible;
                    ShowPhotoAt(0);
                }
            }

            BtnPrevPhoto.Visibility = _validPhotos.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
            BtnNextPhoto.Visibility = _validPhotos.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ShowPhotoAt(int index)
        {
            if (_validPhotos == null || _validPhotos.Count == 0) return;
            _currentPhotoIndex = (index + _validPhotos.Count) % _validPhotos.Count;
            SetMainImage(_validPhotos[_currentPhotoIndex]);
            TxtPhotoCounter.Text = $"{_currentPhotoIndex + 1} / {_validPhotos.Count}  •  Click to enlarge";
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

        private void BtnPrevPhoto_Click(object sender, RoutedEventArgs e) => ShowPhotoAt(_currentPhotoIndex - 1);

        private void BtnNextPhoto_Click(object sender, RoutedEventArgs e) => ShowPhotoAt(_currentPhotoIndex + 1);

        private void Thumbnail_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is string path)
            {
                int idx = _validPhotos.IndexOf(path);
                if (idx >= 0) ShowPhotoAt(idx);
                else SetMainImage(path);
            }
        }

        private void ImgMainPreview_Click(object sender, MouseButtonEventArgs e)
        {
            if (_validPhotos == null || _validPhotos.Count == 0) return;

            var viewer = new Window
            {
                Title = $"{_property.Name} - Photo {_currentPhotoIndex + 1} of {_validPhotos.Count}",
                Width = 920,
                Height = 640,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = Brushes.Black,
                Content = new Image
                {
                    Source = new BitmapImage(new Uri(_validPhotos[_currentPhotoIndex])),
                    Stretch = Stretch.Uniform
                }
            };
            viewer.ShowDialog();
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