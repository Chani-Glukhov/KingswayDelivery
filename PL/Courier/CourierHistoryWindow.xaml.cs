using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PL.Helpers;

namespace PL.Courier
{
    /// <summary>
    /// Window that shows delivery history for one courier.
    /// This is a read-only window.
    /// </summary>
    public partial class CourierHistoryWindow : Window
    {
        /// <summary>
        /// Access to Business Logic layer.
        /// </summary>
        static readonly IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// ID of the courier.
        /// </summary>
        private readonly int _requesterId;

        #region Dependency Properties

        /// <summary>
        /// List of closed deliveries.
        /// </summary>
        public IEnumerable<BO.ClosedDeliveryInList> Deliveries
        {
            get => (IEnumerable<BO.ClosedDeliveryInList>)GetValue(DeliveriesProperty);
            set => SetValue(DeliveriesProperty, value);
        }

        public static readonly DependencyProperty DeliveriesProperty =
            DependencyProperty.Register(
                nameof(Deliveries),
                typeof(IEnumerable<BO.ClosedDeliveryInList>),
                typeof(CourierHistoryWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Order type filter.
        /// </summary>
        public BO.OrderType? FilterByOrderType
        {
            get => (BO.OrderType?)GetValue(FilterByOrderTypeProperty);
            set => SetValue(FilterByOrderTypeProperty, value);
        }

        public static readonly DependencyProperty FilterByOrderTypeProperty =
            DependencyProperty.Register(
                nameof(FilterByOrderType),
                typeof(BO.OrderType?),
                typeof(CourierHistoryWindow),
                new PropertyMetadata(null, OnFilterOrSortChanged));

        /// <summary>
        /// Sort option.
        /// </summary>
        public BO.ClosedDeliverySortBy? SortBy
        {
            get => (BO.ClosedDeliverySortBy?)GetValue(SortByProperty);
            set => SetValue(SortByProperty, value);
        }

        public static readonly DependencyProperty SortByProperty =
            DependencyProperty.Register(
                nameof(SortBy),
                typeof(BO.ClosedDeliverySortBy?),
                typeof(CourierHistoryWindow),
                new PropertyMetadata(null, OnFilterOrSortChanged));

        /// <summary>
        /// Total deliveries count.
        /// </summary>
        public int TotalDeliveries
        {
            get => (int)GetValue(TotalDeliveriesProperty);
            set => SetValue(TotalDeliveriesProperty, value);
        }

        public static readonly DependencyProperty TotalDeliveriesProperty =
            DependencyProperty.Register(
                nameof(TotalDeliveries),
                typeof(int),
                typeof(CourierHistoryWindow),
                new PropertyMetadata(0));

        /// <summary>
        /// Count of provided deliveries.
        /// </summary>
        public int ProvidedCount
        {
            get => (int)GetValue(ProvidedCountProperty);
            set => SetValue(ProvidedCountProperty, value);
        }

        public static readonly DependencyProperty ProvidedCountProperty =
            DependencyProperty.Register(
                nameof(ProvidedCount),
                typeof(int),
                typeof(CourierHistoryWindow),
                new PropertyMetadata(0));

        /// <summary>
        /// Success rate in percent.
        /// </summary>
        public double SuccessRate
        {
            get => (double)GetValue(SuccessRateProperty);
            set => SetValue(SuccessRateProperty, value);
        }

        public static readonly DependencyProperty SuccessRateProperty =
            DependencyProperty.Register(
                nameof(SuccessRate),
                typeof(double),
                typeof(CourierHistoryWindow),
                new PropertyMetadata(0.0));

        /// <summary>
        /// Observer mutex to prevent concurrent delivery list updates.D
        /// </summary>
        private readonly ObserverMutex _deliveryMutex = new();

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor (design-time support).
        /// </summary>
        public CourierHistoryWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor with courier ID.
        /// </summary>
        public CourierHistoryWindow(int requesterId)
        {
            InitializeComponent();
            _requesterId = requesterId;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Called when filter or sort changes.
        /// </summary>
        private static void OnFilterOrSortChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var window = (CourierHistoryWindow)d;
            window.LoadDeliveries();
        }

        /// <summary>
        /// Loads deliveries and calculates statistics.
        /// </summary>
        private void LoadDeliveries()
        {
            try
            {
                var closed = s_bl.Order.ReadClosedDeliveries(
                    _requesterId,
                    _requesterId,
                    FilterByOrderType,
                    SortBy);

                Deliveries = closed?.ToList() ?? new List<BO.ClosedDeliveryInList>();

                var list = Deliveries.ToList();
                TotalDeliveries = list.Count;
                ProvidedCount = list.Count(d => d.DeliveryEndType == BO.DeliveryCompletion.Provided);
                SuccessRate = TotalDeliveries > 0
                    ? (double)ProvidedCount / TotalDeliveries * 100
                    : 0;
            }
            catch (Exception ex)
            {
                HandleError(ex, "loading delivery history");
            }
        }

        /// <summary>
        /// Observer callback.
        /// </summary>
        private void DeliveryListObserver()
        {
            // If a load is already in progress, or a restart is required, exit.
            if (_deliveryMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            // Otherwise, proceed to load deliveries on the UI thread.
            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    // Load the deliveries.
                    LoadDeliveries();
                }
                catch (Exception ex)
                {
                    HandleError(ex, "updating delivery list via observer");
                }
                finally
                {
                    // Release the mutex and check if a restart is needed.
                    if (await _deliveryMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        DeliveryListObserver();
                    }
                }
            });
        }

        /// <summary>
        /// Central error handler.
        /// </summary>
        private void HandleError(Exception ex, string actionName)
        {
            string message = ex switch
            {
                BO.BlUnauthorizedAccessException =>
                    "You do not have permission to view this delivery history.",
                BO.BlUserNotFoundException =>
                    "The user was not found.",
                BO.BlDoesNotExistException =>
                    $"The courier was not found.{ex.Message}",

                BO.BlProcessingException =>
                    $"A system error occurred while loading data.{ex.Message}",

                _ =>
                    "An unexpected error occurred."
            };


            MessageBox.Show(
                message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            if (ex is BO.BlUnauthorizedAccessException or BO.BlDoesNotExistException)
                Close();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Window loaded event.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Order.AddObserver(DeliveryListObserver);
                LoadDeliveries();
            }
            catch (Exception ex)
            {
                HandleError(ex, "initializing window");
            }
        }

        /// <summary>
        /// Window closed event.
        /// </summary>
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            try { s_bl.Order.RemoveObserver(DeliveryListObserver); } catch { }

            var courierUserWin = Application.Current.Windows.OfType<CourierUserWindow>().FirstOrDefault();
            if (courierUserWin != null)
            {
                courierUserWin.Activate();
                courierUserWin.Focus();
            }

            base.OnClosing(e);
        }

        /// <summary>
        /// Reset filters button.
        /// </summary>
        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            FilterByOrderType = null;
            SortBy = null;
        }

        /// <summary>
        /// Close window button.
        /// </summary>
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// DataGrid selection changed.
        /// </summary>
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            
        }
        #endregion
    }
}
