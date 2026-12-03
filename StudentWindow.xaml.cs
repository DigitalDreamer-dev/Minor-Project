using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PGHostelLocator
{
    public partial class StudentWindow : Window
    {
        private ObservableCollection<PropertyItem> _allListings;
        private ObservableCollection<PropertyItem> _filteredListings;
        private ObservableCollection<BookingRequestItem> _myRequests;

        private string _selectedCategory = "ALL"; // ALL, PG, HOSTEL

        public StudentWindow()
        {
            InitializeComponent();
            LoadListings();
            ApplyFilters();
        }

        private void LoadListings()
        {
            _allListings = new ObservableCollection<PropertyItem>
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
                    RoomSizeSqFt = 180,
                    MonthlyRent = 6500,
                    TotalRooms = 12,
                    AvailableRooms = 4,
                    FacilitiesSummary = "Wi-Fi • Meals • Power Backup • CCTV",
                    OwnerName = "Rajesh Sharma",
                    OwnerPhone = "+91 98390 45120"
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
                    RoomSizeSqFt = 150,
                    MonthlyRent = 8200,
                    TotalRooms = 8,
                    AvailableRooms = 2,
                    FacilitiesSummary = "Wi-Fi • Meals • Laundry • Power Backup • CCTV",
                    OwnerName = "Rajesh Sharma",
                    OwnerPhone = "+91 98390 45120"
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
                    RoomSizeSqFt = 210,
                    MonthlyRent = 4800,
                    TotalRooms = 15,
                    AvailableRooms = 3,
                    FacilitiesSummary = "Wi-Fi • Parking • Power Backup",
                    OwnerName = "Suresh Pandey",
                    OwnerPhone = "+91 94152 88901"
                },
                new PropertyItem
                {
                    PropertyId = 4,
                    Name = "Saraswati Girls Hostel",
                    Locality = "Bhelupur, Varanasi",
                    Address = "14, Gurudham Colony, Bhelupur",
                    PropertyType = "Girls PG",
                    RoomType = "Double Sharing",
                    AcType = "Non-AC",
                    RoomSizeSqFt = 165,
                    MonthlyRent = 5500,
                    TotalRooms = 10,
                    AvailableRooms = 5,
                    FacilitiesSummary = "Wi-Fi • Meals • Power Backup • CCTV",
                    OwnerName = "Meena Tiwari",
                    OwnerPhone = "+91 99350 77412"
                }
            };

            _filteredListings = new ObservableCollection<PropertyItem>(_allListings);
            StudentPropertiesList.ItemsSource = _filteredListings;

            _myRequests = new ObservableCollection<BookingRequestItem>
            {
                new BookingRequestItem
                {
                    RequestId = 101,
                    PropertyName = "Ganga View Girls PG",
                    PreferredRoom = "Single Occupancy (AC)",
                    RequestDate = "Today, 10:15 AM",
                    Remarks = "Looking to shift from next Monday. Need meal facility.",
                    Status = "Pending"
                }
            };
            MyRequestsList.ItemsSource = _myRequests;
            TxtSidebarReqCount.Text = $"{_myRequests.Count} Request Sent";
        }

        private void ApplyFilters()
        {
            if (_allListings == null) return;

            string query = (TxtSearch?.Text ?? "").Trim().ToLower();
            string locality = (CmbLocality?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "ALL LOCALITIES";
            string genderType = (CmbGenderType?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "BOYS & GIRLS (ALL)";
            string ac = (CmbAc?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "AC & NON-AC";
            string budget = (CmbBudget?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "ANY BUDGET";

            decimal maxRent = decimal.MaxValue;
            if (budget.Contains("5,000")) maxRent = 5000;
            else if (budget.Contains("7,000")) maxRent = 7000;
            else if (budget.Contains("10,000")) maxRent = 10000;

            var results = _allListings.Where(p =>
            {
                bool matchSearch = string.IsNullOrEmpty(query) ||
                                   p.Name.ToLower().Contains(query) ||
                                   p.Locality.ToLower().Contains(query) ||
                                   p.Address.ToLower().Contains(query);

                bool matchLocality = locality == "ALL LOCALITIES" || p.Locality.Equals(locality, StringComparison.OrdinalIgnoreCase);
                bool matchGender = genderType == "BOYS & GIRLS (ALL)" || p.PropertyType.Equals(genderType, StringComparison.OrdinalIgnoreCase);
                bool matchCategory = _selectedCategory == "ALL" || p.CategoryTag == _selectedCategory;
                bool matchAc = ac == "AC & NON-AC" || p.AcType.Contains(ac);
                bool matchBudget = p.MonthlyRent <= maxRent;

                bool matchWifi = ChkFilterWifi?.IsChecked != true || (p.FacilitiesSummary ?? "").Contains("Wi-Fi");
                bool matchMeals = ChkFilterMeals?.IsChecked != true || (p.FacilitiesSummary ?? "").Contains("Meals");
                bool matchPower = ChkFilterPower?.IsChecked != true || (p.FacilitiesSummary ?? "").Contains("Power Backup");
                bool matchVacant = ChkFilterVacantOnly?.IsChecked != true || p.AvailableRooms > 0;

                return matchSearch && matchLocality && matchGender && matchCategory && matchAc && matchBudget &&
                       matchWifi && matchMeals && matchPower && matchVacant;
            }).ToList();

            _filteredListings.Clear();
            foreach (var item in results)
                _filteredListings.Add(item);

            TxtMatchCount.Text = $" ({_filteredListings.Count})";
            EmptySearchCard.Visibility = _filteredListings.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        // --- NAVIGATION ---
        private void SetActiveNav(Button active)
        {
            var navStyle = (Style)FindResource("SidebarNavButton");
            var activeStyle = (Style)FindResource("SidebarActiveButton");

            NavExplore.Style = navStyle;
            NavMyRequests.Style = navStyle;
            NavStudentProfile.Style = navStyle;

            active.Style = activeStyle;
        }

        private void NavExplore_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavExplore);
            ViewExploreSection.Visibility = Visibility.Visible;
            ViewMyRequestsSection.Visibility = Visibility.Collapsed;
            ViewStudentProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavMyRequests_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavMyRequests);
            ViewExploreSection.Visibility = Visibility.Collapsed;
            ViewMyRequestsSection.Visibility = Visibility.Visible;
            ViewStudentProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavStudentProfile_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavStudentProfile);
            ViewExploreSection.Visibility = Visibility.Collapsed;
            ViewMyRequestsSection.Visibility = Visibility.Collapsed;
            ViewStudentProfileSection.Visibility = Visibility.Visible;
        }

        // --- FILTERS ---
        private void FilterControls_Changed(object sender, RoutedEventArgs e) => ApplyFilters();

        private void TypeFilter_Click(object sender, RoutedEventArgs e)
        {
            var clicked = sender as Button;
            var darkBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#14284B"));
            var grayText = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#475569"));

            BtnTypeAll.Background = Brushes.Transparent; BtnTypeAll.Foreground = grayText;
            BtnTypePG.Background = Brushes.Transparent; BtnTypePG.Foreground = grayText;
            BtnTypeHostel.Background = Brushes.Transparent; BtnTypeHostel.Foreground = grayText;

            clicked.Background = darkBrush;
            clicked.Foreground = Brushes.White;

            if (clicked == BtnTypePG) _selectedCategory = "PG";
            else if (clicked == BtnTypeHostel) _selectedCategory = "HOSTEL";
            else _selectedCategory = "ALL";

            ApplyFilters();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbLocality.SelectedIndex = 0;
            CmbGenderType.SelectedIndex = 0;
            CmbAc.SelectedIndex = 0;
            CmbBudget.SelectedIndex = 0;
            ChkFilterWifi.IsChecked = false;
            ChkFilterMeals.IsChecked = false;
            ChkFilterPower.IsChecked = false;
            ChkFilterVacantOnly.IsChecked = true;
            TypeFilter_Click(BtnTypeAll, null);
        }

        // --- VIEW DETAILS & BOOK ---
        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem selected)
            {
                var details = new PropertyDetailsWindow(selected) { Owner = this };
                if (details.ShowDialog() == true && details.CreatedRequest != null)
                {
                    _myRequests.Insert(0, details.CreatedRequest);
                    TxtSidebarReqCount.Text = $"{_myRequests.Count} Request(s) Sent";
                }
            }
        }

        private void BtnSaveStudentProfile_Click(object sender, RoutedEventArgs e)
        {
            TxtSidebarStudentName.Text = TxtStuName.Text.ToUpper();
            TxtSidebarCollege.Text = TxtStuCourse.Text;
            MessageBox.Show("Student profile saved!", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}