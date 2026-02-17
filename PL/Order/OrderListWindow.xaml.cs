using PL.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;

namespace PL
{
    /// <summary>
    /// Interaction logic for OrderListWindow.xaml.
    /// This window shows a list of all orders.
    /// </summary>
    public partial class OrderListWindow : Window
    {

        /// <summary>
        /// expose ICommand for XAML binding
        /// </summary>
        public ICommand CancelOrderCommand { get; }

        /// <summary>
        /// Static reference to the Business Logic layer.
        /// </summary>
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Object to synchronize access to the order list.
        /// </summary>
        private readonly ObserverMutex _orderListMutex = new(); // stage 7

        /// <summary>
        /// Observer action to refresh the order list.
        /// </summary>
        private Action? _observerAction;

        /// <summary>
        /// Preserved filter status from matrix view (if any).
        /// </summary>
        private readonly BO.OrderStatus? _matrixStatus = null;

        /// <summary>
        /// Preserved filter schedule from matrix view (if any).
        /// </summary>
        private readonly BO.ScheduleStatus? _matrixSchedule = null;

        /// <summary>
        /// Default constructor.
        /// Initializes the window and loads all orders.
        /// </summary>
        public OrderListWindow()
        {
            try
            {
                InitializeComponent();

                // Get all filter types from the Enum
                OrderInListFilterByValues =
                    Enum.GetValues(typeof(BO.OrderInListFilterBy))
                        .Cast<BO.OrderInListFilterBy>();

                // initialize command (can-execute checks SelectedOrder != null and Open status)
                CancelOrderCommand = new RelayCommand(
                    _ => ExecuteCancelSelectedOrder(),
                    _ => SelectedOrder != null && SelectedOrder.OrderStatus == BO.OrderStatus.Open
                );
                // Load the orders for the first time
                RefreshOrderList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "opening the orders window");
                Close();
            }
        }
        /// <summary>
        /// process to cancel the selected order
        /// </summary>
        private void ExecuteCancelSelectedOrder()
        {
            if (SelectedOrder == null) return;

            // call the same code you run from BtnCancelOrder_Click
            var result = MessageBox.Show($"Cancel order {SelectedOrder.OrderId}?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                var managerId = s_bl.Admin.GetConfig().ManagerId;
                s_bl.Order.CancelOrder(managerId, SelectedOrder.OrderId);
                MessageBox.Show("Order was cancelled successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshOrderList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "cancelling the order");
            }
        }


        /// <summary>
        /// Constructor that opens the window with specific filters.
        /// </summary>
        /// <param name="status">The order status to filter by.</param>
        /// <param name="schedule">The schedule status to filter by.</param>
        public OrderListWindow(BO.OrderStatus status, BO.ScheduleStatus schedule)
        {
            try
            {
                InitializeComponent();

                _matrixStatus = status;
                _matrixSchedule = schedule;

                OrderInListFilterByValues = Enum.GetValues(typeof(BO.OrderInListFilterBy)).Cast<BO.OrderInListFilterBy>();

                CancelOrderCommand = new RelayCommand(
                    _ => ExecuteCancelSelectedOrder(),
                    _ => SelectedOrder != null && SelectedOrder.OrderStatus == BO.OrderStatus.Open
                );

                RefreshOrderList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "filtering orders");
                Close();
            }
        }

        #region Dependency Properties

        /// <summary>
        /// The list of orders shown in the data grid.
        /// </summary>
        public IEnumerable<BO.OrderInList> Orders
        {
            get => (IEnumerable<BO.OrderInList>)GetValue(OrdersProperty);
            set => SetValue(OrdersProperty, value);
        }

        public static readonly DependencyProperty OrdersProperty =
            DependencyProperty.Register(
                nameof(Orders),
                typeof(IEnumerable<BO.OrderInList>),
                typeof(OrderListWindow));

