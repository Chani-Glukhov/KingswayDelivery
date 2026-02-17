using BlApi;
using PL.Courier;
using PL.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PL.Order;

/// <summary>
/// Window for courier to choose an open order to pickup.
/// Uses Dependency Properties for MVVM data binding.
/// </summary>
public partial class ChooseOrderWindow : Window
{
    /// <summary>
    /// Static access to the business logic layer.
    /// </summary>
    private static readonly IBl s_bl = Factory.Get();

    /// <summary>
    /// Courier ID for this session.
    /// </summary>
    private readonly int _courierId;

    /// <summary>
    /// Flag to check if window is fully loaded.
    /// </summary>
    private bool _isLoaded = false;

    /// <summary>
    /// Flag to track if observers were registered.
    /// </summary>
    private bool _observersRegistered = false;

    /// <summary>
    /// Collection of open orders available for the courier.
    /// </summary>
    public ObservableCollection<BO.OpenOrderInList> OpenOrders
    {
        get => (ObservableCollection<BO.OpenOrderInList>)GetValue(OpenOrdersProperty);
        set => SetValue(OpenOrdersProperty, value);
    }

    public static readonly DependencyProperty OpenOrdersProperty =
        DependencyProperty.Register(
            nameof(OpenOrders),
            typeof(ObservableCollection<BO.OpenOrderInList>),
            typeof(ChooseOrderWindow),
            new PropertyMetadata(new ObservableCollection<BO.OpenOrderInList>()));

    /// <summary>
    /// Currently selected order in the DataGrid.
    /// </summary>
    public BO.OpenOrderInList? SelectedOrder
    {
        get => (BO.OpenOrderInList?)GetValue(SelectedOrderProperty);
        set => SetValue(SelectedOrderProperty, value);
    }

    public static readonly DependencyProperty SelectedOrderProperty =
        DependencyProperty.Register(
            nameof(SelectedOrder),
            typeof(BO.OpenOrderInList),
            typeof(ChooseOrderWindow),
            new PropertyMetadata(null));

    /// <summary>
    /// Selected filter for order type.
    /// Changing this triggers automatic list refresh.
    /// </summary>
    public BO.OrderType? SelectedFilterType
    {
        get => (BO.OrderType?)GetValue(SelectedFilterTypeProperty);
        set => SetValue(SelectedFilterTypeProperty, value);
    }

    public static readonly DependencyProperty SelectedFilterTypeProperty =
        DependencyProperty.Register(
            nameof(SelectedFilterType),
            typeof(BO.OrderType?),
            typeof(ChooseOrderWindow),
            new PropertyMetadata(null, OnFilterOrSortChanged));

    /// <summary>
    /// Selected sorting method.
    /// Changing this triggers automatic list refresh.
    /// </summary>
    public BO.OpenOrderSortBy? SelectedSortBy
    {
        get => (BO.OpenOrderSortBy?)GetValue(SelectedSortByProperty);
        set => SetValue(SelectedSortByProperty, value);
    }

    public static readonly DependencyProperty SelectedSortByProperty =
        DependencyProperty.Register(
            nameof(SelectedSortBy),
            typeof(BO.OpenOrderSortBy?),
            typeof(ChooseOrderWindow),
            new PropertyMetadata(null, OnFilterOrSortChanged));

    /// <summary>
    /// Max delivery distance for courier.
    /// </summary>
    public double MaxDistance
    {
        get => (double)GetValue(MaxDistanceProperty);
        set => SetValue(MaxDistanceProperty, value);
    }

    /// <summary>
    /// DependencyProperty for MaxDistance, used for data binding in WPF.
    /// </summary>
    public static readonly DependencyProperty MaxDistanceProperty =
        DependencyProperty.Register(
            nameof(MaxDistance),       // Name of the property
            typeof(double),            // Property type
            typeof(ChooseOrderWindow), // Owner class
            new PropertyMetadata(0.0));// Default value

    /// <summary>
    /// Command that is executed when a pickup action is triggered in the UI.
    /// Typically bound to a button.
    /// </summary>
    public System.Windows.Input.ICommand PickupCommand { get; private set; }

    /// <summary>
    /// Observer mutex to prevent concurrent refreshes.
    /// </summary>
    private readonly ObserverMutex _orderMutex = new();
    /// <summary>
    /// Refresh action for observer pattern.
    /// </summary>
    private Action? _refreshAction;


    /// <summary>
    /// Initializes a new instance of the <see cref="ChooseOrderWindow"/> class.
    /// </summary>
    /// <param name="courierId">The ID of the courier who will pick up orders.</param>
    public ChooseOrderWindow(int courierId)
    {
        InitializeComponent(); // Initialize UI components
        _courierId = courierId; // Store courier ID

        // Initialize the PickupCommand with the ExecutePickup method
        PickupCommand = new AsyncRelayCommand<object>(ExecutePickup);
    }

    

