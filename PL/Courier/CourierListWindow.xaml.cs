using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using PL.Helpers;

namespace PL.Courier
{
    /// <summary>
    /// Window to display and manage the list of couriers.
    /// Supports add, delete, filter, sort and observer refresh.
    /// </summary>
    public partial class CourierListWindow : Window
    {
        /// <summary>
        /// Reference to the Business Logic layer
        /// </summary>
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Manager ID used for all BL operations
        /// </summary>
        private readonly int managerId;

        /// <summary>
        /// Constructor – initializes the window and loads the courier list
        /// </summary>
        public CourierListWindow()
        {
            try
            {
                InitializeComponent();
                managerId = s_bl.Admin.GetConfig().ManagerId;
                DeleteCommand = new RelayCommand(ExecuteDelete);
                RefreshCourierList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "loading the courier list");
                Close();
            }
        }

        #region Dependency Properties

        /// <summary>
        /// List of couriers displayed in the UI
        /// </summary>
        public IEnumerable<BO.CourierInList> Couriers
        {
            get => (IEnumerable<BO.CourierInList>)GetValue(CouriersProperty);
            set => SetValue(CouriersProperty, value);
        }

        public static readonly DependencyProperty CouriersProperty =
            DependencyProperty.Register(
                nameof(Couriers),
                typeof(IEnumerable<BO.CourierInList>),
                typeof(CourierListWindow));

        /// <summary>
        /// Currently selected courier
        /// </summary>
        public BO.CourierInList SelectedCourier
        {
            get => (BO.CourierInList)GetValue(SelectedCourierProperty);
            set => SetValue(SelectedCourierProperty, value);
        }

        public static readonly DependencyProperty SelectedCourierProperty =
            DependencyProperty.Register(
                nameof(SelectedCourier),
                typeof(BO.CourierInList),
                typeof(CourierListWindow));

        /// <summary>
        /// Selected filter type
        /// </summary>
        public BO.CourierInListFilterBy? FilterBy
        {
            get => (BO.CourierInListFilterBy?)GetValue(FilterByProperty);
            set => SetValue(FilterByProperty, value);
        }

        public static readonly DependencyProperty FilterByProperty =
            DependencyProperty.Register(
                nameof(FilterBy),
                typeof(BO.CourierInListFilterBy?),
                typeof(CourierListWindow),
                new PropertyMetadata(null, (d, e) =>
                {
                    var win = (CourierListWindow)d;
                    var newFilter = (BO.CourierInListFilterBy?)e.NewValue;

                    win.FilterValue = null;

                    win.FilterValues = newFilter switch
                    {
                        BO.CourierInListFilterBy.IsActive =>
                            new object[] { true, false },

                        BO.CourierInListFilterBy.TypeOfShipping =>
                            Enum.GetValues(typeof(BO.Shipping)).Cast<object>(),

                        _ => null
                    };

                    win.IsFilterValueEnabled = win.FilterValues != null;
                    win.RefreshCourierList();
                }));

        public IEnumerable<object>? FilterValues
        {
            get => (IEnumerable<object>)GetValue(FilterValuesProperty);
            set => SetValue(FilterValuesProperty, value);
        }

        public static readonly DependencyProperty FilterValuesProperty =
            DependencyProperty.Register(
                nameof(FilterValues),
                typeof(IEnumerable<object>),
                typeof(CourierListWindow));

        public object FilterValue
        {
            get => GetValue(FilterValueProperty);
            set => SetValue(FilterValueProperty, value);
        }

        public static readonly DependencyProperty FilterValueProperty =
            DependencyProperty.Register(
                nameof(FilterValue),
                typeof(object),
                typeof(CourierListWindow),
                new PropertyMetadata(null, (d, e) =>
                    ((CourierListWindow)d).RefreshCourierList()));

        public BO.CourierInListSortBy? SortBy
        {
            get => (BO.CourierInListSortBy?)GetValue(SortByProperty);
            set => SetValue(SortByProperty, value);
        }

