using BO;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using PL.Helpers;

namespace PL.Order;

/// <summary>
/// Window for adding/updating an order.
/// Handles observers, cancellation, and main add/update actions.
/// </summary>
public partial class OrderWindow : Window
{
    /// <summary>
    /// Access BL layer via factory.
    /// </summary>
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    #region Dependency Properties

    /// <summary>
    /// Current order displayed in the window.
    /// </summary>
    public BO.Order CurrentOrder
    {
        get => (BO.Order)GetValue(CurrentOrderProperty);
        set => SetValue(CurrentOrderProperty, value);
    }
    public static readonly DependencyProperty CurrentOrderProperty =
        DependencyProperty.Register("CurrentOrder", typeof(BO.Order), typeof(OrderWindow));

    /// <summary>
    /// Button text: Add or Update.
    /// </summary>
    public string ButtonText
    {
        get => (string)GetValue(ButtonTextProperty);
        set => SetValue(ButtonTextProperty, value);
    }
    public static readonly DependencyProperty ButtonTextProperty =
        DependencyProperty.Register("ButtonText", typeof(string), typeof(OrderWindow), new PropertyMetadata("Add"));

    /// <summary>
    /// Observer mutex to prevent re-entrancy.
    /// </summary>
    private readonly ObserverMutex _orderMutex = new(); // stage 7

    /// <summary>
    /// Observer action for order updates.
    /// </summary>
    private Action? _observerAction;

    #endregion

    /// <summary>
    /// Constructor receives an ID. Default -1 = Add mode.
    /// </summary>
    public OrderWindow(int id = -1)
    {
        InitializeComponent();

        if (id == -1) // Add mode
        {
            CurrentOrder = new BO.Order { Type = BO.OrderType.Private };
            ButtonText = "Add";
        }
        else // Update mode
        {

            ButtonText = "Update";
            _ = LoadOrderDetailsAsync(id);


        }
    }

    /// <summary>
    /// Hasynchronous loading of order details for update mode.
    /// </summary>
    private async Task LoadOrderDetailsAsync(int id)
    {
        try
        {
            this.Cursor = Cursors.Wait;
            var managerId = s_bl.Admin.GetConfig().ManagerId;
            CurrentOrder = await s_bl.Order.ReadOrder(managerId, id);
            _observerAction = OrderObserver;
            s_bl.Order.AddObserver(CurrentOrder.OrderId, _observerAction);


        }
        catch (Exception ex)
        {
            HandleError(ex, "loading order");
            this.Close();
        }
        finally
        {
            this.Cursor = Cursors.Arrow;
        }
    }

    /// <summary>
    /// Observer refresh logic.
    /// </summary>
    private void OrderObserver()
    {
        // Prevent re-entrancy
        if (_orderMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        // Update UI on main thread
        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                // Refresh order details
                var managerId = s_bl.Admin.GetConfig().ManagerId;
                CurrentOrder = await s_bl.Order.ReadOrder(managerId, CurrentOrder.OrderId);
            }
            catch (Exception ex)
            {
                HandleError(ex, "updating order via observer");
            }
            finally
            {
                // Release mutex and check for restart
                if (await _orderMutex.UnsetLoadInProgressAndCheckRestartRequested())
                {
                    OrderObserver();
                }
            }
        });
    }

    /// <summary>
    /// Cleanup observer on window close.
    /// </summary>
    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (ButtonText == "Update" && CurrentOrder != null && _observerAction != null)
        {
            s_bl.Order.RemoveObserver(CurrentOrder.OrderId, _observerAction);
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

    /// <summary>
    /// Cancel order button click.
    /// </summary>
    private void BtnCancelOrder_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null)
        {
            MessageBox.Show("No order loaded.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show($"Cancel order {CurrentOrder.OrderId}?", "Confirm Cancellation", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes) return;

        try
        {
            var managerId = s_bl.Admin.GetConfig().ManagerId;
            s_bl.Order.CancelOrder(managerId, CurrentOrder.OrderId);

            MessageBox.Show("Order was cancelled successfully.", "Update Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
        catch (Exception ex)
        {
            HandleError(ex, "cancelling order");
        }
    }

    /// <summary>
    /// Add or Update order button click.
    /// </summary>
    private async void BtnAddUpdate_Click(object sender, RoutedEventArgs e)
    {
        bool success = false;
        this.IsEnabled = false; // Disable UI to prevent duplicate clicks

        try
        {
            var cfg = s_bl.Admin.GetConfig();

            if (ButtonText == "Add")
            {
                await s_bl.Order.CreateOrder(cfg.ManagerId, CurrentOrder);
                MessageBox.Show("Order has been successfully created.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                success = true;
            }
            else
            {
                await s_bl.Order.UpdateOrder(cfg.ManagerId, CurrentOrder);
                MessageBox.Show("Order details have been updated.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                success = true;
            }
        }
        catch (Exception ex)
        {
            HandleError(ex, "adding/updating order");
            if (ButtonText == "Update" && CurrentOrder != null)
            {
                await LoadOrderDetailsAsync(CurrentOrder.OrderId);
            }
        }
        finally
        {
            this.IsEnabled = true;
        }

        if (success) this.Close();
    }

    /// <summary>
    /// Unified exception handler with user-friendly messages.
    /// </summary>
    private void HandleError(Exception ex, string actionName)
    {
        string message = ex switch
        {
            BO.BlUnauthorizedAccessException => "You do not have permission for this action.",
            BO.BlUserNotFoundException => "Configuration user not found.",
            BO.BlDoesNotExistException => $"Requested data does not exist: {ex.Message}",
            BO.BlAlreadyExistsException => $"Entity already exists: {ex.Message}",
            BO.BlInvalidDataException or BO.BlInvalidInputException => $"Invalid data: {ex.Message}",
            BO.BlProcessingException => $"Internal system error during {actionName}: {ex.Message}",
            _ => $"Unexpected error while {actionName}: {ex.Message}"
        };

        MessageBox.Show(message, "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
        Debug.WriteLine(ex);
    }

}
