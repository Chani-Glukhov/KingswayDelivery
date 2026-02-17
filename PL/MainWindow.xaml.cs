using PL.Courier;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PL.Helpers;

namespace PL;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(int requesterId)
    {
        InitializeComponent();
        CurrentTime = s_bl.Admin.GetClock();
        Configuration = s_bl.Admin.GetConfig();
        OrderSummaryCounts = new int[15];
    }

    /// <summary>
    /// Variable for the Business Logic layer
    /// </summary>
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    private string _originalManagerPassword = string.Empty;

    /// <summary>
    /// metadata for the CurrentTime dependency property
    /// </summary>
    public static readonly DependencyProperty CurrentTimeProperty =
        DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow));

    /// <summary>
    /// property for the current time in the system
    /// </summary>
    public DateTime CurrentTime
    {
        get { return (DateTime)GetValue(CurrentTimeProperty); }
        set { SetValue(CurrentTimeProperty, value); }
    }

    /// <summary>
    /// property for the configuration settings
    /// </summary>
    public BO.Config Configuration
    {
        get { return (BO.Config)GetValue(ConfigurationProperty); }
        set { SetValue(ConfigurationProperty, value); }
    }

    /// <summary>
    /// metadata for the Configuration dependency property
    /// </summary>
    public static readonly DependencyProperty ConfigurationProperty =
        DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow));

    // Fields to track open windows to ensure only one instance exists
    private CourierListWindow? courierListWindow = null;
    private OrderListWindow? orderListWindow = null;

    /// <summary>
    /// Dependency property for the Simulator button text.
    /// </summary>
    public static readonly DependencyProperty SimulatorButtonTextProperty =
        DependencyProperty.Register("SimulatorButtonText", typeof(string), typeof(MainWindow), new PropertyMetadata("Start Simulation ▶"));

    /// <summary>
    /// Property for the Simulator button text.
    /// </summary>
    public string SimulatorButtonText
    {
        get { return (string)GetValue(SimulatorButtonTextProperty); }
        set { SetValue(SimulatorButtonTextProperty, value); }
    }

    /// <summary>
    /// Dependency property for the Order Summary Counts.
    /// </summary>
    public static readonly DependencyProperty OrderSummaryCountsProperty =
    DependencyProperty.Register("OrderSummaryCounts", typeof(int[]), typeof(MainWindow));

    /// <summary>
    /// SimulatorSpeed for stage 7
    /// </summary>
    public double SimulatorSpeed
    {
        get => (double)GetValue(SimulatorSpeedProperty);
        set => SetValue(SimulatorSpeedProperty, value);
    }

    public static readonly DependencyProperty SimulatorSpeedProperty =
        DependencyProperty.Register(nameof(SimulatorSpeed), typeof(double), typeof(MainWindow), new PropertyMetadata(1.0));

    /// <summary>
    /// Property for the Order Summary Counts.
    /// </summary>
    public int[] OrderSummaryCounts
    {
        get { return (int[])GetValue(OrderSummaryCountsProperty); }
        set { SetValue(OrderSummaryCountsProperty, value); }
    }

    /// <summary>
    ///    property for the CurrentTimeText dependency property
    /// </summary>
    public static readonly DependencyProperty CurrentTimeTextProperty =
    DependencyProperty.Register(
        nameof(CurrentTimeText),
        typeof(string),
        typeof(MainWindow),
        new PropertyMetadata(string.Empty));

    /// <summary>
    /// Current time text representation
    /// </summary>
    public string CurrentTimeText
    {
        get => (string)GetValue(CurrentTimeTextProperty);
        set => SetValue(CurrentTimeTextProperty, value);
    }

    /// <summary>
    /// Interval for the simulator
    /// </summary>
    public int Interval
    {
        get { return (int)GetValue(IntervalProperty); }
        set { SetValue(IntervalProperty, value); }
    }
    public static readonly DependencyProperty IntervalProperty =
        DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow), new PropertyMetadata(1));

    /// <summary>
    /// Indicates if the simulator is currently running
    /// </summary>
    public bool IsSimulatorRunning
    {
        get { return (bool)GetValue(IsSimulatorRunningProperty); }
        set { SetValue(IsSimulatorRunningProperty, value); }
    }
    public static readonly DependencyProperty IsSimulatorRunningProperty =
        DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

    /// <summary>
    /// Observer mutex for clock updates
    /// </summary>
    private readonly ObserverMutex _clockMutex = new(); // stage 7

    /// <summary>
    /// Observer mutex for configuration updates
    /// </summary>
    private readonly ObserverMutex _configMutex = new(); // stage 7

    /// <summary>
    /// Clock observer action
    /// </summary>
    private Action? _clockObserverAction;

    /// <summary>
    /// Configuration observer action
    /// </summary>
    private Action? _configObserverAction;

    /// <summary>
    /// Handles the click event for the "Add One Minute" button, advancing the system clock by one minute.
    /// </summary>
    /// <param name="sender">The source of the event, typically the button that was clicked.</param>
    /// <param name="e">The event data associated with the button click.</param>
    private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Minute);
        }
        catch (BO.BlProcessingException)
        {
            MessageBox.Show(
                "Could not change the system time. Please try again later.",
                "Operation Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Handles the click event for the "Add One Hour" button, advancing the system clock by one hour.
    /// </summary>
    /// <param name="sender">The source of the event, typically the button that was clicked.</param>
    /// <param name="e">The event data associated with the button click.</param>
    private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Hour);
        }
        catch (BO.BlProcessingException)
        {
            MessageBox.Show(
                "Could not change the system time. Please try again later.",
                "Operation Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Handles the click event for the "Add One Day" button, advancing the application's internal clock by one day.
    /// </summary>
    /// <param name="sender">The source of the event, typically the button that was clicked.</param>
    /// <param name="e">The event data associated with the button click.</param>
    private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Day);
        }
        catch (BO.BlProcessingException)
        {
            MessageBox.Show(
                "Could not change the system time. Please try again later.",
                "Operation Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Handles the click event for the "Add One Year" button, advancing the application's clock by one year.
    /// </summary>
    /// <param name="sender">The source of the event, typically the button that was clicked.</param>
    /// <param name="e">The event data associated with the button click.</param>
    private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Year);
        }
        catch (BO.BlProcessingException)
        {
            MessageBox.Show(
                "Could not change the system time. Please try again later.",
                "Operation Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Handles the click event of the Save Configuration button, saving the current configuration settings.
    /// </summary>
    /// <remarks>Displays a message box to inform the user of the result of the save operation. If the
    /// configuration is invalid or an error occurs, an error message is shown.</remarks>
    /// <param name="sender">The source of the event, typically the Save Configuration button.</param>
    /// <param name="e">The event data associated with the click event.</param>
    private void BtnSaveConfig_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (Configuration == null)
            {
                MessageBox.Show("Configuration is not loaded.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!DateTime.TryParseExact(
                    CurrentTimeText,
                    "dd/MM/yyyy HH:mm:ss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedTime))
            {
                var realClock = s_bl.Admin.GetClock();
                CurrentTime = realClock;
                CurrentTimeText = realClock.ToString("dd/MM/yyyy HH:mm:ss");

                MessageBox.Show("Invalid date/time format.", "Input Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CurrentTime = parsedTime;
            Configuration.Clock = parsedTime;

            if (Configuration.ManagerPassword == _originalManagerPassword)
                Configuration.ManagerPassword = string.Empty;

            s_bl.Admin.SetConfig(Configuration);

            var updatedConfig = s_bl.Admin.GetConfig();
            _originalManagerPassword = updatedConfig.ManagerPassword ?? string.Empty;
            Configuration = updatedConfig;

            CurrentTime = Configuration.Clock;
            CurrentTimeText = CurrentTime.ToString("dd/MM/yyyy HH:mm:ss");

            MessageBox.Show("Configuration saved successfully!",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (BO.BlInvalidInputException ex)
        {
            MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlProcessingException ex)
        {
            MessageBox.Show(ex.Message, "Processing Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Unexpected Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }


    /// <summary>
    /// method to observe the system clock and update the CurrentTime property
    /// </summary>
    private void clockObserver()
    {
        //If a load is already in progress or a restart is required, exit early
        if (_clockMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        // Use Dispatcher to ensure UI updates occur on the main thread
        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                // Fetch the updated clock from the business logic layer
                var clock = s_bl.Admin.GetClock();

                // Update the CurrentTime property and its textual representation
                CurrentTime = clock;
                CurrentTimeText = clock.ToString("dd/MM/yyyy HH:mm:ss");

                // Refresh the order summary data
                LoadOrderSummary();
            }
            catch (BO.BlProcessingException ex)
            {
                MessageBox.Show($"Operation failed: {ex.Message}", "Processing Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (BO.BlUnauthorizedAccessException ex)
            {
                MessageBox.Show($"Operation failed: {ex.Message}", "Unauthorized Access", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (BO.BlUserNotFoundException ex)
            {
                MessageBox.Show($"Operation failed: {ex.Message}", "User Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (BO.BlDoesNotExistException ex)
            {
                MessageBox.Show($"Operation failed: {ex.Message}", "Does Not Exist", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Release the mutex and check if a restart is needed
                if (await _clockMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    clockObserver();
            }
        });
    }

    /// <summary>
    /// method to observe the configuration and update the Configuration property
    /// </summary>
    private void configObserver()
    {
        if (_configMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                Configuration = s_bl.Admin.GetConfig();
                LoadOrderSummary();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (await _configMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    configObserver();
            }
        });
    }

    /// <summary>
    /// Handles the <c>Loaded</c> event of the window, initializing the current time and configuration, and registering
    /// observers for clock and configuration changes.
    /// </summary>
    /// <remarks>This method sets up the initial state of the window by retrieving the current system time and
    /// configuration values. It also registers observers to receive updates when the clock or configuration changes,
    /// ensuring the window remains synchronized with application state.</remarks>
    /// <param name="sender">The source of the event, typically the window instance.</param>
    /// <param name="e">The event data associated with the window's <c>Loaded</c> event.</param>
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            //get initial values
            CurrentTime = s_bl.Admin.GetClock();
            CurrentTimeText = CurrentTime.ToString("dd/MM/yyyy HH:mm:ss");

            //get initial configuration
            Configuration = s_bl.Admin.GetConfig();

           _originalManagerPassword = Configuration.ManagerPassword ?? string.Empty;

            //define observers
            _clockObserverAction = clockObserver;
            _configObserverAction = configObserver;

            //register observers
            s_bl.Admin.AddClockObserver(_clockObserverAction);
            s_bl.Admin.AddConfigObserver(_configObserverAction);

            //initial load of order summary
            LoadOrderSummary();
        }
        catch (BO.BlProcessingException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "Processing Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "Unauthorized Access", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlUserNotFoundException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "User Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlDoesNotExistException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "Does Not Exist", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

    }

    /// <summary>
    /// Handles the <c>Closed</c> event of the window by removing registered observers for clock and configuration
    /// changes.
    /// </summary>
    /// <param name="sender">The source of the event, typically the window that was closed.</param>
    /// <param name="e">An <see cref="EventArgs"/> instance containing event data.</param>
    private void Window_Closed(object sender, EventArgs e)
    {
        // If the simulator is running, stop it
        if (IsSimulatorRunning)
        {
            s_bl.Admin.StopSimulator();
        }

        //remove previously registered observers
        if (_clockObserverAction != null)
            s_bl.Admin.RemoveClockObserver(_clockObserverAction);

        //remove configuration observer
        if (_configObserverAction != null)
            s_bl.Admin.RemoveConfigObserver(_configObserverAction);
    }

    /// <summary>
    /// open order list window
    /// </summary>
    /// <param name="sender">The source of the event, typically the control that was clicked.</param>
    /// <param name="e">The event data associated with the click event.</param>
    private void BtnOpenOrderList_Click(object sender, RoutedEventArgs e)
    {
        // Ensure only one instance of OrderListWindow is open
        if (orderListWindow == null)
        {
            // Create and show a new instance of OrderListWindow
            orderListWindow = new OrderListWindow();
            // Set the owner of the window to the main window
            orderListWindow.Owner = this;
            // When the window is closed, set the reference to null
            orderListWindow.Closed += (s, args) => orderListWindow = null;
            orderListWindow.Show();
        }
        else
        {
            // If the window is minimized, restore it
            if (orderListWindow.WindowState == WindowState.Minimized)
                orderListWindow.WindowState = WindowState.Normal;
            // Bring the existing window to the foreground
            orderListWindow.Activate();
        }
    }

    /// <summary>
    /// Handles the click event for opening the course list window.
    /// </summary>
    /// <param name="sender">The source of the event, typically the control that was clicked.</param>
    /// <param name="e">The event data associated with the click event.</param>
    private void BtnOpenCourierList_Click(object sender, RoutedEventArgs e)
    {
        // Ensure only one instance of CourierListWindow is open
        if (courierListWindow == null)
        {
            // Create and show a new instance of CourierListWindow
            courierListWindow = new CourierListWindow();
            // Set the owner of the window to the main window
            courierListWindow.Owner = this;
            // When the window is closed, set the reference to null
            courierListWindow.Closed += (s, args) => courierListWindow = null;
            courierListWindow.Show();
        }
        else
        {
            // If the window is minimized, restore it
            if (courierListWindow.WindowState == WindowState.Minimized)
                courierListWindow.WindowState = WindowState.Normal;
            // Bring the existing window to the foreground
            courierListWindow.Activate();
        }
    }

    /// <summary>
    /// Handles the click event for the Initialize Database button, prompting the user for confirmation before
    /// initializing the database.
    /// </summary>
    /// <remarks>Displays a confirmation dialog to the user. If the user confirms, the method initializes the
    /// database and notifies the user upon successful completion.</remarks>
    /// <param name="sender">The source of the event, typically the button that was clicked.</param>
    /// <param name="e">The event data associated with the click event.</param>
    private void BtnInitializeDB_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // 1. User confirmation
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to initialize the database? This action will create new data.",
                "Initialize Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            // 2. If user confirmed, proceed with initialization
            if (result == MessageBoxResult.Yes)
            {
                PerformDbAction(() => s_bl.Admin.InitializeDB(), "Database initialized successfully!");
            }
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to initialize the database. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Handles the click event for the Reset Database button, prompting the user for confirmation before resetting the
    /// database.
    /// </summary>
    /// <remarks>Displays a confirmation dialog to the user. If the user confirms, the database is reset and
    /// all data is deleted. This action cannot be undone.</remarks>
    /// <param name="sender">The source of the event, typically the Reset Database button.</param>
    /// <param name="e">The event data associated with the button click.</param>
    private void BtnResetDB_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // 1. User confirmation
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to reset the database? All data will be deleted!",
                "Reset Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            // 2. If user confirmed, proceed with reset
            if (result == MessageBoxResult.Yes)
            {
                PerformDbAction(() => s_bl.Admin.ResetDB(), "Database reset successfully!");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Performs a database action with error handling and user notifications.
    /// </summary>
    /// <param name="dbAction">The database action to perform.</param>
    /// <param name="successMessage">The message to display upon successful completion.</param>
    private void PerformDbAction(Action dbAction, string successMessage)
    {
        // 2. Change cursor to hourglass/wait
        Mouse.OverrideCursor = Cursors.Wait;

        try
        {
            // 3. Close all other open windows except the main one
            CloseAllOtherWindows();

            // 4. Execute the DB action (Initialize or Reset)
            dbAction.Invoke();
            LoadOrderSummary();
            CurrentTime = s_bl.Admin.GetClock();
            Configuration = s_bl.Admin.GetConfig();
            // Success message
            MessageBox.Show(successMessage, "Action Completed", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (BO.BlProcessingException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "Processing Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "Unauthorized Access", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlUserNotFoundException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "User Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (BO.BlDoesNotExistException ex)
        {
            MessageBox.Show($"Operation failed: {ex.Message}", "Does Not Exist", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            // 5. Always revert cursor to default
            Mouse.OverrideCursor = null;
        }
    }

    /// <summary>
    /// Method to close all open windows in the application except for the main window.
    /// </summary>
    private void CloseAllOtherWindows()
    {
        // Collect windows to close to avoid modifying the collection while iterating
        List<Window> windowsToClose = new List<Window>();

        // Identify all windows except the main one
        foreach (Window w in Application.Current.Windows)
        {
            // Skip the main window
            if (w != this && w is not LoginWindow)
            {
                windowsToClose.Add(w);
            }
        }

        // Close the collected windows
        foreach (Window w in windowsToClose)
        {
            w.Close();
        }
    }

    /// <summary>
    /// Method to load the order summary data into the UI.
    /// </summary>
    private void LoadOrderSummary()
    {
        try
        {
            // Get the 15-cell array (5 OrderStatuses * 3 ScheduleStatuses)
            OrderSummaryCounts = s_bl.Order.GetOrderStatusSummary(s_bl.Admin.GetConfig().ManagerId);
        }
        catch (BO.BlProcessingException)
        {
            MessageBox.Show("The operation failed due to a system error. Please try again later.", "Processing Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (BO.BlUnauthorizedAccessException)
        {
            MessageBox.Show("You do not have permission to view this data.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (BO.BlUserNotFoundException)
        {
            MessageBox.Show("The requested user was not found. Please check your settings.", "User Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (BO.BlDoesNotExistException)
        {
            MessageBox.Show("The requested data does not exist.", "Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception)
        {
            MessageBox.Show("An unexpected error occurred. Please contact support.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Click event handler for the Simulator button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Simulator button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void BtnSimulator_Click(object sender, RoutedEventArgs e)
    {
        // Determine the interval based on the SimulatorSpeed property
        if (!IsSimulatorRunning)
        {
            try
            {
                // Start the simulator with the calculated interval
                s_bl.Admin.StartSimulator(Interval);
                IsSimulatorRunning = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Simulator Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        else
        {
            // Stop the simulator
            s_bl.Admin.StopSimulator();
            IsSimulatorRunning = false;
        }
    }

    /// <summary>
    /// Opens a filtered order list window based on the provided order status and schedule status.
    /// </summary>
    /// <param name="status">Order Status</param>
    /// <param name="schedule">Order Schdule time</param>
    private void OpenFilteredList(BO.OrderStatus status, BO.ScheduleStatus schedule)
    {
        // Create and show a new instance of OrderListWindow with filters
        var win = new OrderListWindow(status, schedule);
        // Set the owner of the window to the main window
        win.Owner = this;
        // Show the window
        win.Show();
    }

    /// <summary>
    /// Click event handlers for the order summary buttons.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Open_OnTime_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Open, BO.ScheduleStatus.OnTime);

    /// <summary>
    /// Click event handler for the "Open - In Risk" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Open_InRisk_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Open, BO.ScheduleStatus.InRisk);

    /// <summary>
    /// Click event handler for the "Open - Late" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Open_Late_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Open, BO.ScheduleStatus.Late);

    /// <summary>
    /// Click event handler for the "In Progress - On Time" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_InProg_OnTime_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.InProgress, BO.ScheduleStatus.OnTime);

    /// <summary>
    /// Click event handler for the "In Progress - In Risk" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_InProg_InRisk_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.InProgress, BO.ScheduleStatus.InRisk);

    /// <summary>
    /// Click event handler for the "In Progress - Late" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_InProg_Late_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.InProgress, BO.ScheduleStatus.Late);

    /// <summary>
    /// Click event handler for the "Delivered - On Time" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Deliv_OnTime_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Delivered, BO.ScheduleStatus.OnTime);

    /// <summary>
    /// Click event handler for the "Delivered - In Risk" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Deliv_InRisk_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Delivered, BO.ScheduleStatus.InRisk);

    /// <summary>
    /// Click event handler for the "Delivered - Late" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Deliv_Late_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Delivered, BO.ScheduleStatus.Late);

    /// <summary>
    /// Click event handler for the "Refused - On Time" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Refuse_OnTime_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.CostumerRefused, BO.ScheduleStatus.OnTime);

    /// <summary>
    /// Click event handler for the "Refused - In Risk" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Refuse_InRisk_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.CostumerRefused, BO.ScheduleStatus.InRisk);

    /// <summary>
    /// Click event handler for the "Refused - Late" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Refuse_Late_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.CostumerRefused, BO.ScheduleStatus.Late);

    /// <summary>
    /// Click event handler for the "Cancelled - On Time" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Cancel_OnTime_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Cancelled, BO.ScheduleStatus.OnTime);

    /// <summary>
    /// Click event handler for the "Cancelled - In Risk" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Cancel_InRisk_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Cancelled, BO.ScheduleStatus.InRisk);

    /// <summary>
    /// Click event handler for the "Cancelled - Late" button.
    /// </summary>
    /// <param name="sender">The source of the event, typically the Order Summary button</param>
    /// <param name="e">The event data associated with the button click</param>
    private void Btn_Cancel_Late_Click(object sender, RoutedEventArgs e) =>
        OpenFilteredList(BO.OrderStatus.Cancelled, BO.ScheduleStatus.Late);

    

}