        /// <summary>
        /// The order that the user selected in the list.
        /// </summary>
        public BO.OrderInList SelectedOrder
        {
            get => (BO.OrderInList)GetValue(SelectedOrderProperty);
            set => SetValue(SelectedOrderProperty, value);
        }

        public static readonly DependencyProperty SelectedOrderProperty =
            DependencyProperty.Register(
                nameof(SelectedOrder),
                typeof(BO.OrderInList),
                typeof(OrderListWindow));

        /// <summary>
        /// List of available filter categories.
        /// </summary>
        public IEnumerable<BO.OrderInListFilterBy> OrderInListFilterByValues
        {
            get => (IEnumerable<BO.OrderInListFilterBy>)
                GetValue(OrderInListFilterByValuesProperty);
            set => SetValue(OrderInListFilterByValuesProperty, value);
        }

        public static readonly DependencyProperty OrderInListFilterByValuesProperty =
            DependencyProperty.Register(
                nameof(OrderInListFilterByValues),
                typeof(IEnumerable<BO.OrderInListFilterBy>),
                typeof(OrderListWindow));

        /// <summary>
        /// The category chosen for filtering.
        /// </summary>
        public BO.OrderInListFilterBy? FilterBy
        {
            get => (BO.OrderInListFilterBy?)GetValue(FilterByProperty);
            set => SetValue(FilterByProperty, value);
        }

        public static readonly DependencyProperty FilterByProperty =
            DependencyProperty.Register(
                nameof(FilterBy),
                typeof(BO.OrderInListFilterBy?),
                typeof(OrderListWindow),
                new PropertyMetadata(null, (d, e) =>
                {
                    var win = (OrderListWindow)d;

                    // Clear existing filter value when category changes
                    win.FilterValue = null;

                    // Populate the values for the chosen category
                    win.FilterValues = e.NewValue switch
                    {
                        BO.OrderInListFilterBy.Type =>
                            Enum.GetValues(typeof(BO.OrderType)).Cast<object>(),

                        BO.OrderInListFilterBy.OrderStatus =>
                            Enum.GetValues(typeof(BO.OrderStatus)).Cast<object>(),

                        BO.OrderInListFilterBy.ScheduleStatus =>
                            Enum.GetValues(typeof(BO.ScheduleStatus)).Cast<object>(),

                        _ => null
                    };

                    win.RefreshOrderList();
                }));

        /// <summary>
        /// The list of specific values for the chosen filter category.
        /// </summary>
        public IEnumerable<object> FilterValues
        {
            get => (IEnumerable<object>)GetValue(FilterValuesProperty);
            set => SetValue(FilterValuesProperty, value);
        }

        public static readonly DependencyProperty FilterValuesProperty =
            DependencyProperty.Register(
                nameof(FilterValues),
                typeof(IEnumerable<object>),
                typeof(OrderListWindow));

        /// <summary>
        /// The specific value chosen for the filter.
        /// </summary>
        public object FilterValue
        {
            get => GetValue(FilterValueProperty);
            set => SetValue(FilterValueProperty, value);
        }

        public static readonly DependencyProperty FilterValueProperty =
            DependencyProperty.Register(
                nameof(FilterValue),
                typeof(object),
                typeof(OrderListWindow),
                new PropertyMetadata(null, (d, e) =>
                {
                    ((OrderListWindow)d).RefreshOrderList();
                }));

        /// <summary>
        /// The option chosen for sorting the list.
        /// </summary>
        public BO.OrderInListSortBy? SortBy
        {
            get => (BO.OrderInListSortBy?)GetValue(SortByProperty);
            set => SetValue(SortByProperty, value);
        }

        public static readonly DependencyProperty SortByProperty =
            DependencyProperty.Register(
                nameof(SortBy),
                typeof(BO.OrderInListSortBy?),
                typeof(OrderListWindow),
                new PropertyMetadata(null, (d, e) =>
                {
                    ((OrderListWindow)d).RefreshOrderList();
                }));

