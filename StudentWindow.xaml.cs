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
    public partial class StudentWindow : Window
    {
        private ObservableCollection<PropertyItem> _allListings;
        private ObservableCollection<PropertyItem> _filteredListings;
        private ObservableCollection<PropertyItem> _savedListings;
        private ObservableCollection<BookingRequestItem> _myRequests;

        private string _selectedCategory = "ALL";
        private bool _onlyVacant = false;
        private string _selectedProfileImagePath = "";

        public StudentWindow()
        {
            InitializeComponent();
            LoadStudentProfileHeader();
            LoadListingsFromDb();
            ApplyFilters();
        }

        private void LoadStudentProfileHeader()
        {
            if (!string.IsNullOrWhiteSpace(SessionManager.FullName))
            {
                TxtSidebarStudentName.Text = SessionManager.FullName.ToUpper();
                TxtAvatarInitial.Text = SessionManager.FullName.Trim()[0].ToString().ToUpper();
                TxtStuName.Text = SessionManager.FullName;
                TxtStuPhone.Text = SessionManager.Phone;
                TxtStuCollege.Text = SessionManager.CollegeName;
                TxtStuCourse.Text = SessionManager.CourseYear;

                TxtCardFullName.Text = SessionManager.FullName;
                TxtCardCourse.Text = string.IsNullOrWhiteSpace(SessionManager.CourseYear) ? "Add your course & year" : SessionManager.CourseYear;
                TxtCardCollege.Text = string.IsNullOrWhiteSpace(SessionManager.CollegeName) ? "Add your college / university" : SessionManager.CollegeName;

                if (!string.IsNullOrWhiteSpace(SessionManager.ProfileImagePath) && File.Exists(SessionManager.ProfileImagePath))
                {
                    _selectedProfileImagePath = SessionManager.ProfileImagePath;
                    ApplyAvatarImage(_selectedProfileImagePath);
                }
            }
        }

        private void ApplyAvatarImage(string path)
        {
            try
            {
                StudentAvatarBrush.ImageSource = new BitmapImage(new Uri(path));
                ImgStudentAvatar.Visibility = Visibility.Visible;
                TxtProfileDefaultIcon.Visibility = Visibility.Collapsed;
            }
            catch
            {
                ImgStudentAvatar.Visibility = Visibility.Collapsed;
                TxtProfileDefaultIcon.Visibility = Visibility.Visible;
            }
        }

        private void LoadListingsFromDb()
        {
            var dbListings = DatabaseHelper.GetAllProperties();
            _allListings = new ObservableCollection<PropertyItem>(dbListings);
            _filteredListings = new ObservableCollection<PropertyItem>(_allListings);
            _savedListings = new ObservableCollection<PropertyItem>();

            StudentPropertiesList.ItemsSource = _filteredListings;
            SavedPropertiesList.ItemsSource = _savedListings;
            ComparisonDataGrid.ItemsSource = _savedListings;
            TxtHeroLiveCount.Text = $"● {_allListings.Count} Verified PGs & Hostels";

            int studentId = SessionManager.CurrentUserId > 0 ? SessionManager.CurrentUserId : 4;
            _myRequests = new ObservableCollection<BookingRequestItem>(DatabaseHelper.GetStudentRequests(studentId));
            MyRequestsList.ItemsSource = _myRequests;
            NavMyRequests.Content = $"My Bookings ({_myRequests.Count})";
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

                bool matchAc = ac == "AC & NON-AC" ||
                               (ac == "AC" && p.AcType != null && p.AcType.Contains("AC") && !p.AcType.Equals("Non-AC", StringComparison.OrdinalIgnoreCase)) ||
                               (ac == "Non-AC" && p.AcType != null && p.AcType.Contains("Non-AC"));

                bool matchBudget = p.MonthlyRent <= maxRent;
                bool matchVacant = !_onlyVacant || p.AvailableRooms > 0;

                return matchSearch && matchLocality && matchGender && matchCategory && matchAc && matchBudget && matchVacant;
            }).ToList();

            _filteredListings.Clear();
            foreach (var item in results)
                _filteredListings.Add(item);

            TxtMatchCount.Text = $" ({_filteredListings.Count})";
            EmptySearchCard.Visibility = _filteredListings.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void QuickChip_Click(object sender, RoutedEventArgs e)
        {
            var clicked = sender as Button;
            var activeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));
            var glassBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#33FFFFFF"));

            ChipAll.Background = glassBg;
            ChipPG.Background = glassBg;
            ChipHostel.Background = glassBg;
            ChipAC.Background = glassBg;
            ChipNonAC.Background = glassBg;
            ChipBudget.Background = glassBg;
            ChipVacant.Background = glassBg;
            clicked.Background = activeBg;

            _selectedCategory = "ALL";
            _onlyVacant = false;
            CmbAc.SelectedIndex = 0;
            CmbBudget.SelectedIndex = 0;

            if (clicked == ChipPG) _selectedCategory = "PG";
            else if (clicked == ChipHostel) _selectedCategory = "HOSTEL";
            else if (clicked == ChipAC) CmbAc.SelectedIndex = 1;
            else if (clicked == ChipNonAC) CmbAc.SelectedIndex = 2;
            else if (clicked == ChipBudget) CmbBudget.SelectedIndex = 2;
            else if (clicked == ChipVacant) _onlyVacant = true;

            ApplyFilters();
        }

        private void BtnToggleSave_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem prop)
            {
                prop.IsSaved = !prop.IsSaved;
                if (prop.IsSaved && !_savedListings.Contains(prop))
                    _savedListings.Add(prop);
                else if (!prop.IsSaved)
                    _savedListings.Remove(prop);

                NavSavedCompare.Content = $"Saved & Compare ({_savedListings.Count})";
                UpdateComparisonRecommendation();
            }
        }

        private void BtnClearSaved_Click(object sender, RoutedEventArgs e)
        {
            foreach (var p in _savedListings.ToList())
                p.IsSaved = false;
            _savedListings.Clear();
            NavSavedCompare.Content = "Saved & Compare (0)";
            UpdateComparisonRecommendation();
        }

        private void UpdateComparisonRecommendation()
        {
            if (_savedListings.Count < 2)
            {
                TxtBestPickRecommendation.Text = "Save at least 2 properties to see best-value recommendation";
                return;
            }

            var best = _savedListings
                .OrderByDescending(p => (p.FacilitiesSummary ?? "").Split('•').Length + (p.AcType.Contains("AC") && !p.AcType.Equals("Non-AC") ? 2 : 0))
                .ThenBy(p => p.MonthlyRent)
                .First();

            TxtBestPickRecommendation.Text = $"★ Best Value Pick: {best.Name} ({best.FormattedRent} • {best.AcType})";
        }

        private void SetActiveNav(Button active)
        {
            var normal = (Style)FindResource("TopNavLink");
            var selected = (Style)FindResource("TopNavActive");

            NavExplore.Style = normal;
            NavSavedCompare.Style = normal;
            NavMyRequests.Style = normal;
            NavStudentProfile.Style = normal;
            active.Style = selected;
        }

        private void NavExplore_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavExplore);
            MainWorkspaceScroll.Visibility = Visibility.Visible;
            ViewExploreSection.Visibility = Visibility.Visible;
            ViewSavedCompareSection.Visibility = Visibility.Collapsed;
            ViewMyRequestsSection.Visibility = Visibility.Collapsed;
            ViewStudentProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavSavedCompare_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavSavedCompare);
            MainWorkspaceScroll.Visibility = Visibility.Visible;
            ViewExploreSection.Visibility = Visibility.Collapsed;
            ViewSavedCompareSection.Visibility = Visibility.Visible;
            ViewMyRequestsSection.Visibility = Visibility.Collapsed;
            ViewStudentProfileSection.Visibility = Visibility.Collapsed;
            UpdateComparisonRecommendation();
        }

        private void NavMyRequests_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavMyRequests);
            MainWorkspaceScroll.Visibility = Visibility.Visible;
            ViewExploreSection.Visibility = Visibility.Collapsed;
            ViewSavedCompareSection.Visibility = Visibility.Collapsed;
            ViewMyRequestsSection.Visibility = Visibility.Visible;
            ViewStudentProfileSection.Visibility = Visibility.Collapsed;
        }

        private void NavStudentProfile_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNav(NavStudentProfile);
            MainWorkspaceScroll.Visibility = Visibility.Collapsed;
            ViewExploreSection.Visibility = Visibility.Collapsed;
            ViewSavedCompareSection.Visibility = Visibility.Collapsed;
            ViewMyRequestsSection.Visibility = Visibility.Collapsed;
            ViewStudentProfileSection.Visibility = Visibility.Visible;
        }

        private void FilterControls_Changed(object sender, RoutedEventArgs e) => ApplyFilters();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbLocality.SelectedIndex = 0;
            CmbGenderType.SelectedIndex = 0;
            CmbAc.SelectedIndex = 0;
            CmbBudget.SelectedIndex = 0;
            QuickChip_Click(ChipAll, null);
        }

        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is PropertyItem selected)
            {
                var details = new PropertyDetailsWindow(selected) { Owner = this };
                if (details.ShowDialog() == true && details.CreatedRequest != null)
                {
                    _myRequests.Insert(0, details.CreatedRequest);
                    NavMyRequests.Content = $"My Bookings ({_myRequests.Count})";
                }
            }
        }

        private void BtnUploadProfilePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Select Profile Photo",
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProfilePhotos");
                Directory.CreateDirectory(folder);
                string destPath = Path.Combine(folder, $"user_{SessionManager.CurrentUserId}_{Path.GetFileName(dlg.FileName)}");
                File.Copy(dlg.FileName, destPath, overwrite: true);

                _selectedProfileImagePath = destPath;
                ApplyAvatarImage(_selectedProfileImagePath);
            }
        }

        private void BtnSaveStudentProfile_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtStuName.Text.Trim();
            string college = TxtStuCollege.Text.Trim();
            string course = TxtStuCourse.Text.Trim();
            string phone = TxtStuPhone.Text.Trim();

            if (SessionManager.CurrentUserId > 0)
            {
                DatabaseHelper.UpdateStudentProfile(SessionManager.CurrentUserId, name, phone, college, course, _selectedProfileImagePath);
            }

            SessionManager.FullName = name;
            SessionManager.CollegeName = college;
            SessionManager.CourseYear = course;
            SessionManager.Phone = phone;
            SessionManager.ProfileImagePath = _selectedProfileImagePath;

            TxtSidebarStudentName.Text = name.ToUpper();
            if (!string.IsNullOrEmpty(name))
                TxtAvatarInitial.Text = name[0].ToString().ToUpper();

            TxtCardFullName.Text = name;
            TxtCardCourse.Text = string.IsNullOrWhiteSpace(course) ? "Add your course & year" : course;
            TxtCardCollege.Text = string.IsNullOrWhiteSpace(college) ? "Add your college / university" : college;

            MessageBox.Show("Student profile & photo saved!", "Profile Updated", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionManager.Clear();
            new MainWindow().Show();
            this.Close();
        }
    }
}