        public static readonly DependencyProperty SortByProperty =
            DependencyProperty.Register(
                nameof(SortBy),
                typeof(BO.CourierInListSortBy?),
                typeof(CourierListWindow),
                new PropertyMetadata(null, (d, e) =>
                    ((CourierListWindow)d).RefreshCourierList()));

        public bool IsFilterValueEnabled
        {
            get => (bool)GetValue(IsFilterValueEnabledProperty);
            set => SetValue(IsFilterValueEnabledProperty, value);
        }

        public static readonly DependencyProperty IsFilterValueEnabledProperty =
            DependencyProperty.Register(
                nameof(IsFilterValueEnabled),
                typeof(bool),
                typeof(CourierListWindow),
                new PropertyMetadata(false));

        /// <summary>
        /// Observer mutex to prevent concurrent updates to the courier list
        /// </summary>
        private readonly ObserverMutex _courierListMutex = new();
        #endregion

        #region Commands
        public ICommand DeleteCommand { get; }
        #endregion

        #region Event Handlers

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Courier.AddObserver(CourierListObserver);
            s_bl.Order.AddObserver(CourierListObserver);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Courier.RemoveObserver(CourierListObserver);
            s_bl.Order.RemoveObserver(CourierListObserver);
        }

        private void lsvCoursesList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (SelectedCourier != null)
                    new CourierWindow(SelectedCourier.Id).Show();
            }
            catch (Exception ex)
            {
                HandleError(ex, "opening courier details");
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new CourierWindow().Show();
            }
            catch (Exception ex)
            {
                HandleError(ex, "opening add courier window");
            }
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            FilterBy = null;
            SortBy = null;
        }

        #endregion

        #region Logic

        private void ExecuteDelete(object parameter)
        {
            if (parameter is not BO.CourierInList courier) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete {courier.FullName}?",
                "Delete Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                s_bl.Courier.DeleteCourier(managerId, courier.Id);
                RefreshCourierList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "deleting the courier");
            }
        }

        private void RefreshCourierList()
        {
            try
            {
                Couriers = s_bl.Courier.ReadAllCouriers(
                    managerId,
                    FilterBy,
                    FilterValue,
                    SortBy);
            }
            catch (Exception ex)
            {
                HandleError(ex, "loading couriers");
            }
        }

        /// <summary>
        /// Courier list observer method – refreshes the list when notified of changes
        /// </summary>
        private void CourierListObserver()
        {
            // Prevent concurrent refreshes
            if (_courierListMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            // Use BeginInvoke to avoid blocking the notifying thread
            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    // Actual refresh logic
                    RefreshCourierList();
                }
                catch (Exception ex)
                {
                    HandleError(ex, "refreshing courier list via observer");
                }
                finally
                {
                    // Check if a restart was requested during the load
                    if (await _courierListMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        CourierListObserver(); // קריאה חוזרת (בזכות BeginInvoke אין סכנת Stack Overflow)
                    }
                }
            });
        }

        #endregion

        #region Error Handling

        private void HandleError(Exception ex, string actionName)
        {
            string message = ex switch
            {
                BO.BlUnauthorizedAccessException =>
                    "You do not have permission to perform this action.",

                BO.BlUserNotFoundException =>
                    "The current user was not found in the system.",

                BO.BlDoesNotExistException =>
                    "The requested data no longer exists.",

                BO.BlAlreadyExistsException =>
                    "An item with the same identifier already exists.",

                BO.BlInvalidInputException or BO.BlInvalidDataException =>
                    $"Invalid data provided: {ex.Message}",
                BO.BlProcessingException =>
                    $"An error occurred while processing your request: {ex.Message}",
                _ =>
                    $"An unexpected error occurred while {actionName}."
            };

            MessageBox.Show(
                message,
                "System Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        #endregion
    }
}