        #endregion

        #region Logic

        /// <summary>
        /// Gets the latest order list from the business logic layer.
        /// </summary>
        private void RefreshOrderList()
        {
            try
            {
                int managerId = s_bl.Admin.GetConfig().ManagerId;

                var list = s_bl.Order.ReadAllOrdersInList(
                    managerId,
                    FilterBy,
                    FilterValue,
                    SortBy);

                if (_matrixStatus != null && _matrixSchedule != null)
                {
                    list = list.Where(o => o.OrderStatus == _matrixStatus &&
                                          o.ScheduleStatus == _matrixSchedule);
                }

                Orders = list.ToList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "refreshing the orders list");
            }
        }

        /// <summary>
        /// Function called by the observer to refresh the UI.
        /// </summary>
        private void OrderListObserver()
        {
            // If a load is already in progress, or a restart is needed, exit early
            if (_orderListMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            // Use Dispatcher to ensure UI thread access
            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    // Perform the refresh
                    RefreshOrderList();
                }
                catch (Exception ex)
                {
                    HandleError(ex, "refreshing the orders list via observer");
                }
                finally
                {
                    // Check if a restart is needed after finishing the load
                    if (await _orderListMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        OrderListObserver();
                    }
                }
            });
        }

        /// <summary>
        /// Registers the observer when the window is loaded.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _observerAction = OrderListObserver;
                s_bl.Order.AddObserver(_observerAction);
                RefreshOrderList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "starting the observer");
            }
        }

        /// <summary>
        /// Removes the observer when the window is closed.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            try
            {
                // Remove the observer to prevent memory leaks
                if (_observerAction != null)
                {
                    s_bl.Order.RemoveObserver(_observerAction);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error removing observer: " + ex.Message);
            }
        }

        /// <summary>
        /// Opens the details window for a specific order when double-clicked.
        /// </summary>
        private void DgOrders_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (SelectedOrder != null)
                    new PL.Order.OrderWindow(SelectedOrder.OrderId).Show();
            }
            catch (Exception ex)
            {
                HandleError(ex, "showing order details");
            }
        }

        /// <summary>
        /// Cancels the order that is currently selected.
        /// </summary>
        private void BtnCancelOrder_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Please select an order first.", "Selection Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Cancel order {SelectedOrder.OrderId}?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                s_bl.Order.CancelOrder(s_bl.Admin.GetConfig().ManagerId, SelectedOrder.OrderId);
                MessageBox.Show("Order was cancelled successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshOrderList();
            }
            catch (Exception ex)
            {
                HandleError(ex, "cancelling the order");
            }
        }

        /// <summary>
        /// Clears all filters and sort options.
        /// </summary>
        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            FilterBy = null;
            SortBy = null;
        }

        /// <summary>
        /// Opens the window to create a new order.
        /// </summary>
        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new PL.Order.OrderWindow().Show();
            }
            catch (Exception ex)
            {
                HandleError(ex, "opening the add order window");
            }
        }

        #endregion

        #region Error Handling

        /// <summary>
        /// Shows a user-friendly message for any error.
        /// </summary>
        /// <param name="ex">The exception that happened.</param>
        /// <param name="actionName">What the user was trying to do.</param>
        private void HandleError(Exception ex, string actionName)
        {
            string message = ex switch
            {
                BO.BlUnauthorizedAccessException =>
                    "You do not have permission for this action.",

                BO.BlUserNotFoundException =>
                    "Current user was not found. Please check setup.",

                BO.BlDoesNotExistException =>
                    "This item was not found. It may be deleted.",

                BO.BlInvalidDataException =>
                    "This action is not allowed for this order right now.",

                BO.BlProcessingException =>
                    "A server error occurred. Please try again later.",

                _ => $"An unexpected error happened while {actionName}."
            };

            MessageBox.Show(message, "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Debug.WriteLine(ex);
        }

        #endregion
    }
}