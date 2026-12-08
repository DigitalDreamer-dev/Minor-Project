using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PGHostelLocator
{
    public partial class MainWindow : Window
    {
        private bool _isRegisterMode = false;

        public MainWindow()
        {
            InitializeComponent();
            // Enable GPU bitmap caching so large photo + shadow glides at silky 60fps
            SlidingImagePanel.CacheMode = new BitmapCache();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (_isRegisterMode)
            {
                ImageSlideTransform.BeginAnimation(TranslateTransform.XProperty, null);
                ImageSlideTransform.X = RootGrid.ActualWidth / 2;
            }
        }

        private void SwitchToRegister_Click(object sender, RoutedEventArgs e)
        {
            if (_isRegisterMode) return;
            _isRegisterMode = true;
            RunFluidTransition(toRegister: true);
        }

        private void SwitchToLogin_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRegisterMode) return;
            _isRegisterMode = false;
            RunFluidTransition(toRegister: false);
        }

        private async void RunFluidTransition(bool toRegister)
        {
            // Slower, graceful 1.15-second glide with gentle CubicEase
            var duration = TimeSpan.FromMilliseconds(1150);
            var ease = new CubicEase { EasingMode = EasingMode.EaseInOut };

            // 1. Glide Image Panel smoothly across the screen
            double targetX = toRegister ? (RootGrid.ActualWidth / 2) : 0;
            var slideAnim = new DoubleAnimation(targetX, duration) { EasingFunction = ease };
            ImageSlideTransform.BeginAnimation(TranslateTransform.XProperty, slideAnim);

            // 2. Slow Parallax Zoom on Background Photo
            double targetScale = toRegister ? 1.07 : 1.0;
            var scaleAnim = new DoubleAnimation(targetScale, duration) { EasingFunction = ease };
            HeroImageScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            HeroImageScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

            // 3. Gently Reveal Underlying Form Cards (Slide + Fade)
            var regOpacity = new DoubleAnimation(toRegister ? 1.0 : 0.0, TimeSpan.FromMilliseconds(1050)) { EasingFunction = ease };
            var regSlide = new DoubleAnimation(toRegister ? 0 : 40, duration) { EasingFunction = ease };
            RegisterCard.BeginAnimation(OpacityProperty, regOpacity);
            RegisterCardTransform.BeginAnimation(TranslateTransform.XProperty, regSlide);

            var loginOpacity = new DoubleAnimation(toRegister ? 0.0 : 1.0, TimeSpan.FromMilliseconds(1050)) { EasingFunction = ease };
            var loginSlide = new DoubleAnimation(toRegister ? -40 : 0, duration) { EasingFunction = ease };
            LoginCard.BeginAnimation(OpacityProperty, loginOpacity);
            LoginCardTransform.BeginAnimation(TranslateTransform.XProperty, loginSlide);

            // 4. Fade Out Current Overlay Text, Morph Corners Mid-Way, Then Fade In New Text
            if (toRegister)
            {
                OverlaySignUpPrompt.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(350)));
                await Task.Delay(450); // Wait until panel crosses center
                SlidingImagePanel.CornerRadius = new CornerRadius(110, 0, 0, 110);

                OverlaySignUpPrompt.Visibility = Visibility.Collapsed;
                OverlaySignInPrompt.Visibility = Visibility.Visible;
                OverlaySignInPrompt.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(550)) { EasingFunction = ease });
            }
            else
            {
                OverlaySignInPrompt.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(350)));
                await Task.Delay(450); // Wait until panel crosses center
                SlidingImagePanel.CornerRadius = new CornerRadius(0, 110, 110, 0);

                OverlaySignInPrompt.Visibility = Visibility.Collapsed;
                OverlaySignUpPrompt.Visibility = Visibility.Visible;
                OverlaySignUpPrompt.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(550)) { EasingFunction = ease });
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Please enter both email and password.", "Login Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isValid = DatabaseHelper.LoginUser(EmailTextBox.Text, PasswordBox.Password, out string error);
            if (!isValid)
            {
                MessageBox.Show(error, "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string selectedUiRole = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            string expectedDbType = selectedUiRole.Contains("Owner") ? "Owner" : "Student";

            if (!string.Equals(SessionManager.UserType, expectedDbType, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"This account is registered as '{SessionManager.UserType}'. Please select the matching role.",
                                "Role Mismatch", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SessionManager.UserType == "Owner")
            {
                new OwnerWindow().Show();
            }
            else
            {
                new StudentWindow().Show();
            }
            this.Close();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RegNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(RegEmailTextBox.Text) ||
                string.IsNullOrWhiteSpace(RegPhoneTextBox.Text) ||
                string.IsNullOrWhiteSpace(RegPasswordBox.Password))
            {
                MessageBox.Show("Please fill in all required registration fields.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string uiRole = (RegRoleComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Student / Tenant";
            string dbUserType = uiRole.Contains("Owner") ? "Owner" : "Student";

            bool saved = DatabaseHelper.RegisterUser(
                RegNameTextBox.Text,
                RegEmailTextBox.Text,
                RegPhoneTextBox.Text,
                RegPasswordBox.Password,
                dbUserType,
                out string error);

            if (!saved)
            {
                MessageBox.Show($"Registration failed: {error}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show($"Account created successfully for {RegNameTextBox.Text.Trim()} ({uiRole})! Please sign in.",
                            "Welcome!", MessageBoxButton.OK, MessageBoxImage.Information);

            EmailTextBox.Text = RegEmailTextBox.Text.Trim();
            RoleComboBox.SelectedIndex = RegRoleComboBox.SelectedIndex;
            RegPasswordBox.Clear();
            SwitchToLogin_Click(sender, e);
        }
    }
}