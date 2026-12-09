using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace PGHostelLocator
{
    public partial class OwnerWindow : Window
    {
        private ObservableCollection<PropertyItem> _allProperties;
        private ObservableCollection<PropertyItem> _filteredProperties;
        private ObservableCollection<PropertyItem> _myPropertiesGridList;
        private ObservableCollection<BookingRequestItem> _bookingRequests;

        private string _selectedCategory = "ALL"; // ALL, PG, HOSTEL
        private string _selectedStatus = "ALL";   // ALL, VACANT, FULL
        private string _selectedOwnerImagePath = "";

        public OwnerWindow()
        {
            InitializeComponent();
            LoadOwnerProfileHeader();
            LoadOwnerDataFromDb();
            ApplyFiltersAndStats();
            ApplyMyPropertiesSearch();
        }

        private void LoadOwnerProfileHeader()
        {
            if (!string.IsNullOrWhiteSpace(SessionManager.FullName))
            {
                TxtSidebarOwnerName.Text = SessionManager.FullName.ToUpper();
                TxtSidebarOwnerEmail.Text = SessionManager.Email;
                TxtProfileName.Text = SessionManager.FullName;
                TxtProfileEmail.Text = SessionManager.Email;
                TxtProfilePhone.Text = SessionManager.Phone;
                TxtOwnerCardName.Text = SessionManager.FullName;

                if (!string.IsNullOrWhiteSpace(SessionManager.ProfileImagePath) && File.Exists(SessionManager.ProfileImagePath))
                {
                    _selectedOwnerImagePath = SessionManager.ProfileImagePath;
                    ApplyOwnerAvatarImage(_selectedOwnerImagePath);
                }
            }
        }

        private void ApplyOwnerAvatarImage(string path)
        {
            try
            {
                var bmp = new BitmapImage(new Uri(path));
                ProfileAvatarBrush.ImageSource = bmp;
                ImgOwnerProfileAvatar.Visibility = Visibility.Visible;
                TxtOwnerProfileDefaultIcon.Visibility = Visibility.Collapsed;

                SidebarAvatarBrush.ImageSource = bmp;
                ImgSidebarOwnerAvatar.Visibility = Visibility.Visible;
                TxtSidebarAvatarIcon.Visibility = Visibility.Collapsed;
            }
            catch
            {
                ImgOwnerProfileAvatar.Visibility = Visibility.Collapsed;
                TxtOwnerProfileDefaultIcon.Visibility = Visibility.Visible;
                ImgSidebarOwnerAvatar.Visibility = Visibility.Collapsed;
                TxtSidebarAvatarIcon.Visibility = Visibility.Visible;
            }
        }

        private void LoadOwnerDataFromDb()
        {
            int? ownerId = SessionManager.CurrentUserId > 0 ? SessionManager.CurrentUserId : (int?)null;
            var dbProps = DatabaseHelper.GetAllProperties(ownerId);
            _allProperties = new ObservableCollection<PropertyItem>(dbProps);
            _filteredProperties = new ObservableCollection<PropertyItem>(_allProperties);
            _myPropertiesGridList = new ObservableCollection<PropertyItem>(_allProperties);

            PropertiesItemsControl.ItemsSource = _filteredProperties;
            MyPropertiesCardsControl.ItemsSource = _myPropertiesGridList;

            _bookingRequests = new ObservableCollection<BookingRequestItem>(DatabaseHelper.GetOwnerRequests(ownerId));
            RequestsItemsControl.ItemsSource = _bookingRequests;
        }

        private void ApplyFiltersAndStats()
        {
            if (_allProperties == null) return;

            string query = (TxtSearchProperty?.Text ?? "").Trim().ToLower();
            string locality = (CmbLocalityFilter?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "ALL LOCALITIES";
            string acFilter = (CmbAcFilter?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "ALL ROOM TYPES";

            var results = _allProperties.Where(p =>
            {
                bool matchSearch = string.IsNullOrEmpty(query) ||
                                   p.Name.ToLower().Contains(query) ||
                                   p.Locality.ToLower().Contains(query);

                bool matchLocality = locality == "ALL LOCALITIES" || p.Locality.Equals(locality, StringComparison.OrdinalIgnoreCase);
                bool matchCategory = _selectedCategory == "ALL" || p.CategoryTag == _selectedCategory;

                bool matchAc = acFilter == "ALL ROOM TYPES" ||
                               (acFilter == "AC" && p.AcType != null && p.AcType.Contains("AC") && !p.AcType.Equals("Non-AC", StringComparison.OrdinalIgnoreCase)) ||
                               (acFilter == "Non-AC" && p.AcType != null && p.AcType.Contains("Non-AC"));

                bool matchStatus = _selectedStatus == "ALL" ||
                                   (_selectedStatus == "VACANT" && p.AvailableRooms > 0) ||
                                   (_selectedStatus == "FULL" && p.AvailableRooms == 0);

                return matchSearch && matchLocality && matchCategory && matchAc && matchStatus;
            }).ToList();

            _filteredProperties.Clear();
            foreach (var item in results)
                _filteredProperties.Add(item);

            TxtResultCount.Text = $" ({_filteredProperties.Count})";
            EmptyPropertiesCard.Visibility = _filteredProperties.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            int total = _allProperties.Count;
            int vacant = _allProperties.Count(p => p.AvailableRooms > 0);
            int full = _allProperties.Count(p => p.AvailableRooms == 0);

            TxtStatTotal.Text = total.ToString();
            TxtStatAvailable.Text = vacant.ToString();
            TxtStatOccupied.Text = full.ToString();
            TxtOwnerCardPropsBadge.Text = $"{total} Listed Properties";

            int totalRooms = _allProperties.Sum(p => p.TotalRooms);
            int occupiedRooms = _allProperties.Sum(p => p.TotalRooms - p.AvailableRooms);
            int pct = totalRooms > 0 ? (int)Math.Round((double)occupiedRooms / totalRooms * 100) : 0;
            TxtOccupancyLabel.Text = $"{pct}% Occupied";
            ProgOccupancy.Value = pct;

            int pendingCount = _bookingRequests != null ? _bookingRequests.Count(r => r.IsPending) : 0;
            BtnPendingRequestsPill.Content = $"{pendingCount} PENDING REQUESTS";
        }

        // --- MY PROPERTIES HERO SEARCH ---
        private void ApplyMyPropertiesSearch()
        {
            if (_allProperties == null || _myPropertiesGridList == null) return;

            string q = (TxtMyPropSearch?.Text ?? "").Trim().ToLower();
            TxtMyPropSearchPlaceholder.Visibility = string.IsNullOrEmpty(TxtMyPropSearch?.Text) ? Visibility.Visible : Visibility.Collapsed;

            var matched = _allProperties.Where(p =>
                string.IsNullOrEmpty(q) ||
                p.Name.ToLower().Contains(q) ||
                p.Locality.ToLower().Contains(q) ||
                p.PropertyType.ToLower().Contains(q) ||
                p.AcType.ToLower().Contains(q)).ToList();

            _myPropertiesGridList.Clear();
            foreach (var item in matched)
                _myPropertiesGridList.Add(item);

            TxtMyPropCardsCount.Text = $" ({_myPropertiesGridList.Count})";
            EmptyMyPropertiesCard.Visibility = _myPropertiesGridList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TxtMyPropSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyMyPropertiesSearch();
        private void BtnMyPropSearch_Click(object sender, RoutedEventArgs e) => ApplyMyPropertiesSearch();
        private void BtnResetMyPropSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtMyPropSearch.Text = "";
            ApplyMyPropertiesSearch();
        }

        // --- SIDEBAR NAVIGATION ---
        private void SetActiveNav(Button activeBtn)
        {
            var defaultStyle = (Style)FindResource("SidebarNavButton");
            var activeStyle = (Style)FindResource("SidebarActiveButton");

            NavDashboard.Style = defaultStyle;
            NavProperties.Style = defaultStyle;
            NavAddProperty.Style = defaultStyle;
            NavRequests.Style = defaultStyle;
            NavProfile.Style = defaultStyle;

            activeBtn.Style = activeStyle;
        }

        private void NavDashboard_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavDashboard);
            OwnerWorkspaceScroll.Visibility = Visibility.Visible;
            ViewDashboardSection.Visibility = Visibility.Visible;
            PortfolioStatsPanel.Visibility = Visibility.Visible;
            ViewMyPropertiesSection.Visibility = Visibility.Collapsed;
            ViewRequestsSection.Visibility = Visibility.Collapsed;
            ViewProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavProperties_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavProperties);
            OwnerWorkspaceScroll.Visibility = Visibility.Visible;
            ViewDashboardSection.Visibility = Visibility.Collapsed;
            ViewMyPropertiesSection.Visibility = Visibility.Visible;
            ViewRequestsSection.Visibility = Visibility.Collapsed;
            ViewProfileSection.Visibility = Visibility.Collapsed;
            ApplyMyPropertiesSearch();
        }

        private void NavRequests_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavRequests);
            OwnerWorkspaceScroll.Visibility = Visibility.Visible;
            ViewDashboardSection.Visibility = Visibility.Collapsed;
            ViewMyPropertiesSection.Visibility = Visibility.Collapsed;
            ViewRequestsSection.Visibility = Visibility.Visible;
            ViewProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavProfile_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavProfile);
            OwnerWorkspaceScroll.Visibility = Visibility.Collapsed;
            ViewDashboardSection.Visibility = Visibility.Collapsed;
            ViewMyPropertiesSection.Visibility = Visibility.Collapsed;
            ViewRequestsSection.Visibility = Visibility.Collapsed;
            ViewProfileSection.Visibility = Visibility.Visible;
        }

        // --- DASHBOARD FILTER HANDLERS ---
        private void FilterControls_Changed(object sender, RoutedEventArgs e) => ApplyFiltersAndStats();

        private void CategoryFilter_Click(object sender, RoutedEventArgs e)
        {
            var clicked = sender as Button;
            var darkBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#14284B"));
            var textGray = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#475569"));

            BtnCatAll.Background = Brushes.Transparent; BtnCatAll.Foreground = textGray;
            BtnCatPG.Background = Brushes.Transparent; BtnCatPG.Foreground = textGray;
            BtnCatHostel.Background = Brushes.Transparent; BtnCatHostel.Foreground = textGray;

            clicked.Background = darkBrush;
            clicked.Foreground = Brushes.White;

            if (clicked == BtnCatPG) _selectedCategory = "PG";
            else if (clicked == BtnCatHostel) _selectedCategory = "HOSTEL";
            else _selectedCategory = "ALL";

            ApplyFiltersAndStats();
        }

        private void StatusFilter_Click(object sender, RoutedEventArgs e)
        {
            var clicked = sender as Button;
            var activeBlue = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));
            var inactiveNavy = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1B3560"));
            var lightText = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CBD5E1"));

            BtnStatusAll.Background = inactiveNavy; BtnStatusAll.Foreground = lightText;
            BtnStatusVacant.Background = inactiveNavy; BtnStatusVacant.Foreground = lightText;
            BtnStatusFull.Background = inactiveNavy; BtnStatusFull.Foreground = lightText;

            clicked.Background = activeBlue;
            clicked.Foreground = Brushes.White;

            if (clicked == BtnStatusVacant) _selectedStatus = "VACANT";
            else if (clicked == BtnStatusFull) _selectedStatus = "FULL";
            else _selectedStatus = "ALL";

            ApplyFiltersAndStats();
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            TxtSearchProperty.Text = "";
            CmbLocalityFilter.SelectedIndex = 0;
            CmbAcFilter.SelectedIndex = 0;
            CategoryFilter_Click(BtnCatAll, null);
            StatusFilter_Click(BtnStatusAll, null);
        }

        // --- PROPERTY CRUD HANDLERS ---
        private void BtnAddNewProperty_Click(object sender, RoutedEventArgs e)
        {
            var modal = new AddEditPropertyWindow { Owner = this };
            if (modal.ShowDialog() == true)
            {
                int ownerId = SessionManager.CurrentUserId > 0 ? SessionManager.CurrentUserId : 1;
                DatabaseHelper.SaveProperty(modal.ResultProperty, ownerId, isUpdate: false);
                _allProperties.Insert(0, modal.ResultProperty);
                ApplyFiltersAndStats();
                ApplyMyPropertiesSearch();
            }
        }

        private void BtnEditProperty_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop)
            {
                var modal = new AddEditPropertyWindow(prop) { Owner = this };
                if (modal.ShowDialog() == true)
                {
                    int ownerId = SessionManager.CurrentUserId > 0 ? SessionManager.CurrentUserId : 1;
                    DatabaseHelper.SaveProperty(prop, ownerId, isUpdate: true);
                    ApplyFiltersAndStats();
                    ApplyMyPropertiesSearch();
                }
            }
        }

        private void BtnDeleteProperty_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop)
            {
                var confirm = MessageBox.Show($"Remove '{prop.Name}' from your listings?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm == MessageBoxResult.Yes)
                {
                    DatabaseHelper.DeleteProperty(prop.PropertyId);
                    _allProperties.Remove(prop);
                    ApplyFiltersAndStats();
                    ApplyMyPropertiesSearch();
                }
            }
        }

        private void BtnIncreaseRoom_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop && prop.AvailableRooms < prop.TotalRooms)
            {
                prop.AvailableRooms++;
                DatabaseHelper.UpdateRoomAvailability(prop.PropertyId, prop.AvailableRooms);
                ApplyFiltersAndStats();
            }
        }

        private void BtnDecreaseRoom_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop && prop.AvailableRooms > 0)
            {
                prop.AvailableRooms--;
                DatabaseHelper.UpdateRoomAvailability(prop.PropertyId, prop.AvailableRooms);
                ApplyFiltersAndStats();
            }
        }

        // --- BOOKING REQUEST & PROFILE HANDLERS ---
        private void BtnApproveRequest_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is BookingRequestItem req)
            {
                DatabaseHelper.UpdateBookingStatus(req.RequestId, "Approved");
                req.Status = "Approved";
                MessageBox.Show($"Booking request from {req.StudentName} approved!", "Request Approved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRejectRequest_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is BookingRequestItem req)
            {
                DatabaseHelper.UpdateBookingStatus(req.RequestId, "Rejected");
                req.Status = "Rejected";
            }
        }

        private void BtnUploadOwnerPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Select Owner Profile Photo",
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProfilePhotos");
                Directory.CreateDirectory(folder);
                string destPath = Path.Combine(folder, $"owner_{SessionManager.CurrentUserId}_{Path.GetFileName(dlg.FileName)}");
                File.Copy(dlg.FileName, destPath, overwrite: true);

                _selectedOwnerImagePath = destPath;
                ApplyOwnerAvatarImage(_selectedOwnerImagePath);
            }
        }

        private void BtnSaveProfile_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtProfileName.Text.Trim();
            string email = TxtProfileEmail.Text.Trim();
            string phone = TxtProfilePhone.Text.Trim();

            if (SessionManager.CurrentUserId > 0)
            {
                DatabaseHelper.UpdateOwnerProfile(SessionManager.CurrentUserId, name, email, phone, _selectedOwnerImagePath);
            }

            SessionManager.FullName = name;
            SessionManager.Email = email;
            SessionManager.Phone = phone;
            SessionManager.ProfileImagePath = _selectedOwnerImagePath;

            TxtSidebarOwnerName.Text = name.ToUpper();
            TxtSidebarOwnerEmail.Text = email;
            TxtOwnerCardName.Text = name;

            MessageBox.Show("Owner profile & photo updated successfully!", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                SessionManager.Clear();
                MainWindow loginWindow = new MainWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}