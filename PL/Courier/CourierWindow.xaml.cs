using PL.Helpers;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using PL.Helpers;

namespace PL.Courier
{
    /// <summary>
    /// Interaction logic for CourierWindow.xaml.
    /// This window is used for creating, updating, and deleting Courier entities.
    /// It works in two modes:
    /// Add mode (id == 0) and Update mode (id != 0).
    /// </summary>
    public partial class CourierWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnNotifyPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Static reference to the Business Logic layer.
        /// </summary>
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Manager ID used for authorization in BL operations.
        /// Retrieved once during window initialization.
        /// </summary>
        private readonly int managerId;

        /// <summary>
        /// Stores the original password to prevent overwriting it
        /// when the password field is left empty during update.
        /// </summary>
        private string _originalPassword = string.Empty;

        #region Dependency Properties

        /// <summary>
        /// The current Courier object bound to the UI.
        /// Used for both Add and Update modes.
        /// </summary>
        public BO.Courier CurrentCourier
        {
            get => (BO.Courier)GetValue(CurrentCourierProperty);
            set => SetValue(CurrentCourierProperty, value);
        }

        /// <summary>
        /// DependencyProperty for CurrentCourier.
        /// Enables WPF data binding and automatic UI updates.
        /// </summary>
        public static readonly DependencyProperty CurrentCourierProperty =
    DependencyProperty.Register(
        nameof(CurrentCourier),
        typeof(BO.Courier),
        typeof(CourierWindow),
        new FrameworkPropertyMetadata(null, (d, e) =>
        {
            var wnd = (CourierWindow)d;

            wnd.OnNotifyPropertyChanged(nameof(CurrentCourier));

            wnd.OnNotifyPropertyChanged("OrderHandledByCourier");
            wnd.OnNotifyPropertyChanged("TotalOrdersDeliveredOnTime");
            wnd.OnNotifyPropertyChanged("TotalOrdersDeliveredNotInTime");
        }));

        /// <summary>
        /// Text displayed on the main action button (Add / Update).
        /// </summary>
        public string ButtonText
        {
            get => (string)GetValue(ButtonTextProperty);
            set => SetValue(ButtonTextProperty, value);
        }

        /// <summary>
        /// DependencyProperty for ButtonText.
        /// </summary>
        public static readonly DependencyProperty ButtonTextProperty =
      DependencyProperty.Register(
        nameof(ButtonText),
        typeof(string),
        typeof(CourierWindow),
        new PropertyMetadata("Add Courier")
      );

        /// <summary>
        /// Observer mutex to prevent concurrent observer callbacks.
        /// </summary>
        private readonly ObserverMutex _courierMutex = new();

        /// <summary>
        /// Observer action delegate.
        /// </summary>
        private Action? _observerAction;

    #endregion

    /// <summary>
            /// Initializes a new instance of the CourierWindow.
            /// If id == 0, the window opens in Add mode.
            /// Otherwise, it loads an existing Courier for Update mode.
            /// </summary>
            /// <param name="id">Courier ID (0 for Add mode)</param>
    public CourierWindow(int id = 0)
        {
            InitializeComponent();
            managerId = s_bl.Admin.GetConfig().ManagerId;

            if (id == 0)
            {
                // Add mode: initialize a new courier with default values
                CurrentCourier = new BO.Courier
                {
                    IsActive = true,
                    TimeStartWork = DateTime.Now
                };

                ButtonText = "Add Courier";
            }
            else
            {
                // Update mode: load existing courier from BL 
                ButtonText = "Update Details";
                _ = LoadCourierDataAsync(id);                        
            }
        }

        /// <summary>
        /// Async help method for the constructor
        /// </summary>
        private async Task LoadCourierDataAsync(int id)
        {
            try
            {
                this.Cursor = Cursors.Wait;

                CurrentCourier = await s_bl.Courier.ReadCourier(managerId, id);

                _originalPassword = CurrentCourier.Password ?? string.Empty;

                _observerAction = CourierObserver;
                s_bl.Order.AddObserver(CurrentCourier.Id, _observerAction);
                s_bl.Order.AddObserver(_observerAction);
            }
            catch (Exception ex)
            {
                HandleError(ex, "loading courier data");
                Close();
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// Handles the Add / Update button click.
        /// Executes Create or Update operation according to the current mode.
        /// </summary>
        private async void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ButtonText == "Add Courier")
                {
                    s_bl.Courier.CreateCourier(managerId, CurrentCourier);
                    MessageBox.Show(
                      "The courier was added successfully.",
                      "Success",
                      MessageBoxButton.OK,
                      MessageBoxImage.Information
                    );
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(CurrentCourier.Password)
                      || CurrentCourier.Password == "••••••••••••"
                      || CurrentCourier.Password == _originalPassword)
                    {
                        // Send empty so BL will keep existing encrypted password.
                        CurrentCourier.Password = string.Empty;
                    }

                    s_bl.Courier.UpdateCourier(managerId, CurrentCourier);
                    MessageBox.Show(
                      "The courier details were updated successfully.",
                      "Success",
                      MessageBoxButton.OK,
                      MessageBoxImage.Information
                    );
                }

