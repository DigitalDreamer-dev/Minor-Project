using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PGHostelLocator
{
    public partial class OwnerWindow : Window
    {
        private ObservableCollection<PropertyItem> _allProperties;
        private ObservableCollection<PropertyItem> _filteredProperties;
        private ObservableCollection<BookingRequestItem> _bookingRequests;

        private string _selectedCategory = "ALL"; // ALL, PG, HOSTEL
        private string _selectedStatus = "ALL";   // ALL, VACANT, FULL

        public OwnerWindow()
        {
            InitializeComponent();
            LoadDummyData();
            ApplyFiltersAndStats();
        }

        private void LoadDummyData()
        {
            _allProperties = new ObservableCollection<PropertyItem>
            {
                new PropertyItem
                {
                    PropertyId = 1,
                    Name = "Kashi Residency Boys PG",
                    Locality = "Lanka, Varanasi",
                    Address = "B-24, Saket Nagar Colony, Near BHU Gate, Lanka",
                    PropertyType = "Boys PG",
                    RoomType = "Double Sharing",
                    AcType = "AC & Non-AC",
                    MonthlyRent = 6500,
                    TotalRooms = 12,
                    AvailableRooms = 4,
                    FacilitiesSummary = "Wi-Fi • Meals • Power Backup • CCTV",
                    OwnerName = "Rajesh Sharma",
                    OwnerPhone = "+91 98390 45120",
                    RoomSizeSqFt = 180
                },
                new PropertyItem
                {
                    PropertyId = 2,
                    Name = "Ganga View Girls PG",
                    Locality = "Durgakund, Varanasi",
                    Address = "Plot 18, Kabir Nagar, Durgakund Road",
                    PropertyType = "Girls PG",
                    RoomType = "Single Occupancy",
                    AcType = "AC",
                    MonthlyRent = 8200,
                    TotalRooms = 8,
                    AvailableRooms = 2,
                    FacilitiesSummary = "Wi-Fi • Meals • Laundry • Power Backup • CCTV",
                    OwnerName = "Rajesh Sharma",
                    OwnerPhone = "+91 98390 45120",
                    RoomSizeSqFt = 150
                },
                new PropertyItem
                {
                    PropertyId = 3,
                    Name = "Scholar's Hub Student Hostel",
                    Locality = "Sigra, Varanasi",
                    Address = "42-A, Shastri Nagar, Sigra",
                    PropertyType = "Co-ed Hostel",
                    RoomType = "Triple Sharing",
                    AcType = "Non-AC",
                    MonthlyRent = 4800,
                    TotalRooms = 15,
                    AvailableRooms = 0,
                    FacilitiesSummary = "Wi-Fi • Parking • Power Backup",
                    OwnerName = "Rajesh Sharma",
                    OwnerPhone = "+91 98390 45120",
                    RoomSizeSqFt = 120
                }
            };

            _filteredProperties = new ObservableCollection<PropertyItem>(_allProperties);
            PropertiesItemsControl.ItemsSource = _filteredProperties;

            _bookingRequests = new ObservableCollection<BookingRequestItem>
            {
                new BookingRequestItem
                {
                    RequestId = 101,
                    StudentName = "Ananya Verma",
                    StudentPhone = "+91 91234 56789",
                    CollegeCourse = "BCA 2nd Year • Microtek College",
                    PropertyName = "Ganga View Girls PG",
                    PreferredRoom = "Single Occupancy (AC)",
                    RequestDate = "Today, 10:15 AM",
                    Remarks = "Looking to shift from next Monday. Need meal facility.",
                    Status = "Pending"
                },
                new BookingRequestItem
                {
                    RequestId = 102,
                    StudentName = "Rohit Singh",
                    StudentPhone = "+91 98765 43210",
                    CollegeCourse = "B.Sc CS • BHU",
                    PropertyName = "Kashi Residency Boys PG",
                    PreferredRoom = "Double Sharing (Non-AC)",
                    RequestDate = "Yesterday",
                    Remarks = "Can I visit the PG tomorrow evening around 5 PM?",
                    Status = "Pending"
                }
            };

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
                bool matchAc = acFilter == "ALL ROOM TYPES" || p.AcType.Contains(acFilter);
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

            // Update Portfolio Stats
            int total = _allProperties.Count;
            int vacant = _allProperties.Count(p => p.AvailableRooms > 0);
            int full = _allProperties.Count(p => p.AvailableRooms == 0);

            TxtStatTotal.Text = total.ToString();
            TxtStatAvailable.Text = vacant.ToString();
            TxtStatOccupied.Text = full.ToString();

            int totalRooms = _allProperties.Sum(p => p.TotalRooms);
            int occupiedRooms = _allProperties.Sum(p => p.TotalRooms - p.AvailableRooms);
            int pct = totalRooms > 0 ? (int)Math.Round((double)occupiedRooms / totalRooms * 100) : 0;
            TxtOccupancyLabel.Text = $"{pct}% Occupied";
            ProgOccupancy.Value = pct;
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
            ViewDashboardSection.Visibility = Visibility.Visible;
            ViewRequestsSection.Visibility = Visibility.Collapsed;
            ViewProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavProperties_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavProperties);
            ViewDashboardSection.Visibility = Visibility.Visible;
            ViewRequestsSection.Visibility = Visibility.Collapsed;
            ViewProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavRequests_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavRequests);
            ViewDashboardSection.Visibility = Visibility.Collapsed;
            ViewRequestsSection.Visibility = Visibility.Visible;
            ViewProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavProfile_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavProfile);
            ViewDashboardSection.Visibility = Visibility.Collapsed;
            ViewRequestsSection.Visibility = Visibility.Collapsed;
            ViewProfileSection.Visibility = Visibility.Visible;
        }

        // --- FILTER HANDLERS ---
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
                modal.ResultProperty.PropertyId = _allProperties.Count + 1;
                _allProperties.Insert(0, modal.ResultProperty);
                ApplyFiltersAndStats();
            }
        }

        private void BtnEditProperty_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop)
            {
                var modal = new AddEditPropertyWindow(prop) { Owner = this };
                if (modal.ShowDialog() == true)
                {
                    ApplyFiltersAndStats();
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
                    _allProperties.Remove(prop);
                    ApplyFiltersAndStats();
                }
            }
        }

        private void BtnIncreaseRoom_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop && prop.AvailableRooms < prop.TotalRooms)
            {
                prop.AvailableRooms++;
                ApplyFiltersAndStats();
            }
        }

        private void BtnDecreaseRoom_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop && prop.AvailableRooms > 0)
            {
                prop.AvailableRooms--;
                ApplyFiltersAndStats();
            }
        }

        // --- BOOKING REQUEST & PROFILE HANDLERS ---
        private void BtnApproveRequest_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is BookingRequestItem req)
            {
                req.Status = "Approved";
                MessageBox.Show($"Booking request from {req.StudentName} approved!", "Request Approved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRejectRequest_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is BookingRequestItem req)
            {
                req.Status = "Rejected";
            }
        }

        private void BtnSaveProfile_Click(object sender, RoutedEventArgs e)
        {
            TxtSidebarOwnerName.Text = TxtProfileName.Text.ToUpper();
            TxtSidebarOwnerEmail.Text = TxtProfileEmail.Text;
            MessageBox.Show("Profile updated successfully!", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                MainWindow loginWindow = new MainWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}