using BlApi;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;
using DalApi;


/// <summary>
/// Holds all helper methods for logical operations 
/// concerning Orders within the Business Logic (BL) layer.
/// </summary>
internal static class OrderManager
{
    /// <summary>
    /// observer manager for order entities
    /// </summary>
    internal static ObserverManager Observers = new(); //stage 5 

    /// <summary>
    /// Provides access to the data store (DAL) operations using the Factory method.
    /// This is how the BL layer reads and writes data.
    /// </summary>
    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Calculates the current status of an order based on its associated deliveries 
    /// and the completion status of the latest delivery record.
    /// This method ensures the latest delivery is analyzed, addressing scenarios 
    /// where an order might have multiple delivery attempts (e.g., failed attempts).
    /// </summary>
    /// <param name="orderId">The unique identifier of the order.</param>
    /// <returns>The corresponding order status (BO.OrderStatus).</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order ID is not found in the data layer.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any other processing errors.</exception>
    internal static BO.OrderStatus GetOrderStatus(int orderId)
    {
        try
        {
            IEnumerable<DO.Delivery> allDeliveries;
            DO.Order doOrder;
            lock (AdminManager.BlMutex)
            {
                // 1. Check if the order exists in the data store; if not, throw an exception.
                doOrder = s_dal.Order.Read(orderId)
                ?? throw new BO.BlDoesNotExistException($"Order with ID={orderId} does Not exist");

                // 2. Retrieve ALL deliveries associated with the order.
                // Using s_dal.Delivery.Read(predicate) will only return an arbitrary single delivery.
                allDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId);
            }
            
            // If there are no deliveries associated with the order, it's considered Open.
            if (!allDeliveries.Any())
            {
                return BO.OrderStatus.Open;
            }

            // 3. Identify the LATEST delivery record (the one with the latest StartTime).
            DO.Delivery lastDelivery = (from delivery in allDeliveries
                                orderby delivery.DeliveryStartTime descending
                                select delivery)
                                            .First();
            // 4. Calculate the Order Status based on the Completion Status of the LATEST delivery.
            // Check if the delivery completion status is null (Delivery is still active/InProgress)
            if (lastDelivery.CompletionStatus == null)
            {
                // If the latest delivery is not closed, the order is currently being handled by a courier.
                return BO.OrderStatus.InProgress;
            }
            else
            {
                // The latest delivery has a completion status (it is closed).
                switch (lastDelivery.CompletionStatus)
                {
                    case DO.DeliveryCompletion.Provided:
                        // Delivery was provided successfully, order is closed.
                        return BO.OrderStatus.Delivered;

                    case DO.DeliveryCompletion.CustomerRefused:
                        // Customer refused the item, order is closed.
                        return BO.OrderStatus.CostumerRefused;

                    case DO.DeliveryCompletion.CancelledByCustomer:
                        // Delivery was cancelled (by customer or manager), order is closed.
                        return BO.OrderStatus.Cancelled;

                    case DO.DeliveryCompletion.Failed:
                    case DO.DeliveryCompletion.CustomerNotAvailable:
                        // These completions close the specific DELIVERY record, but the ORDER remains 
                        // open for a potential future delivery attempt by a different courier.
                        return BO.OrderStatus.Open;

                    default:
                        // Safety net for unhandled completion types, assume Open for retry.
                        return BO.OrderStatus.Open;
                }
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order with ID={orderId} does Not exist. {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error calculating order status. {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates the schedule status of an order (OnTime, InRisk, Late)
    /// based on the order data and its related deliveries.
    /// </summary>
    /// <param name="orderId">The ID of the order to evaluate.</param>
    /// <returns>The calculated schedule status.</returns>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown when the order with the given ID does not exist.
    /// <exception cref="DO.DalDoesNotExistException"> Thrown for reads order from  Dal .</exception>
    /// <exception cref="BO.BlProcessingException"> Thrown for any other processing errors.</exception>
    //internal static BO.ScheduleStatus GetOrderScheduleStatus(int orderId)
    //{
    //    try
    //    {
    //        // 1. Check if the order exists in the data store; if not, throw an exception.
    //        DO.Order doOrder = s_dal.Order.Read(orderId)
    //            ?? throw new BO.BlDoesNotExistException($"Order with ID={orderId} does Not exist");

    //        // 2. Retrieve ALL deliveries associated with the order.
    //        // Using s_dal.Delivery.Read(predicate) will only return an arbitrary single delivery.
    //        IEnumerable<DO.Delivery> allDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId);


    //        /// 3. Calculate how long the order has been open.
    //        TimeSpan totalTimeOpenPrder = (AdminManager.Now - doOrder.TimeOpenOrder);
    //        // 4. If the order has no deliveries, evaluate schedule status based only on open time.
    //        if (!allDeliveries.Any())
    //        {
    //            if (totalTimeOpenPrder < s_dal.Config.RiskRange)
    //                return BO.ScheduleStatus.OnTime;
    //            else if ((totalTimeOpenPrder >= s_dal.Config.RiskRange) && (totalTimeOpenPrder < s_dal.Config.MaximumDeliveryTimeRange))
    //                return BO.ScheduleStatus.InRisk;
    //            else if (totalTimeOpenPrder >= s_dal.Config.MaximumDeliveryTimeRange)
    //                return BO.ScheduleStatus.Late;
    //        }

    //        /// 5. Select the most recent delivery attempt based on start time.
    //        DO.Delivery lastDelivery = allDeliveries
    //          // Use OrderByDescending to sort by StartTime to get the most recent attempt.
    //          .OrderByDescending(d => d.DeliveryStartTime).First();
    //        // 6. If the most recent delivery has not been completed yet, compare open time to time thresholds.
    //        if (lastDelivery.DeliveryEndTime == null)
    //        {
    //            if (totalTimeOpenPrder < s_dal.Config.RiskRange)
    //                return BO.ScheduleStatus.OnTime;

    //            if (totalTimeOpenPrder < s_dal.Config.MaximumDeliveryTimeRange)
    //                return BO.ScheduleStatus.InRisk;

    //            return BO.ScheduleStatus.Late;
    //        }
    //        // 7. Delivery completed — evaluate whether it was finished within the allowed maximum time.
    //        else
    //        {
    //            if ((lastDelivery.DeliveryEndTime - doOrder.TimeOpenOrder) <= s_dal.Config.MaximumDeliveryTimeRange)
    //                return BO.ScheduleStatus.OnTime;
    //        }
    //        // 8. Delivery completed but exceeded the maximum allowed range → Late.
    //        return BO.ScheduleStatus.Late;
    //    }
    //    catch (DO.DalDoesNotExistException ex)
    //    {
    //        throw new BO.BlDoesNotExistException($"Order with ID={orderId} does Not exist. {ex.Message}");
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new BO.BlProcessingException($"Error calculating order schedule status. {ex.Message}");
    //    }
    //}

    internal static BO.ScheduleStatus GetOrderScheduleStatus(int orderId)
    {
        try
        {
            DO.Order doOrder;
            List<DO.Delivery> allDeliveries;
            BO.OrderStatus currentStatus;
            TimeSpan totalTimeOpenOrder;
            lock (AdminManager.BlMutex)
            {
                // 1. Check if the order exists in the data store; if not, throw an exception.
                doOrder = s_dal.Order.Read(orderId)
               ?? throw new BO.BlDoesNotExistException($"Order with ID={orderId} does Not exist");

                // 2. Retrieve ALL deliveries associated with the order.
                allDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();

                // 3. Calculate how long the order has been open (relative to current system time).
                totalTimeOpenOrder = (AdminManager.Now - doOrder.TimeOpenOrder);

                // 4. Determine current order status and handle Open / InProgress using current time
                currentStatus = GetOrderStatus(orderId);
            }
            if (currentStatus == BO.OrderStatus.Open || currentStatus == BO.OrderStatus.InProgress)
            {
                // For orders that are still active, evaluate against now
                if (totalTimeOpenOrder < s_dal.Config.RiskRange)
                    return BO.ScheduleStatus.OnTime;
                if (totalTimeOpenOrder < s_dal.Config.MaximumDeliveryTimeRange)
                    return BO.ScheduleStatus.InRisk;
                return BO.ScheduleStatus.Late;
            }

            // 5. For closed orders (Delivered / Cancelled / CustomerRefused) evaluate using the last delivery end-time if available.
            DO.Delivery? lastDelivery = allDeliveries
                .OrderByDescending(d => d.DeliveryStartTime)
                .FirstOrDefault();

            // If there is no last delivery or it doesn't have end time, fallback to evaluating by total open time
            if (lastDelivery == null || lastDelivery.DeliveryEndTime == null)
            {
                if (totalTimeOpenOrder < s_dal.Config.RiskRange)
                    return BO.ScheduleStatus.OnTime;
                if (totalTimeOpenOrder < s_dal.Config.MaximumDeliveryTimeRange)
                    return BO.ScheduleStatus.InRisk;
                return BO.ScheduleStatus.Late;
            }

            // 6. Closed & has end time -> check whether completed within maximum allowed time
            if ((lastDelivery.DeliveryEndTime.Value - doOrder.TimeOpenOrder) <= s_dal.Config.MaximumDeliveryTimeRange)
                return BO.ScheduleStatus.OnTime;

            return BO.ScheduleStatus.Late;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order with ID={orderId} does Not exist. {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error calculating order schedule status. {ex.Message}");
        }
    }

    /// <summary>
    /// Builds a summary table of order-counts for every combination of:
    /// OrderStatus × ScheduleStatus (5 × 3 = 15 values).
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the summary.</param>
    /// <returns>
    /// An integer array of size 15, where each cell represents the count of orders
    /// that match a specific combination of OrderStatus and ScheduleStatus.
    /// </returns>
    /// <exception cref="BO.BlDoesNotExistException"> Thrown when an unexpected status value is encountered.
    /// <exception cref = "BO.BlProcessingException" > Thrown for any other processing errors.
    /// </exception>
    internal static int[] GetOrderStatusSummaryHelper(int requesterId)
    {
        try
        {
            IEnumerable<dynamic> orderStatuses;
            List<DO.Order> allOrders;

            lock (AdminManager.BlMutex) //stage 7
            {
                /// 1. Retrieve all orders
                allOrders = s_dal.Order.ReadAll().ToList();

                /// 2. Build a list of statuses for each order
                orderStatuses = allOrders.Select(order => new
                {
                    Status = GetOrderStatus(order.Id),
                    Schedule = GetOrderScheduleStatus(order.Id)
                });
            }
            /// 3. Group by OrderStatus + ScheduleStatus
            var grouped = orderStatuses
                .GroupBy(x => new { x.Status, x.Schedule })
                .Select(g => new
                {
                    Status = g.Key.Status,
                    Schedule = g.Key.Schedule,
                    Count = g.Count()
                })
                .ToList();

            /// 4. Create a 15-cell result array
            int[] result = new int[15];

            /// Function to map (OrderStatus, ScheduleStatus) → array index
            int IndexOf(BO.OrderStatus os, BO.ScheduleStatus ss)
            {
                int orderIndex = os switch
                {
                    BO.OrderStatus.Open => 0,
                    BO.OrderStatus.InProgress => 1,
                    BO.OrderStatus.Delivered => 2,
                    BO.OrderStatus.CostumerRefused => 3,
                    BO.OrderStatus.Cancelled => 4,
                    _ => throw new BO.BlDoesNotExistException("Invalid OrderStatus.")
                };

                int scheduleIndex = ss switch
                {
                    BO.ScheduleStatus.OnTime => 0,
                    BO.ScheduleStatus.InRisk => 1,
                    BO.ScheduleStatus.Late => 2,
                    _ => throw new BO.BlDoesNotExistException("Invalid ScheduleStatus.")
                };

                return orderIndex * 3 + scheduleIndex;
            }

            /// 5. Fill the summary array according to grouped results
            foreach (var g in grouped)
            {
                int idx = IndexOf(g.Status, g.Schedule);
                result[idx] = g.Count;
            }

            return result;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error calculating order status summary. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error calculating order status summary. {ex.Message}");
        }
    }

    /// <summary>
    /// Reads all orders as a list of BO.OrderInList objects.
    /// Can apply optional filtering and sorting.
    /// </summary>
    /// <param name="requesterId">ID of the user requesting the list.</param>
    /// <param name="filterBy">Optional filter criteria.</param>
    /// <param name="filterValue">Value for filtering.</param>
    /// <param name="sortBy">Optional sorting criteria.</param>
    /// <returns>IEnumerable of BO.OrderInList.</returns>
    /// <exception cref="BO.BlDoesNotExistException"> Thrown for any non-existing order issues.
    /// <exception cref="BO.BlProcessingException"> Thrown for any other processing errors.
    /// <exception cref="BO.BlValidationException"> Thrown for any validation errors.
    internal static IEnumerable<BO.OrderInList> ReadAllOrderInListhelper(int requesterId, BO.OrderInListFilterBy? filterBy,
    object? filterValue, BO.OrderInListSortBy? sortBy)
    {
        try
        {
            IEnumerable<BO.OrderInList> boList;

            lock (AdminManager.BlMutex)
            {
                /// 1. Build the initial query with necessary calculations
                boList = (from order in s_dal.Order.ReadAll()

                              /// read all deliveries for the order once
                          let allDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == order.Id).ToList()
                          let lastDelivery = allDeliveries.OrderByDescending(d => d.DeliveryStartTime).FirstOrDefault()

                          /// calculate status  and ScheduleStatu once
                          let status = OrderManager.GetOrderStatus(order.Id)
                          let schedule = OrderManager.GetOrderScheduleStatus(order.Id)

                          /// build the BO.OrderInList object
                          select new BO.OrderInList
                          {
                              DeliveryId = lastDelivery?.Id,
                              OrderId = order.Id,
                              Type = (BO.OrderType)order.TypeOfTheOrder,
                              /// calculate air distance by calling the helper method
                              AirDistance = Helpers.Tools.AirDistanceKm(order.Latitude, order.Longitude,
                                                                        s_dal.Config.Latitude ?? 0.0, s_dal.Config.Longitude ?? 0.0),
                              OrderStatus = status,
                              ScheduleStatus = schedule,
                              RemainingTime = OrderManager.GetRemainingTime(order.Id),
                              ProcessingTime = OrderManager.GetProcessingTime(order.Id),
                              /// use the pre-calculated count (allDeliveries.Count)
                              TotalDeliveries = allDeliveries.Count
                          });
            }
        

            // ... continue with filtering and sorting ...
            if (filterBy != null && filterValue != null)
            boList = ApplyOrderInListFilter(boList, filterBy.Value, filterValue);

        boList = sortBy == null
            ? boList.OrderBy(o => o.OrderStatus)
            : ApplyOrderInListSort(boList, sortBy.Value);

        return boList; 
    
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error calaulation order status. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error in read all orders in list {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates the remaining time until the order exceeds its maximum allowed delivery time (deadline).
    /// </summary>
    /// <param name="orderId">The ID of the order.</param>
    /// <returns>The TimeSpan remaining until the deadline. Returns <see cref="TimeSpan.Zero"/> if the order is closed or the deadline has passed.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during calculation.</exception>
    internal static TimeSpan GetRemainingTime(int orderId)
    {

        try
        {
            DO.Order doOrder;
            BO.OrderStatus orderStatus;
            TimeSpan maxDeliveryRange;
            DateTime maxTime;
            lock (AdminManager.BlMutex)
            {
                // 1. Check order existence
                doOrder = s_dal.Order.Read(orderId)
                ?? throw new BO.BlDoesNotExistException($"Order with ID={orderId} does not exist.");

                // 2. Get order status
                orderStatus = GetOrderStatus(orderId);

                // 3. If the order is closed (Delivered, Refused, Cancelled) -> return 0
                if (orderStatus == BO.OrderStatus.Delivered || orderStatus == BO.OrderStatus.CostumerRefused || orderStatus == BO.OrderStatus.Cancelled)
                {
                    return TimeSpan.Zero;
                }

                // 4. Calculate maximum allowed delivery time (deadline)
                maxTime = doOrder.TimeOpenOrder + s_dal.Config.MaximumDeliveryTimeRange;
            }
            // 5. Calculate the time difference between the deadline and now
            TimeSpan remaining = maxTime - AdminManager.Now;

            // If the remaining time is negative (deadline passed), return zero.
            return remaining.TotalSeconds < 0 ? TimeSpan.Zero : remaining;
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error calculating remaining time for order ID={orderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates the total time spent processing a closed order (DeliveryEndTime - TimeOpenOrder).
    /// </summary>
    /// <param name="orderId">The ID of the order.</param>
    /// <returns>The processing time. Returns <see cref="TimeSpan.Zero"/> if the order is still open or in progress.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static TimeSpan GetProcessingTime(int orderId)
    {

        try
        {
            DO.Order doOrder;
            BO.OrderStatus status;
            List<DO.Delivery> deliveries;
            lock (AdminManager.BlMutex)
            {
                // 1. Check order existence
                doOrder = s_dal.Order.Read(orderId)
                ?? throw new BO.BlDoesNotExistException($"Order with ID={orderId} does not exist.");

                // 2. Get order status
                status = GetOrderStatus(orderId);

                // 3. If the order is still open -> return 0
                if (status == BO.OrderStatus.Open)
                    return TimeSpan.Zero;

                // 4. Read all deliveries for the order
                deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();
            }
            if (!deliveries.Any())
                return TimeSpan.Zero; // Safety check

            // 5. Get the last delivery (most recent start time)
            DO.Delivery lastDelivery = deliveries
                .OrderByDescending(d => d.DeliveryStartTime)
                .First();

            // 6. If the last delivery hasn't ended yet (still in progress) -> return 0
            if (lastDelivery.DeliveryEndTime == null)
                return TimeSpan.Zero;

            // 7. Processing time = Last Delivery End Time - Order Open Time
            return lastDelivery.DeliveryEndTime.Value - doOrder.TimeOpenOrder;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order with ID={orderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error calculating processing time for order ID={orderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Applies the specified filter criteria to a list of <see cref="BO.OrderInList"/> objects.
    /// </summary>
    /// <param name="list">The list to filter.</param>
    /// <param name="filterBy">The criteria field to filter by.</param>
    /// <param name="value">The filter value.</param>
    /// <returns>The filtered list.</returns>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during filtering.</exception>
    internal static IEnumerable<BO.OrderInList> ApplyOrderInListFilter(IEnumerable<BO.OrderInList> list, BO.OrderInListFilterBy filterBy, object value)
    {

        try
        {
            return filterBy switch
            {
                BO.OrderInListFilterBy.Type =>
                    list.Where(o => o.Type == (BO.OrderType)value),

                BO.OrderInListFilterBy.OrderStatus =>
                    list.Where(o => o.OrderStatus == (BO.OrderStatus)value),

                BO.OrderInListFilterBy.ScheduleStatus =>
                    list.Where(o => o.ScheduleStatus == (BO.ScheduleStatus)value),

                //BO.OrderInListFilterBy.AirDistance =>
                //    // Compare doubles with a small tolerance
                //    list.Where(o => Math.Abs(o.AirDistance - Convert.ToDouble(value)) < 0.0001),

                //BO.OrderInListFilterBy.RemainingTime =>
                //    list.Where(o =>
                //    {
                //        TimeSpan target = (TimeSpan)value;
                //        // Compare TimeSpans within a tolerance of 1 second
                //        return Math.Abs((o.RemainingTime - target).TotalSeconds) < 1;
                //    }),

                _ => list
            };
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error applying filter to OrderInList. {ex.Message}");
        }
    }

    /// <summary>
    /// Applies the specified sorting criteria to a list of <see cref="BO.OrderInList"/> objects.
    /// </summary>
    /// <param name="list">The list to sort.</param>
    /// <param name="sortBy">The field to sort by.</param>
    /// <returns>The sorted list.</returns>
    internal static IEnumerable<BO.OrderInList> ApplyOrderInListSort(IEnumerable<BO.OrderInList> list, BO.OrderInListSortBy sortBy)
    {
        return sortBy switch
        {
            //BO.OrderInListSortBy.DeliveryId =>
            //    list.OrderBy(o => o.DeliveryId),

            BO.OrderInListSortBy.OrderId =>
                list.OrderBy(o => o.OrderId),

            BO.OrderInListSortBy.Type =>
                list.OrderBy(o => o.Type),

            BO.OrderInListSortBy.AirDistance =>
                list.OrderBy(o => o.AirDistance),

            BO.OrderInListSortBy.OrderStatus =>
                list.OrderBy(o => o.OrderStatus),

            BO.OrderInListSortBy.ScheduleStatus =>
                list.OrderBy(o => o.ScheduleStatus),

            BO.OrderInListSortBy.RemainingTime =>
                list.OrderBy(o => o.RemainingTime),

            BO.OrderInListSortBy.ProcessingTime =>
                list.OrderBy(o => o.ProcessingTime),

            _ => list
        };
    }

    /// <summary>
    /// Retrieves a detailed <see cref="BO.Order"/> object by its ID, including calculated fields and delivery history.
    /// </summary>
    /// <param name="requesterId">The ID of the requester.</param>
    /// <param name="orderId">The ID of the order to read.</param>
    /// <returns>The detailed BO Order object.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order or a dependent entity does not exist.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    //internal static async Task<BO.Order> ReadOrderHelper(int requesterId, int orderId)
    //{

    //    try
    //    {
    //        DO.Order doOrder;
    //        List<DO.Delivery> doDeliveries;
    //        double? configLat, configLon;
    //        TimeSpan maxDeliveryRange;

    //        lock (AdminManager.BlMutex)
    //        {
    //            configLat = s_dal.Config.Latitude;
    //            configLon = s_dal.Config.Longitude;
    //            maxDeliveryRange = s_dal.Config.MaximumDeliveryTimeRange;

    //            doOrder = s_dal.Order.Read(orderId)
    //                ?? throw new BO.BlDoesNotExistException($"Order {orderId} does not exist.");

    //            doDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();
    //        }
    //        // Calculate air distance from the company's location
    //        double air = Helpers.Tools.AirDistanceKm(doOrder.Latitude, doOrder.Longitude, s_dal.Config.Latitude ?? 0.0, s_dal.Config.Longitude ?? 0.0);

    //        // Calculate maximum allowed time
    //        DateTime maxTime = doOrder.TimeOpenOrder + s_dal.Config.MaximumDeliveryTimeRange;
    //        DateTime expectedTime = await GetExpectedDeliveryTime(orderId);

    //        lock (AdminManager.BlMutex)
    //        {
    //            var boOrder = new BO.Order
    //            {
    //                OrderId = doOrder.Id,
    //                Type = (BO.OrderType)doOrder.TypeOfTheOrder,
    //                Description = doOrder.Description,
    //                AddressOfOrder = doOrder.Address,
    //                Latitude = doOrder.Latitude,
    //                Longitude = doOrder.Longitude,
    //                CustomerName = doOrder.CustomerName,
    //                CustomerPhone = doOrder.CustomerPhone,
    //                Volume = doOrder.Volume,
    //                WeightKg = doOrder.WeightKg,
    //                Fragile = doOrder.Fragile,
    //                RequiresCooling = doOrder.RequiresCooling,
    //                HazardousMaterials = doOrder.HazardousMaterials,
    //                TimeOpenOrder = doOrder.TimeOpenOrder,

    //                AirDistance = air,
    //                MaximumAllowedTime = maxTime,
    //                // Calculated properties using helper methods
    //                ExpectedDeliveryTime = expectedTime,
    //                OrderStatus = GetOrderStatus(orderId),
    //                ScheduleStatus = GetOrderScheduleStatus(orderId),
    //                RemainingTime = GetRemainingTime(orderId),
    //                // Map delivery list if deliveries exist
    //                DeliveryList = doDeliveries.Any() ? doDeliveries.Select(d => new BO.DeliveryPerOrderInList
    //                {
    //                    DeliveryId = d.Id,
    //                    CourierId = d.CourierId,
    //                    // Read courier name separately
    //                    CourierName = s_dal.Courier.Read(d.CourierId)?.Name ?? "",
    //                    ShippingType = (BO.Shipping)d.ShippingType,
    //                    TimeStartDelivery = d.DeliveryStartTime,
    //                    EndTypeDelivery = d.CompletionStatus is null ? null :
    //                   (BO.DeliveryCompletion?)d.CompletionStatus,
    //                    TimeEndDelivery = d.DeliveryEndTime
    //                }
    //            ).ToList()
    //            : null
    //            };

    //            return boOrder;
    //        }
    //    catch (DO.DalDoesNotExistException ex)
    //    {
    //        throw new BO.BlDoesNotExistException($"Order {orderId} does not exist. {ex.Message}");
    //    }
    //    catch (BO.BlDoesNotExistException)
    //    {
    //        throw;
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new BO.BlProcessingException($"Error reading order {orderId}. {ex.Message}");
    //    }
    //}
    internal static async Task<BO.Order> ReadOrderHelper(int requesterId, int orderId)
    {
        try
        {
            DO.Order doOrder;
            List<DO.Delivery> doDeliveries;
            double? configLat, configLon;
            TimeSpan maxDeliveryRange;

           
            lock (AdminManager.BlMutex)
            {
                configLat = s_dal.Config.Latitude;
                configLon = s_dal.Config.Longitude;
                maxDeliveryRange = s_dal.Config.MaximumDeliveryTimeRange;

                doOrder = s_dal.Order.Read(orderId)
                    ?? throw new BO.BlDoesNotExistException($"Order {orderId} does not exist.");

                
                doDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();
            }

            double air = Helpers.Tools.AirDistanceKm(doOrder.Latitude, doOrder.Longitude,
                                                     configLat ?? 0.0, configLon ?? 0.0);
            DateTime maxTime = doOrder.TimeOpenOrder + maxDeliveryRange;

            DateTime? expectedTime = await GetExpectedDeliveryTime(orderId);

            BO.Order boOrder;

            
            lock (AdminManager.BlMutex)
            {
                boOrder = new BO.Order
                {
                    OrderId = doOrder.Id,
                    Type = (BO.OrderType)doOrder.TypeOfTheOrder,
                    Description = doOrder.Description,
                    AddressOfOrder = doOrder.Address,
                    Latitude = doOrder.Latitude,
                    Longitude = doOrder.Longitude,
                    CustomerName = doOrder.CustomerName,
                    CustomerPhone = doOrder.CustomerPhone,
                    Volume = doOrder.Volume,
                    WeightKg = doOrder.WeightKg,
                    Fragile = doOrder.Fragile,
                    RequiresCooling = doOrder.RequiresCooling,
                    HazardousMaterials = doOrder.HazardousMaterials,
                    TimeOpenOrder = doOrder.TimeOpenOrder,

                    AirDistance = air,
                    MaximumAllowedTime = maxTime,
                    ExpectedDeliveryTime = expectedTime,

                    
                    OrderStatus = GetOrderStatus(orderId),
                    ScheduleStatus = GetOrderScheduleStatus(orderId),
                    RemainingTime = GetRemainingTime(orderId),

                    
                    DeliveryList = doDeliveries.Any() ? doDeliveries.Select(d => new BO.DeliveryPerOrderInList
                    {
                        DeliveryId = d.Id,
                        CourierId = d.CourierId,
                        CourierName = s_dal.Courier.Read(d.CourierId)?.Name ?? "",
                        ShippingType = (BO.Shipping)d.ShippingType,
                        TimeStartDelivery = d.DeliveryStartTime,
                        EndTypeDelivery = (BO.DeliveryCompletion?)d.CompletionStatus,
                        TimeEndDelivery = d.DeliveryEndTime
                    }).ToList() : null
                };
            } 

            return boOrder;
        } 
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order {orderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error reading order {orderId}. {ex.Message}");
        }
    }



    /// <summary>
    /// Calculates the estimated delivery completion time for an order that is currently in progress.
    /// </summary>
    /// <param name="orderId">The ID of the order.</param>
    /// <returns>The expected delivery completion time (<c>DeliveryStartTime + EstimatedTravelTime</c>).</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order or associated courier does not exist.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown if the order is not currently in an active delivery state.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static async Task<DateTime?> GetExpectedDeliveryTime(int orderId)
    {

        try
        {
            DO.Order doOrder;
            List<DO.Delivery> deliveries;
            DO.Delivery? currentDelivery;
            DO.Courier courier;

            lock (AdminManager.BlMutex)
            {
                // 1. Order data
                doOrder = s_dal.Order.Read(orderId)
                ?? throw new BO.BlDoesNotExistException($"Order {orderId} does not exist.");
               
                // 2. All deliveries for the order
                deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList();

                // 3. Find current active delivery (DeliveryEndTime == null)
                currentDelivery = deliveries
                 .Where(d => d.DeliveryEndTime == null)
                 .OrderByDescending(d => d.DeliveryStartTime)
                 .FirstOrDefault();

                // No active delivery -> cannot calculate expected time
                if (currentDelivery == null)
                    return null;

                // 4. Read courier data (needed for shipping type and speed)
                courier = s_dal.Courier.Read(currentDelivery.CourierId)
                    ?? throw new BO.BlDoesNotExistException(
                        $"Courier {currentDelivery.CourierId} does not exist.");
            }

            // 5. Calculate actual road distance based on shipping type
            double distanceKm = await Helpers.Tools.GetActualRoadDistanceKmAsync(doOrder.Latitude, doOrder.Longitude, courier.ShippingType);

            // 6. Courier speed based on shipping type
            double speed = Helpers.CourierManager.GetSpeedByShippingType(courier.ShippingType);

            // Calculate travel time using existing tool function
            TimeSpan travelTime = Tools.CalculateTravelTime(distanceKm, speed);

            // 7. Return expected delivery time
            return currentDelivery.DeliveryStartTime + travelTime;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order {orderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (BO.BlInvalidInputException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error calculating expected delivery time for Order {orderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Updates an existing order's editable fields (e.g., description, customer info, address).
    /// Recalculates coordinates if the address is changed.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the update.</param>
    /// <param name="updatedBoOrder">The BO object containing the updated data.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the order is closed or validation fails.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static async Task UpdateOrder(int requesterId, BO.Order updatedBoOrder)
    {

        try
        {
            DO.Order existingDoOrder;
            BO.OrderStatus currentStatus;

            lock (AdminManager.BlMutex)
            {
                // 2. Read the existing order from DAL
                existingDoOrder = s_dal.Order.Read(updatedBoOrder.OrderId)
                    ?? throw new BO.BlDoesNotExistException($"Order with ID={updatedBoOrder.OrderId} does not exist.");

                // 3. Business Status Check: Prevent updating closed orders (Delivered, Cancelled, etc.)
                currentStatus = OrderManager.GetOrderStatus(updatedBoOrder.OrderId);
            }

            if (currentStatus == BO.OrderStatus.Delivered ||
                currentStatus == BO.OrderStatus.CostumerRefused ||
                currentStatus == BO.OrderStatus.Cancelled)
            {
                throw new BO.BlInvalidDataException($"Cannot update a closed order (Status: {currentStatus}).");
            }

            // 4. Synchronous Input Validation
            ValidateOrderBasicFields(updatedBoOrder);

            // 5. Conditional Address Update and Coordinate Calculation
            // Preserve existing values by default
            double newLat = existingDoOrder.Latitude;
            double newLon = existingDoOrder.Longitude;

            if (updatedBoOrder.AddressOfOrder != existingDoOrder.Address)
            {
                // 5a. Address changed: Validate address and recalculate coordinates
                if (string.IsNullOrWhiteSpace(updatedBoOrder.AddressOfOrder))
                    throw new BO.BlInvalidInputException("Address cannot be empty.");

                // Calculate new coordinates
                (newLat, newLon) = await Tools.CalculatingCoordinatesByAddress(updatedBoOrder.AddressOfOrder);

                // Note: AirDistance is calculated in BL only for display (Read methods), not stored in DO.
            }
            int orderId = updatedBoOrder.OrderId;
            lock (AdminManager.BlMutex)
            {
                // 6. Mapping to DO (Creating a new DO object with changes)
                DO.Order orderToUpdate = new DO.Order // Use record constructor for copy (if DO.Order is a record) or create new object
                {
                    Id = existingDoOrder.Id,

                    // Fields updated by the admin
                    TypeOfTheOrder = (DO.OrderType)updatedBoOrder.Type,
                    Description = updatedBoOrder.Description,
                    CustomerName = updatedBoOrder.CustomerName,
                    CustomerPhone = updatedBoOrder.CustomerPhone,
                    Volume = updatedBoOrder.Volume,
                    WeightKg = updatedBoOrder.WeightKg,
                    Fragile = updatedBoOrder.Fragile,
                    RequiresCooling = updatedBoOrder.RequiresCooling,
                    HazardousMaterials = updatedBoOrder.HazardousMaterials,

                    // Geographic fields (updated only if address changed)
                    Address = updatedBoOrder.AddressOfOrder,
                    Latitude = newLat,
                    Longitude = newLon,

                    // Read-Only fields are preserved from the existing object
                    TimeOpenOrder = existingDoOrder.TimeOpenOrder
                };

                // 7. Save to DAL
                s_dal.Order.Update(orderToUpdate);
            }
            // 8. Notify observers about the update
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(orderId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order with ID={updatedBoOrder.OrderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error updating order ID={updatedBoOrder.OrderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Performs synchronous validation checks on core editable fields of an order.
    /// </summary>
    /// <param name="order">The BO Order object to validate.</param>
    /// <exception cref="BO.BlInvalidDataException">Thrown if any field fails validation.</exception>
    internal static void ValidateOrderBasicFields(BO.Order order)
    {

        // Check customer name
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            throw new BO.BlInvalidDataException("Customer name cannot be empty.");

        // Check volume
        if (order.Volume <= 0)
            throw new BO.BlInvalidDataException("Volume must be positive.");

        // Check weight
        if (order.WeightKg <= 0)
            throw new BO.BlInvalidDataException("Weight must be positive.");

        // Check order type (ENUM)
        if (!Enum.IsDefined(typeof(BO.OrderType), order.Type))
            throw new BO.BlInvalidDataException("Invalid order type.");

        // Check phone number using a generic tool
        if (string.IsNullOrWhiteSpace(order.CustomerPhone) || !Tools.IsValidPhone(order.CustomerPhone))
            throw new BO.BlInvalidDataException("Invalid customer phone number.");
    }

    /// <summary>
    /// Adds a new order to the system after validation and coordinate calculation.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the addition.</param>
    /// <param name="newBoOrder">The BO object representing the new order.</param>
    /// <exception cref="BO.BlInvalidDataException">Thrown if basic validation fails.</exception>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown if an order with the same ID already exists (unlikely for a new creation).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static async Task AddOrderHelper(int requesterId, BO.Order newBoOrder)
    {

        try
        {
            // 1. Basic input validation checks
            OrderManager.ValidateOrderBasicFields(newBoOrder);

            // 2. Address validation and coordinate calculation
            if (string.IsNullOrWhiteSpace(newBoOrder.AddressOfOrder))
                throw new BO.BlInvalidInputException("Address cannot be empty.");

            // Calculate coordinates based on address
            (double lat, double lon) = await Tools.CalculatingCoordinatesByAddress(newBoOrder.AddressOfOrder);

            // 3. Mapping to DO.Order
            DO.Order newDoOrder = new DO.Order
            {
                // ID is automatically generated in DAL, no assignment needed here
                TypeOfTheOrder = (DO.OrderType)newBoOrder.Type,
                Description = newBoOrder.Description,
                CustomerName = newBoOrder.CustomerName,
                CustomerPhone = newBoOrder.CustomerPhone,
                Volume = newBoOrder.Volume,
                WeightKg = newBoOrder.WeightKg,
                Fragile = newBoOrder.Fragile,
                RequiresCooling = newBoOrder.RequiresCooling,
                HazardousMaterials = newBoOrder.HazardousMaterials,
                Address = newBoOrder.AddressOfOrder,
                Latitude = lat,
                Longitude = lon,
                TimeOpenOrder = AdminManager.Now, // Order open time is the current system time
            };

            // 4. Save to DAL
            lock (AdminManager.BlMutex)
                s_dal.Order.Create(newDoOrder);
            // 5. Notify observers about the new order
            Observers.NotifyListUpdated();
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Order already exists. {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error adding new order. {ex.Message}");
        }
    }

    /// <summary>
    /// Marks an order as cancelled. If the order is Open, a dummy delivery is created.
    /// If the order is In Progress, the active delivery is closed with a 'Cancelled' status.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the cancellation.</param>
    /// <param name="orderId">The ID of the order to cancel.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown if the order is already closed/delivered.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static void CancelOrder(int requesterId, int orderId)
    {

        try
        {
            lock (AdminManager.BlMutex)
            {
                // 1. Read the order from DAL (check existence)
                DO.Order doOrder = s_dal.Order.Read(orderId)
                ?? throw new BO.BlDoesNotExistException($"Order {orderId} does not exist.");

                // 2. Get all deliveries for the order
                var deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId);

                // 3. Get order status
                BO.OrderStatus status = OrderManager.GetOrderStatus(orderId);

                // Check if cancellation is allowed
                if (status == BO.OrderStatus.Delivered || status == BO.OrderStatus.CostumerRefused || status == BO.OrderStatus.Cancelled)
                {
                    throw new BO.BlInvalidDataException("Cannot cancel an order that is already closed or delivered.");
                }

                DateTime now = AdminManager.Now;

                if (status == BO.OrderStatus.Open)
                {
                    // Open order -> Create a dummy delivery to mark cancellation
                    DO.Delivery dummyDelivery = new DO.Delivery
                    {
                        Id = orderId, // Used as a temporary value, the create will assign a new ID
                        OrderId = orderId,
                        CourierId = 0, // No courier involved
                        DeliveryStartTime = now,
                        DeliveryEndTime = now,
                        CompletionStatus = DO.DeliveryCompletion.CancelledByCustomer,
                        ShippingType = DO.Shipping.Car // Default shipping type
                    };
                    s_dal.Delivery.Create(dummyDelivery);
                    // Notify observers about the update
                    Observers.NotifyListUpdated();
                    Observers.NotifyItemUpdated(orderId);
                }
                else if (status == BO.OrderStatus.InProgress)
                {
                    DO.Delivery currentDelivery = deliveries
                        .Where(d => d.DeliveryEndTime == null)
                        .OrderByDescending(d => d.DeliveryStartTime)
                        .FirstOrDefault()
                            ?? throw new BO.BlDoesNotExistException("No active delivery found to cancel.");

                    // Creating a new copy using 'with' to update immutable fields
                    currentDelivery = currentDelivery with
                    {
                        DeliveryEndTime = now,
                        CompletionStatus = DO.DeliveryCompletion.CancelledByCustomer
                    };

                    s_dal.Delivery.Update(currentDelivery);
                } 
            }
                // Notify observers about the update
                Observers.NotifyListUpdated();
                Observers.NotifyItemUpdated(orderId);
            
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Order {orderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error cancelling order {orderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// delete order  is not allowed in the system.
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="orderId"></param>
    /// <exception cref="BO.BlInvalidDataException"></exception>
    internal static void DeleteOrderHelper(int requesterId, int orderId)
    {
        throw new BO.BlInvalidDataException("Deleting orders is not allowed in the system.");
    }

    /// <summary>
    /// Marks an active delivery as completed with the provided completion type.
    /// </summary>
    internal static void CompleteDelivery(int requesterId, int courierId, int deliveryId, BO.DeliveryCompletion completionType)
    {
        try
        {
            DO.Delivery? existingDelivery;
            lock (AdminManager.BlMutex)
            {
                // 1. Read delivery by id
                existingDelivery = s_dal.Delivery.Read(deliveryId);
                if (existingDelivery == null)
                    throw new BO.BlDoesNotExistException($"Delivery with ID {deliveryId} does not exist.");

                // 2. Validate courier authorization
                if (existingDelivery.CourierId != courierId)
                    throw new BO.BlInvalidDataException("Courier is not authorized to complete this delivery.");

                // 3. Ensure delivery is still open (not already finished)
                if (existingDelivery.DeliveryEndTime != null || existingDelivery.CompletionStatus != null)
                    throw new BO.BlInvalidDataException("Delivery has already been completed.");

                // 4. Map BO enum to DO enum and update the delivery
                var doCompletion = (DO.DeliveryCompletion)completionType;

                existingDelivery = existingDelivery with
                {
                    DeliveryEndTime = AdminManager.Now,
                    CompletionStatus = doCompletion
                };

                // 5. Persist
                s_dal.Delivery.Update(existingDelivery);
            }
            // 6. Notify observers (order id is the relevant item for list/update)
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(existingDelivery.OrderId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Delivery with ID {deliveryId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error completing delivery ID {deliveryId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Assigns an Open order to a courier by creating a new delivery record.
    /// </summary>
    /// <param name="requesterId">The ID of the requester.</param>
    /// <param name="courierId">The ID of the courier who is taking the order.</param>
    /// <param name="orderId">The ID of the order to be processed.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier or order does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the order is not in an Open status.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    //internal static void SelectOrderForProcessing(int requesterId, int courierId, int orderId)
    //{

    //    try
    //    {
    //        // 1. Read courier data: needed to get the courier's ShippingType
    //        var courier = s_dal.Courier.Read(courierId)
    //            ?? throw new BO.BlDoesNotExistException($"Courier {courierId} does not exist.");

    //        var order = s_dal.Order.Read(orderId)
    //            ?? throw new BO.BlDoesNotExistException($"Order {orderId} does not exist.");

    //        // 2. Check order validity: use the accurate GetOrderStatus
    //        BO.OrderStatus status = OrderManager.GetOrderStatus(orderId);
    //        if (status != BO.OrderStatus.Open)
    //        {
    //            throw new BO.BlInvalidDataException($"Cannot select order {orderId}. Current status is: {status}. Only Open orders can be selected.");
    //        }

    //        if (courier.IsActive == false)
    //        {
    //            throw new BO.BlInvalidDataException($"Cannot select order {orderId}. Courier {courierId} is not active.");
    //        }

    //        if (courier.MaxDistance < Helpers.Tools.AirDistanceKm(order.Latitude, order.Longitude, s_dal.Config.Latitude ?? 0.0, s_dal.Config.Longitude ?? 0.0))
    //        {
    //            throw new BO.BlInvalidDataException($"Cannot select order {orderId}. Courier {courierId} cannot reach the order location.");
    //        }

    //        // 3. Create a new delivery record
    //        var newDelivery = new DO.Delivery
    //        {
    //            OrderId = orderId,
    //            CourierId = courierId,
    //            // Use the courier's shipping type
    //            ShippingType = courier.ShippingType,
    //            DeliveryStartTime = AdminManager.Now,
    //            DeliveryEndTime = null,
    //            CompletionStatus = null,
    //        };

    //        // 4. Add the new delivery
    //        s_dal.Delivery.Create(newDelivery);
    //        // 5. Notify observers about the update
    //        Observers.NotifyListUpdated();
    //        Observers.NotifyItemUpdated(orderId);
    //    }
    //    catch (DO.DalDoesNotExistException ex)
    //    {
    //        throw new BO.BlDoesNotExistException($"Error selecting order {orderId} for processing. {ex.Message}");
    //    }
    //    catch (BO.BlDoesNotExistException)
    //    {
    //        throw;
    //    }
    //    catch (BO.BlInvalidDataException)
    //    {
    //        throw;
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new BO.BlProcessingException($"Error selecting order {orderId} for processing. {ex.Message}");
    //    }
    //}

    /// <summary>
    /// Assigns an Open order to a courier by creating a new delivery record.
    /// Calculates and stores the actual road distance based on courier's shipping type.
    /// </summary>
    /// <param name="requesterId">The ID of the requester.</param>
    /// <param name="courierId">The ID of the courier who is taking the order.</param>
    /// <param name="orderId">The ID of the order to be processed.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier or order does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the order is not in an Open status.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static async Task SelectOrderForProcessing(int requesterId, int courierId, int orderId)
    {
        try
        {
            DO.Courier courier;
            DO.Order order;
            double airDistance;
            lock (AdminManager.BlMutex)
            {
                // 1. Read courier data: needed to get the courier's ShippingType
                courier = s_dal.Courier.Read(courierId)
               ?? throw new BO.BlDoesNotExistException($"Courier {courierId} does not exist.");

                // 2. Read order data
                order = s_dal.Order.Read(orderId)
                   ?? throw new BO.BlDoesNotExistException($"Order {orderId} does not exist.");

                // 3. Check courier is active
                if (!courier.IsActive)
                    throw new BO.BlInvalidDataException($"Cannot select order {orderId}. Courier {courierId} is not active.");

                // 4. Check order status is Open (not delivered, not in progress)
                BO.OrderStatus status = GetOrderStatus(orderId);
                if (status != BO.OrderStatus.Open)
                    throw new BO.BlInvalidDataException($"Cannot select order {orderId}. Current status is: {status}. Only Open orders can be selected.");

                // 5. Check air distance is within courier's max range
                double compLat = s_dal.Config.Latitude ?? 0.0;
                double compLon = s_dal.Config.Longitude ?? 0.0;
                airDistance = Tools.AirDistanceKm(compLat, compLon, order.Latitude, order.Longitude);

                if (airDistance > (courier.MaxDistance ?? double.MaxValue))
                    throw new BO.BlInvalidDataException($"Cannot select order {orderId}. Distance {airDistance:F2} km exceeds courier's max distance {courier.MaxDistance} km.");
            }

            // 6. Calculate actual road distance based on courier's shipping type
            double? actualDistance = null;
            try
            {
                actualDistance = await Tools.GetActualRoadDistanceKmAsync(
                    order.Latitude,
                    order.Longitude,
                    courier.ShippingType);
            }
            catch
            {
                // If geo-service fails, keep actualDistance as null
                // The delivery can still proceed with air distance as fallback
                actualDistance = null;
            }
            lock (AdminManager.BlMutex) //
            {
                // 7. Create new delivery record with actual distance
                var newDelivery = new DO.Delivery
                {
                    OrderId = orderId,
                    CourierId = courierId,
                    ShippingType = courier.ShippingType,
                    DeliveryStartTime = AdminManager.Now,  // Current system time
                    ActualDistance = actualDistance,        // Calculated road distance
                    DeliveryEndTime = null,                 // Not finished yet
                    CompletionStatus = null                 // Not completed yet
                };

                // 8. Add the new delivery to DAL
                s_dal.Delivery.Create(newDelivery);

                // 8.1 Read the order again to modify it
                var orderToUpdate = s_dal.Order.Read(orderId);
                if (orderToUpdate != null)
                {
                    // orderToUpdate.Status
                    s_dal.Order.Update(orderToUpdate);
                }

            }
            // Notify observers about the update
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(orderId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error selecting order {orderId} for processing. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error selecting order {orderId} for processing. {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves a list of all closed deliveries for a specific courier, applying filtering and sorting.
    /// OPTIMIZED: Uses pre-calculated ActualDistance from delivery record instead of API calls.
    /// </summary>
    internal static IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveriesHistory(
        int courierId, 
        BO.OrderType? filterByOrderType, 
        BO.ClosedDeliverySortBy? sortOption)
    {
        try
        {
            List<DO.Delivery> allDeliveries;
            Dictionary<int, DO.Order> ordersDict;
            lock (AdminManager.BlMutex)
            {
                // 1. Read all closed deliveries for the courier - materialize immediately
                allDeliveries = s_dal.Delivery.ReadAll(d =>
                d.CourierId == courierId &&
                d.CompletionStatus != null
            ).ToList();

                if (!allDeliveries.Any())
                    return Enumerable.Empty<BO.ClosedDeliveryInList>();

                // 2. Batch-load all related orders in ONE query (avoid N+1)
                var orderIds = allDeliveries.Select(d => d.OrderId).Distinct().ToList();
                ordersDict = s_dal.Order.ReadAll(o => orderIds.Contains(o.Id))
                   .ToDictionary(o => o.Id);
            }
            // 3. Map to BO using pre-stored ActualDistance (NO API calls!)
            var list = allDeliveries.Select(d =>
            {
                if (!ordersDict.TryGetValue(d.OrderId, out var order))
                    throw new BO.BlDoesNotExistException($"Order with ID={d.OrderId} does not exist.");

                return new BO.ClosedDeliveryInList
                {
                    DeliveryId = d.Id,
                    OrderId = d.OrderId,
                    TypeOfOrder = (BO.OrderType)order.TypeOfTheOrder,
                    AddressOfOrder = order.Address,
                    DeliveryType = (BO.Shipping)d.ShippingType,
                    RealDistance = d.ActualDistance,  // ✅ Use stored value - NO API call!
                    TotalTime = d.DeliveryEndTime!.Value - d.DeliveryStartTime,
                    DeliveryEndType = (BO.DeliveryCompletion)d.CompletionStatus!
                };
            }).ToList();  // Materialize before filtering

            // 4. Filter by order type (on in-memory list)
            if (filterByOrderType != null)
                list = list.Where(x => x.TypeOfOrder == filterByOrderType).ToList();

            // 5. Apply Sorting
            IEnumerable<BO.ClosedDeliveryInList> sorted = sortOption switch
            {
                null => list.OrderBy(x => x.DeliveryEndType),
                BO.ClosedDeliverySortBy.OrderId => list.OrderBy(x => x.OrderId),
                BO.ClosedDeliverySortBy.TypeOfOrder => list.OrderBy(x => x.TypeOfOrder),
                BO.ClosedDeliverySortBy.DeliveryType => list.OrderBy(x => x.DeliveryType),
                BO.ClosedDeliverySortBy.RealDistance => list.OrderBy(x => x.RealDistance),
                BO.ClosedDeliverySortBy.TotalTime => list.OrderBy(x => x.TotalTime),
                BO.ClosedDeliverySortBy.DeliveryEndType => list.OrderBy(x => x.DeliveryEndType),
                _ => list
            };

            return sorted.ToList();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error retrieving closed deliveries history. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error retrieving closed deliveries history. {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves a list of all suitable open orders for a specific courier, applying checks for distance, type, filtering, and sorting.
    /// OPTIMIZED VERSION - Same logic, better performance by batching DB calls and skipping slow external API calls.
    /// </summary>
    /// <param name="courierId">The ID of the courier.</param>
    /// <param name="filterByOrderType">Optional filter by order type. If null, returns all open orders.</param>
    /// <param name="sortOption">Optional sorting criteria. If null, sorts by ScheduleStatus.</param>
    /// <returns>An enumerable collection of open order summaries suitable for the courier.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier does not exist.</exception>
    /// <exception cref="BO.BlInvalidInputException">Thrown if the courier is not active.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors.</exception>
    internal static IEnumerable<BO.OpenOrderInList> GetOpenOrdersInList(int courierId, BO.OrderType? filterByOrderType, BO.OpenOrderSortBy? sortOption)
    {
        try
        {
            DO.Courier courier;
            double compLat, compLon;
            TimeSpan riskRange, maxDeliveryRange;
            List<DO.Order> allOrders;
            List<DO.Delivery> allDeliveries;
            DateTime now = AdminManager.Now;
            double maxDistance;

            lock (AdminManager.BlMutex)
            {
                // 0. Read courier data and configuration
                courier = s_dal.Courier.Read(courierId)
               ?? throw new BO.BlDoesNotExistException($"Courier with ID={courierId} does not exist.");

                 maxDistance = courier.MaxDistance ?? double.MaxValue;
                compLat = s_dal.Config.Latitude ?? 0.0;
                compLon = s_dal.Config.Longitude ?? 0.0;

                // Read config values ONCE
                riskRange = s_dal.Config.RiskRange;
                maxDeliveryRange = s_dal.Config.MaximumDeliveryTimeRange;
                now = AdminManager.Now;

                // 1. Read all orders and deliveries in ONE batch
                allOrders = s_dal.Order.ReadAll().ToList();
                allDeliveries = s_dal.Delivery.ReadAll().ToList();
            }
                if (!courier.IsActive)
                throw new BO.BlInvalidInputException($"Courier with ID={courierId} is not active.");

            // 2. Group deliveries by OrderId for O(1) lookup
            var deliveriesByOrder = allDeliveries
                .GroupBy(d => d.OrderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 3. Build candidates list
            var candidates = new List<(
                DO.Order Order,
                double Air,
                BO.ScheduleStatus Schedule,
                TimeSpan Remaining,
                DateTime MaxAllowed )>();

            foreach (var order in allOrders)
            {
                // Get deliveries for this order from cache
                deliveriesByOrder.TryGetValue(order.Id, out var orderDeliveries);
                orderDeliveries ??= new List<DO.Delivery>();

                // Calculate status inline
                var status = CalculateOrderStatusFromDeliveries(orderDeliveries);

                // Only open orders
                if (status != BO.OrderStatus.Open)
                    continue;

                // Calculate air distance
                double airDistance = Tools.AirDistanceKm(compLat, compLon, order.Latitude, order.Longitude);

                // Check max distance
                if (airDistance > maxDistance)
                    continue;

                // Apply type filter early
                if (filterByOrderType.HasValue && (BO.OrderType)order.TypeOfTheOrder != filterByOrderType.Value)
                    continue;

                // Calculate schedule status inline
                TimeSpan totalTimeOpen = now - order.TimeOpenOrder;
                BO.ScheduleStatus schedule;
                if (totalTimeOpen < riskRange)
                    schedule = BO.ScheduleStatus.OnTime;
                else if (totalTimeOpen < maxDeliveryRange)
                    schedule = BO.ScheduleStatus.InRisk;
                else
                    schedule = BO.ScheduleStatus.Late;

                // Calculate remaining time inline
                DateTime maximumAllowedTime = order.TimeOpenOrder + maxDeliveryRange;
                TimeSpan remaining = maximumAllowedTime - now;
                if (remaining.TotalSeconds < 0)
                    remaining = TimeSpan.Zero;

                candidates.Add((order, airDistance, schedule, remaining, maximumAllowedTime));
            }

            // 4. Apply Sorting
            IEnumerable<(DO.Order Order, double Air, BO.ScheduleStatus Schedule, TimeSpan Remaining, DateTime MaxAllowed)> sorted = sortOption switch
            {
                null => candidates.OrderBy(x => x.Schedule),
                BO.OpenOrderSortBy.AirDistance => candidates.OrderBy(x => x.Air),
                BO.OpenOrderSortBy.TypeOfOrder => candidates.OrderBy(x => x.Order.TypeOfTheOrder),
                BO.OpenOrderSortBy.ScheduleStatus => candidates.OrderBy(x => x.Schedule),
                BO.OpenOrderSortBy.OrderId => candidates.OrderBy(x => x.Order.Id),
                BO.OpenOrderSortBy.Volume => candidates.OrderBy(x => x.Order.Volume),
                BO.OpenOrderSortBy.WeightKg => candidates.OrderBy(x => x.Order.WeightKg),
                BO.OpenOrderSortBy.MaximumAllowedTime => candidates.OrderBy(x => x.MaxAllowed),
                BO.OpenOrderSortBy.Fragile => candidates.OrderBy(x => x.Order.Fragile),
                BO.OpenOrderSortBy.RequiresCooling => candidates.OrderBy(x => x.Order.RequiresCooling),
                BO.OpenOrderSortBy.HazardousMaterials => candidates.OrderBy(x => x.Order.HazardousMaterials),     
                _ => candidates.OrderBy(x => x.Schedule)
            };

            // 5. Map to BO.OpenOrderInList
            return sorted.Select(x => new BO.OpenOrderInList
            {
                OrderId = x.Order.Id,
                TypeOfOrder = (BO.OrderType)x.Order.TypeOfTheOrder,
                AddressOfOrder = x.Order.Address,

                AirDistance = x.Air,
                RealDistance = null,        // Skip slow API call - can be calculated on demand
                EstimatedRealTime = null,   // Skip slow API call - can be calculated on demand

                ScheduleStatus = x.Schedule,
                RemainingTime = x.Remaining,
                MaximumAllowedTime = x.MaxAllowed,

                Volume = x.Order.Volume,
                WeightKg = x.Order.WeightKg,
                Fragile = x.Order.Fragile,
                RequiresCooling = x.Order.RequiresCooling,
                HazardousMaterials = x.Order.HazardousMaterials,

                CourierId = null
            }).ToList();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error retrieving open orders for courier ID={courierId}. {ex.Message}");
        }
        catch (BO.BlInvalidInputException)
        {
            throw;
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error retrieving open orders for courier ID={courierId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Helper method: Calculates order status from a list of deliveries without DB calls.
    /// Replicates the exact logic of GetOrderStatus but works on pre-loaded data.
    /// </summary>
    private static BO.OrderStatus CalculateOrderStatusFromDeliveries(List<DO.Delivery> deliveries)
    {
        if (!deliveries.Any())
            return BO.OrderStatus.Open;

        var lastDelivery = deliveries
            .OrderByDescending(d => d.DeliveryStartTime)
            .First();

        if (lastDelivery.CompletionStatus == null)
            return BO.OrderStatus.InProgress;

        return lastDelivery.CompletionStatus switch
        {
            DO.DeliveryCompletion.Provided => BO.OrderStatus.Delivered,
            DO.DeliveryCompletion.CustomerRefused => BO.OrderStatus.CostumerRefused,
            DO.DeliveryCompletion.CancelledByCustomer => BO.OrderStatus.Cancelled,
            DO.DeliveryCompletion.Failed => BO.OrderStatus.Open,
            DO.DeliveryCompletion.CustomerNotAvailable => BO.OrderStatus.Open,
            _ => BO.OrderStatus.Open
        };
    }
}

