using BlApi;
using BO;
using PL.Order;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using PL.Helpers;

namespace PL.Courier
{
    /// <summary>
    /// Courier personal window.
    /// Shows courier details, current delivery, allows editing and managing deliveries.
    /// </summary>
    public partial class CourierUserWindow : Window
    {
        /// <summary>
        /// Access BL layer via factory.
        /// </summary>
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Logged-in courier ID.
        /// </summary>
        private readonly int _requesterId;

        /// <summary>
        /// Observers registered flag.
        /// </summary>
        private bool _observersRegistered = false;

        /// <summary>
        /// Original values for edit/cancel.
        /// </summary>
        private string? _originalFullName;
        private string? _originalPhoneNumber;
        private string? _originalEmail;
        private double? _originalMaxDistance;
        private Shipping _originalShippingType;

        /// <summary>
        /// Selected delivery completion from UI.
        /// </summary>
        public BO.DeliveryCompletion? SelectedCompletionType
        {
            get => (BO.DeliveryCompletion?)GetValue(SelectedCompletionTypeProperty);
            set => SetValue(SelectedCompletionTypeProperty, value);
        }

        public static readonly DependencyProperty SelectedCompletionTypeProperty =
            DependencyProperty.Register(
                nameof(SelectedCompletionType),
                typeof(BO.DeliveryCompletion?),
                typeof(CourierUserWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Courier property for binding.
        /// </summary>
        public static readonly DependencyProperty CourierProperty =
            DependencyProperty.Register(
                nameof(Courier),
                typeof(BO.Courier),
                typeof(CourierUserWindow),
                new FrameworkPropertyMetadata(
                    default(BO.Courier),
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnCourierChanged));

        public BO.Courier? Courier
        {
            get => (BO.Courier?)GetValue(CourierProperty);
            set => SetValue(CourierProperty, value);
        }

        private static void OnCourierChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var wnd = (CourierUserWindow)d;

            if (e.OldValue is INotifyPropertyChanged oldNotify)
                oldNotify.PropertyChanged -= wnd.Courier_PropertyChanged;

            if (e.NewValue is INotifyPropertyChanged newNotify)
                newNotify.PropertyChanged += wnd.Courier_PropertyChanged;

            wnd.UpdateComputedProperties();
            wnd.OnPropertyChanged(nameof(Courier));
        }

        private void Courier_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BO.Courier.IsActive) ||
                e.PropertyName == nameof(BO.Courier.OrderHandledByCourier))
                UpdateComputedProperties();
        }

        /// <summary>
        /// Read-only DP: can choose new order.
        /// </summary>
        private static readonly DependencyPropertyKey CanChooseOrderPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(CanChooseOrder),
                typeof(bool),
                typeof(CourierUserWindow),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CanChooseOrderProperty =
            CanChooseOrderPropertyKey.DependencyProperty;

        public bool CanChooseOrder
        {
            get => (bool)GetValue(CanChooseOrderProperty);
            private set => SetValue(CanChooseOrderPropertyKey, value);
        }

        /// <summary>
        /// Read-only DP: has order in progress.
        /// </summary>
        private static readonly DependencyPropertyKey HasOrderInProgressPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasOrderInProgress),
                typeof(bool),
                typeof(CourierUserWindow),
                new PropertyMetadata(false));

        public static readonly DependencyProperty HasOrderInProgressProperty =
            HasOrderInProgressPropertyKey.DependencyProperty;

        public bool HasOrderInProgress
        {
            get => (bool)GetValue(HasOrderInProgressProperty);
            private set => SetValue(HasOrderInProgressPropertyKey, value);
        }

        /// <summary>
        /// Update computed UI values.
        /// </summary>
        private void UpdateComputedProperties()
        {
            var courier = Courier;
            CanChooseOrder = courier != null && courier.IsActive && courier.OrderHandledByCourier == null;
            HasOrderInProgress = courier?.OrderHandledByCourier != null;

            OnPropertyChanged(nameof(CanChooseOrder));
            OnPropertyChanged(nameof(HasOrderInProgress));
        }

        #region Edit/View mode properties

        public bool IsEditMode
        {
            get => (bool)GetValue(IsEditModeProperty);
            set => SetValue(IsEditModeProperty, value);
        }

        public static readonly DependencyProperty IsEditModeProperty =
            DependencyProperty.Register(nameof(IsEditMode), typeof(bool), typeof(CourierUserWindow),
                new PropertyMetadata(false, OnIsEditModeChanged));

        private static readonly DependencyPropertyKey IsViewModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(IsViewMode), typeof(bool), typeof(CourierUserWindow),
                new PropertyMetadata(true));

        public static readonly DependencyProperty IsViewModeProperty = IsViewModePropertyKey.DependencyProperty;

        public bool IsViewMode
        {
            get => (bool)GetValue(IsViewModeProperty);
            private set => SetValue(IsViewModePropertyKey, value);
        }

        private static void OnIsEditModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var wnd = (CourierUserWindow)d;
            bool isEdit = (bool)e.NewValue;
            wnd.IsViewMode = !isEdit;
            wnd.UpdateCanShowChangeButton();
        }

        #endregion

        /// <summary>
        /// Masked password display.
        /// </summary>
        public string PasswordDots
        {
            get => (string)GetValue(PasswordDotsProperty);
            set => SetValue(PasswordDotsProperty, value);
        }

        public static readonly DependencyProperty PasswordDotsProperty =
            DependencyProperty.Register(nameof(PasswordDots), typeof(string), typeof(CourierUserWindow),
                new PropertyMetadata("••••••••••••"));

        /// <summary>
        /// New password entered by user.
        /// </summary>
        public string NewPassword
        {
            get => (string)GetValue(NewPasswordProperty);
            set => SetValue(NewPasswordProperty, value);
        }

        public static readonly DependencyProperty NewPasswordProperty =
            DependencyProperty.Register(nameof(NewPassword), typeof(string), typeof(CourierUserWindow),
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// Password edit mode flag.
        /// </summary>
        public bool IsPasswordEditMode
        {
            get => (bool)GetValue(IsPasswordEditModeProperty);
            set => SetValue(IsPasswordEditModeProperty, value);
        }

        public static readonly DependencyProperty IsPasswordEditModeProperty =
            DependencyProperty.Register(nameof(IsPasswordEditMode), typeof(bool), typeof(CourierUserWindow),
                new PropertyMetadata(false));

        /// <summary>
        /// Change button visibility.
        /// </summary>
        public bool CanShowChangeButton
        {
            get => (bool)GetValue(CanShowChangeButtonProperty);
            private set => SetValue(CanShowChangeButtonPropertyKey, value);
        }

        private static readonly DependencyPropertyKey CanShowChangeButtonPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(CanShowChangeButton),
                typeof(bool),
                typeof(CourierUserWindow),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CanShowChangeButtonProperty =
            CanShowChangeButtonPropertyKey.DependencyProperty;

     


        /// <summary>
        /// Observer mutex to prevent concurrent refreshes.
        /// </summary>
        private readonly ObserverMutex _refreshMutex = new();

        /// <summary>
        /// Courier observer action.
        /// </summary>
        private Action? _courierObserver;
        /// <summary>
        /// Order observer action.
        /// </summary>
        private Action? _orderObserver;


        private void UpdateCanShowChangeButton()
        {
            CanShowChangeButton = IsEditMode && !IsPasswordEditMode;
        }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public CourierUserWindow()
        {
            InitializeComponent();
            IsEditMode = false;
            IsViewMode = true;
        }


        /// <summary>
        /// Helper method to read courier asynchronously.
        /// </summary>
        private async Task<BO.Courier> ReadCourierAsync()
        {
            return await s_bl.Courier.ReadCourier(_requesterId, _requesterId);
        }


        /// <summary>
        /// Constructor with courier ID.
        /// </summary>
        public CourierUserWindow(int requesterId = 0)
        {
            InitializeComponent();
            _requesterId = requesterId;
            _ = InitializeAsync();

        }

        /// <summary>
        /// Initialize window data asynchronously.
        /// </summary>
        private async Task InitializeAsync()
        {
            try
            {
                this.Cursor = Cursors.Wait;

                _courierObserver = RefreshWindowData;
                _orderObserver = RefreshWindowData;

                Courier = await ReadCourierAsync();
                UpdatePasswordDotsDisplay();

                s_bl.Courier.AddObserver(_requesterId, _courierObserver);
                s_bl.Order.AddObserver(_orderObserver);
                _observersRegistered = true;
            }
            catch (Exception ex)
            {
                HandleError(ex, "loading courier details");
                Close();
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void UpdatePasswordDotsDisplay()
        {
            PasswordDots = "••••••••••••";
        }

        private void SaveOriginalValues()
        {
            if (Courier == null) return;

            _originalFullName = Courier.FullName;
            _originalPhoneNumber = Courier.PhoneNumber;
            _originalEmail = Courier.Email;
            _originalMaxDistance = Courier.MaxDisToDelivery;
            _originalShippingType = Courier.TypeOfshipping;
        }

        private async Task RestoreOriginalValues()
        {
            if (Courier == null) return;

            RefreshWindowData();

            IsPasswordEditMode = false;
            NewPassword = string.Empty;
            UpdateCanShowChangeButton();
        }

        /// <summary>
        /// Refresh courier data safely with mutex.
        /// </summary>
        private void RefreshWindowData()
        {
            // Prevent overlapping refreshes
            if (_refreshMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            // Perform refresh on UI thread
            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    // Refresh courier data
                    Courier = await s_bl.Courier.ReadCourier(_requesterId, _requesterId);
                    UpdatePasswordDotsDisplay();
                }
                catch (Exception ex)
                {
                    HandleError(ex, "refreshing courier data");
                }
                finally
                {
                    // Release mutex and check for restart
                    if (await _refreshMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        RefreshWindowData();
                    }
                }
            });
        }
        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            IsPasswordEditMode = true;
            NewPassword = string.Empty;
            UpdateCanShowChangeButton();
        }

        private void ChooseOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                var chooseWnd = new ChooseOrderWindow(_requesterId) { Owner = this };
                chooseWnd.Owner = this;
                chooseWnd.Show();
            }
            catch (Exception ex)
            {
                HandleError(ex, "opening order selection window");
            }
        }

        private void OpenHistory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var histWnd = new PL.Courier.CourierHistoryWindow(_requesterId) { Owner = this };
                histWnd.Owner = this;
                histWnd.Show();
            }
            catch (Exception ex)
            {
                HandleError(ex, "opening delivery history window");
            }
        }

        private async void FinishDelivery_Click(object sender, RoutedEventArgs e)
        {
            if (Courier?.OrderHandledByCourier == null)
            {
                MessageBox.Show("No active delivery.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedCompletionType == null)
            {
                MessageBox.Show("Select a completion type.", "Incomplete Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                s_bl.Order.OrderProcessingCompletion(
                    requesterId: _requesterId,
                    courierId: Courier.Id,
                    deliveryId: Courier.OrderHandledByCourier.DeliveryId,
                    completionType: SelectedCompletionType.Value);

                RefreshWindowData();
                SelectedCompletionType = null;

                MessageBox.Show("Delivery completed successfully.", "Delivery Finished", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                HandleError(ex, "completing delivery");
            }
        }

        private void ToggleEdit_Click(object sender, RoutedEventArgs e)
        {



            if (IsEditMode)
            {
                if (TrySaveCourier())
                    IsEditMode = false;
            }
            else
            {
                SaveOriginalValues();
                IsEditMode = true;
            }
        }
          
     
        

        private async void CancelEdit_Click(object sender, RoutedEventArgs e)
        {
            await RestoreOriginalValues();
            IsEditMode = false;
        }

        private bool TrySaveCourier()
        {
            try
            {
                if (Courier == null) return false;

                if (IsPasswordEditMode && !string.IsNullOrWhiteSpace(NewPassword))
                {
                    Courier.Password = NewPassword;
                    PasswordDots = new string('•', NewPassword.Length);
                }
                else
                {
                    Courier.Password = string.Empty;
                }

                s_bl.Courier.UpdateCourier(_requesterId, Courier);

                IsPasswordEditMode = false;
                NewPassword = string.Empty;
                UpdateCanShowChangeButton();

                MessageBox.Show("Courier details saved successfully.", "Update Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                return true;
            }
            catch (Exception ex)
            {
                HandleError(ex, "saving courier details");
                return false;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (_observersRegistered)
            {
                s_bl.Courier.RemoveObserver(_requesterId, _courierObserver);
                s_bl.Order.RemoveObserver(_orderObserver);
            }
            base.OnClosed(e);
        }

        /// <summary>
        /// Handle BL exceptions with user-friendly messages.
        /// </summary>
        private void HandleError(Exception ex, string actionName)
        {
            string message = ex switch
            {
                BO.BlUnauthorizedAccessException => "You do not have permission.",
                BO.BlUserNotFoundException => "User not found.",
                BO.BlDoesNotExistException => $"Data does not exist: {ex.Message}",
                BO.BlAlreadyExistsException => "Entity already exists.",
                BO.BlInvalidInputException or BO.BlInvalidDataException => $"Invalid data: {ex.Message}",
                BO.BlProcessingException => $"Error processing request: {ex.Message}",
                _ => $"Unexpected error while {actionName}."
            };

            MessageBox.Show(message, "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion

    }
}