                Close();
            }
            catch (Exception ex)
            {
                HandleError(ex, "performing the operation");

                if (ButtonText != "Add Courier" && CurrentCourier != null)
                {
                    await LoadCourierDataAsync(CurrentCourier.Id);
                }
            }
        }

        /// <summary>
        /// Handles the Delete button click.
        /// Deletes the current courier after user confirmation.
        /// </summary>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
              $"Are you sure you want to delete {CurrentCourier.FullName}?",
              "Delete Confirmation",
              MessageBoxButton.YesNo,
              MessageBoxImage.Warning
            );

            if (result != MessageBoxResult.Yes) return;

            try
            {
                s_bl.Courier.DeleteCourier(managerId, CurrentCourier.Id);
                MessageBox.Show(
                  "The courier was deleted successfully.",
                  "Deleted",
                  MessageBoxButton.OK,
                  MessageBoxImage.Information
                );
                Close();
            }
            catch (Exception ex)
            {
                HandleError(ex, "deleting the courier");
            }
        }

        /// <summary>
        /// Observer callback method.
        /// Refreshes the courier data when changes occur in BL.
        /// Must run on the UI thread.
        /// </summary>
        private void CourierObserver()
        {
            // If a load is already in progress or a restart is required, exit early.
            if (_courierMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            // Execute the observer logic on the UI thread.
            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    // Only refresh if we have a valid courier ID.
                    if (CurrentCourier?.Id != 0)
                    {
                        // Refresh the courier data from BL.
                        CurrentCourier = await s_bl.Courier.ReadCourier(managerId, CurrentCourier.Id);
                    }
                }
                catch (Exception ex)
                {
                    HandleError(ex, "refreshing courier data in edit window");
                }
                finally
                {
                    // Unset the load in progress flag and check if a restart is needed.
                    if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        CourierObserver();
                    }
                }
            });
        }

        #region Helpers & Window Events

        /// <summary>
        /// Centralized error handling method.
        /// Converts BL exceptions into user-friendly messages.
        /// </summary>
        /// <summary>
        /// Centralized error handling method.
        /// Converts BL exceptions into user-friendly messages and also shows the exact thrown details.
        /// </summary>
        private void HandleError(Exception ex, string actionName)
        {
            // friendly message for the UI
            string userMessage = ex switch
            {
                BO.BlUnauthorizedAccessException _ =>
                  "You do not have permission to perform this action.",

                BO.BlUserNotFoundException _ =>
                $"The current user could not be identified: {ex.Message}",

                BO.BlDoesNotExistException _ =>
                  $"The requested data no longer exists: {ex.Message}",

                BO.BlAlreadyExistsException _ =>
                  $"A courier with the same identifier already exists: {ex.Message}",

                BO.BlInvalidInputException or BO.BlInvalidDataException _ =>
                  $"Invalid data provided: {ex.Message}",

                _ =>
                  $"An unexpected error occurred while {actionName}. Please try again later."
            };

            // exact technical details (message + inner exception if any)
            string technicalDetails = ex.Message;
            if (ex.InnerException != null)
                technicalDetails += $" — {ex.InnerException.Message}";

            // Append the exact message to the dialog so the user can see it.
            // Keep user-friendly text first; technical details follow.
            string fullMessage = $"{userMessage}\n\nDetails: {technicalDetails}";

            // Show the composed message to the user
            MessageBox.Show(
        fullMessage,
        "System Error",
        MessageBoxButton.OK,
        MessageBoxImage.Error
      );

            // Also write full exception to debug output (stack trace included) for developers
            System.Diagnostics.Debug.WriteLine($"Error while {actionName}: {ex}");
        }


        /// <summary>
        /// Registers the observer when the window is loaded,
        /// only for existing couriers.
        /// </summary>
        private void CourierWindow_Loaded(object sender, RoutedEventArgs e)
        {
            
        }

        /// <summary>
        /// Removes the observer when the window is closing
        /// to prevent memory leaks.
        /// </summary>
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (CurrentCourier?.Id != 0 && _observerAction != null)
            {
                s_bl.Courier.RemoveObserver(CurrentCourier.Id, _observerAction);
                s_bl.Order.RemoveObserver(_observerAction);
            }
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow != null)
            {
                if (mainWindow.WindowState == WindowState.Minimized)
                    mainWindow.WindowState = WindowState.Normal;

                mainWindow.Activate();
                mainWindow.Focus();
            }
            base.OnClosing(e);
        }

        #endregion
    }
}

