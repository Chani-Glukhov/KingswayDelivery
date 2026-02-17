using System;
using System.Windows;
using System.Windows.Input;

namespace PL
{
    /// <summary>
    /// Login window for the system.
    /// Handles user login for both Couriers and Managers.
    /// </summary>
    public partial class LoginWindow : Window
    {
        // Access to the business logic layer (BL) via Factory
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        // Holds reference to current manager window to prevent multiple logins
        private static Window currentManagerWindow = null;

        #region Dependency Properties

        /// <summary>
        /// Bound property for the user input ID in XAML.
        /// </summary>
        public string InputId
        {
            get => (string)GetValue(InputIdProperty);
            set => SetValue(InputIdProperty, value);
        }

        public static readonly DependencyProperty InputIdProperty =
            DependencyProperty.Register(nameof(InputId), typeof(string), typeof(LoginWindow), new PropertyMetadata(""));

        /// <summary>
        /// Bound property for the user password in XAML.
        /// Typically bound to PasswordBox via helper.
        /// </summary>
        public string InputPassword
        {
            get => (string)GetValue(InputPasswordProperty);
            set => SetValue(InputPasswordProperty, value);
        }

        public static readonly DependencyProperty InputPasswordProperty =
            DependencyProperty.Register(nameof(InputPassword), typeof(string), typeof(LoginWindow), new PropertyMetadata(""));

        #endregion

        public LoginWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the login button click.
        /// Validates input and opens the corresponding window based on role.
        /// </summary>
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(InputId, out int id))
            {
                MessageBox.Show("Please enter a valid numeric ID.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string password = InputPassword ?? string.Empty;

            try
            {
                // Call BL login method
                BO.UserRole role = s_bl.Courier.Login(id, password);

                if (role == BO.UserRole.Courier)
                {
                    var courierWin = new Courier.CourierUserWindow(id);
                    courierWin.Show();
                }
                else if (role == BO.UserRole.Manager)
                {
                    if (currentManagerWindow != null)
                    {
                        currentManagerWindow.Activate();
                    }
                    else
                    {
                        currentManagerWindow = new MainWindow(id);
                        currentManagerWindow.Closed += (s, args) => currentManagerWindow = null;
                        currentManagerWindow.Show();
                    }
                }

                InputId = "";
                InputPassword = "";
            }
            catch (Exception ex) when (ex is BO.BlInvalidDataException || ex is BO.BlInvalidInputException)
            {
                MessageBox.Show("Incorrect ID or password. Please try again.", "Login Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex) when (ex is BO.BlDoesNotExistException || ex is BO.BlUserNotFoundException)
            {
                MessageBox.Show("The user ID does not exist. Please check your ID.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("Cannot connect to server. Please try again later.", "Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("An unexpected error occurred. Please contact support.", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