    /// <summary>
    /// Executes the pickup operation for a given order ID.
    /// </summary>
    /// <param name="parameter">Expected to be an integer representing the order ID.</param>
    private async Task ExecutePickup(object parameter)
    {
        // Check if parameter is an int (order ID)
        if (parameter is int orderId)
        {
            try
            {
                // Assign the order to the courier using the business logic layer
                await s_bl.Order.SelectOrderToProcess(_courierId, _courierId, orderId);

                RefreshOrders(); // Refresh the order list in the UI

                // Show a success message
                MessageBox.Show("Order assigned successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                this.Close(); // Close the window after successful assignment
            }
            catch (Exception ex)
            {
                HandleException(ex); // Central exception handler
            }
        }
    }


    /// <summary>
    /// Callback when filter or sort property changes.
    /// </summary>
    private static void OnFilterOrSortChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        try
        {
            var window = (ChooseOrderWindow)d;
            if (window._isLoaded)
                window.RefreshOrders();
        }
        catch (BO.BlInvalidInputException)
        {
            MessageBox.Show(
                "Invalid filter or sort option selected. Please choose valid options.",
                "Invalid Input",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (Exception)
        {
            MessageBox.Show(
                "An error occurred while applying filters or sorting. Please try again.",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Window loaded event - registers observer and loads initial data.
    /// </summary>
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var courier = await s_bl.Courier.ReadCourier(_courierId, _courierId);
            MaxDistance = courier.MaxDisToDelivery ?? 0.0;

            _isLoaded = true;
            RefreshOrders();

            _refreshAction = ObserverRefresh;
            s_bl.Order.AddObserver(_refreshAction);
            _observersRegistered = true;
        }
        catch (Exception ex)
        {
            HandleException(ex); // Central exception handler
        }
    }

    /// <summary>
    /// Window closed event - unregisters observer to prevent memory leaks.
    /// </summary>
    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (_observersRegistered && _refreshAction != null)
        {
            s_bl.Order.RemoveObserver(_refreshAction);
        }

        var courierUserWin = Application.Current.Windows.OfType<CourierUserWindow>().FirstOrDefault();
        if (courierUserWin != null)
        {
            courierUserWin.Activate();
            courierUserWin.Focus();
        }

        base.OnClosing(e);
    }

    /// <summary>
    /// Refreshes the list of open orders from BL.
    /// </summary>
    private void RefreshOrders()
    {
        if (!_isLoaded) return;

        try
        {
            var orders = s_bl.Order.ReadOpenOrdersForCourier(
                _courierId, _courierId, SelectedFilterType, SelectedSortBy);
            OpenOrders = new ObservableCollection<BO.OpenOrderInList>(orders);
        }
        catch (Exception ex)
        {
            HandleException(ex); // Central exception handler
        }
    }

    /// <summary>
    /// Observer callback - refreshes data when orders change.
    /// Uses Dispatcher for thread safety.
    /// </summary>
    private void ObserverRefresh()
    {
        // Prevent concurrent refreshes
        if (_orderMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                // Only refresh if window is loaded
                if (_isLoaded)
                    RefreshOrders();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                // Check if a restart was requested during loading
                if (await _orderMutex.UnsetLoadInProgressAndCheckRestartRequested())
                {
                    ObserverRefresh();
                }
            }
        });
    }


    /// <summary>
    /// Reset filters button click.
    /// </summary>
    private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _isLoaded = false;  // Prevent multiple refreshes during reset
            SelectedFilterType = null;
            SelectedSortBy = null;
            _isLoaded = true;
            RefreshOrders();
        }
        catch (Exception ex)
        {
            HandleException(ex); // Central exception handler
        }
    }

    /// <summary>
    /// Central exception handler for this window.
    /// Shows user-friendly messages depending on exception type.
    /// </summary>
    private void HandleException(Exception ex)
    {
        switch (ex)
        {
            case BO.BlUnauthorizedAccessException uaEx:
                MessageBox.Show($"Unauthorized access: {uaEx.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                break;

            case BO.BlUserNotFoundException:
                MessageBox.Show("Courier not found. Please log in again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                break;

            case BO.BlInvalidInputException:
                MessageBox.Show(
                    "You are not currently active. Please contact your manager.",
                    "Inactive Courier",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                break;

            case BO.BlDoesNotExistException dne:
                MessageBox.Show("This item does not exist.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                break;

            case DO.DalDoesNotExistException dalEx:
                MessageBox.Show($"Data not found: {dalEx.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                break;

            default:
                MessageBox.Show(
                    $"An unexpected error occurred: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                break;
        }
    }



    /// <summary>
    /// Close button click.
    /// </summary>
    private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

}
