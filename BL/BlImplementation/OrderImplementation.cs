using BlApi;
using Helpers;
using System.Threading.Tasks;

namespace BlImplementation;

/// <summary>
/// Implementation of the <see cref="IOrder"/> interface, providing business logic
/// for managing order lifecycle, reading, filtering, and courier actions.
/// </summary>
internal class OrderImplementation : IOrder
{
    /// <summary>
    /// Adds an observer to the order observer manager.
    /// </summary>
    /// <param name="listObserver"></param>
    public void AddObserver(Action listObserver) =>
        OrderManager.Observers.AddListObserver(listObserver); //stage 5

    /// <summary>
    /// Adds an observer for a specific courier identified by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="observer"></param>
    public void AddObserver(int id, Action observer) =>
        OrderManager.Observers.AddObserver(id, observer); //stage 5

    /// <summary>
    /// Removes an observer from the order observer manager.
    /// </summary>
    /// <param name="listObserver"></param>
    public void RemoveObserver(Action listObserver) =>
        OrderManager.Observers.RemoveListObserver(listObserver); //stage 5

    /// <summary>
    /// Removes an observer for a specific courier identified by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="observer"></param>
    public void RemoveObserver(int id, Action observer) =>
        OrderManager.Observers.RemoveObserver(id, observer); //stage 5

    /// <summary>
    /// Cancels an existing order.
    /// Only the manager is allowed to cancel orders.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the cancellation (must be a Manager).</param>
    /// <param name="orderId">The ID of the order to be cancelled.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist or if the DAL throws a related error.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the order is in a state that prevents cancellation.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public void CancelOrder(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
           

            // 1. Authorization check: Verify that only a Manager can cancel an order.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager can cancel orders.");

            // 2. Delegation: Pass the request to the OrderManager for processing.
            Helpers.OrderManager.CancelOrder(requesterId, orderId);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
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
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error cancelling order {orderId}. {ex.Message}");
        }

    }

    /// <summary>
    /// Creates a new order in the system.
    /// Only the manager can create orders.
    /// </summary>
    /// <param name="requesterId">The ID of the user creating the order (must be a Manager).</param>
    /// <param name="order">The <see cref="BO.Order"/> object containing the details of the order to be created.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the provided order data is invalid.</exception>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown if an order with the same details already exists in the system.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public async Task CreateOrder(int requesterId, BO.Order order)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Authorization check: Verify that only a Manager can create an order.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager can create orders.");

            // 2. Delegation: Pass the order creation request to the OrderManager.
            await Helpers.OrderManager.AddOrderHelper(requesterId, order);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            // Wrap DAL exception for existing entity.
            throw new BO.BlAlreadyExistsException($"Order already exists. {ex.Message}");
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error adding new order. {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes an order.
    /// The system typically does not allow hard deletion, so this operation often results in a functional exception.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the deletion (must be a Manager).</param>
    /// <param name="orderId">The ID of the order to be deleted.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if deletion is disallowed due to the order's state (e.g., already shipped).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public void DeleteOrder(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Authorization check: Verify that only a Manager can attempt to delete an order.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager can attempt to delete orders.");

            // 2. Delegation: Pass the deletion request to the OrderManager.
            Helpers.OrderManager.DeleteOrderHelper(requesterId, orderId);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (BO.BlInvalidDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error deleting order {orderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Returns a summary of all orders grouped by status and schedule status.
    /// Only the manager can access this information.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the summary (must be a Manager).</param>
    /// <returns>An array of integers representing the count of orders for each status.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if there is an error calculating the summary from the DAL.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public int[] GetOrderStatusSummary(int requesterId)
    {
        try
        {
            // 1. Authorization check: Verify that only a Manager can view the status summary.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager can access the order status summary.");

            // 2. Delegation: Retrieve the summary from the OrderManager.
            return Helpers.OrderManager.GetOrderStatusSummaryHelper(requesterId);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception.
            throw new BO.BlDoesNotExistException($"Error calculating order status summary. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error retrieving order status summary. {ex.Message}");
        }
    }

    /// <summary>
    /// Marks an order's delivery as completed by the courier.
    /// Only the courier assigned to the delivery can complete it.
    /// </summary>
    /// <param name="requesterId">The ID of the user performing the action (must be a Courier).</param>
    /// <param name="courierId">The ID of the courier expected to complete the delivery.</param>
    /// <param name="deliveryId">The ID of the delivery (or order) to be completed.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Courier or is not the assigned courier.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the delivery does not exist.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public void OrderProcessingCompletion(int requesterId, int courierId, int deliveryId, BO.DeliveryCompletion completionType)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Authorization check: Verify that the requester is a Courier.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Courier)
                throw new BO.BlUnauthorizedAccessException("Only a courier can complete a delivery.");

            // 2. Authorization check: Verify that the requester is the correct courier assigned to the delivery.
            if (requesterId != courierId)
                throw new BO.BlUnauthorizedAccessException("A courier can only complete deliveries assigned to them.");

            Helpers.OrderManager.CompleteDelivery(requesterId, courierId, deliveryId, completionType);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
            throw new BO.BlDoesNotExistException($"Delivery with ID {deliveryId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error completing delivery {deliveryId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Returns a list of all orders in list format, with optional filtering and sorting.
    /// Only the manager can view all orders.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the list (must be a Manager).</param>
    /// <param name="filterBy">Optional filtering criteria (e.g., by status, by customer).</param>
    /// <param name="filterValue">The value to filter by.</param>
    /// <param name="sortBy">Optional sorting parameter.</param>
    /// <returns>An enumerable collection of <see cref="BO.OrderInList"/> objects.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if there is an error retrieving data from the DAL.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public IEnumerable<BO.OrderInList> ReadAllOrdersInList(int requesterId,
        BO.OrderInListFilterBy? filterBy = null, object? filterValue = null, BO.OrderInListSortBy? sortBy = null)
    {
        try
        {
            // 1. Authorization check: Verify that only a Manager can access the full order list.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager can access the list of orders.");

            // 2. Delegation: Retrieve the filtered and sorted list from the OrderManager.
            return Helpers.OrderManager.ReadAllOrderInListhelper(requesterId, filterBy, filterValue, sortBy);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception.
            throw new BO.BlDoesNotExistException($"Error retrieving order list. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error retrieving order list. {ex.Message}");
        }
    }

    /// <summary>
    /// Returns the history of closed deliveries for a specific courier.
    /// Only that courier can view the history.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the history (must be the Courier).</param>
    /// <param name="courierId">The ID of the courier whose history is requested.</param>
    /// <param name="filterBy">Optional filtering criteria (e.g., by order type).</param>
    /// <param name="sortBy">Optional sorting parameter.</param>
    /// <returns>An enumerable collection of <see cref="BO.ClosedDeliveryInList"/> objects.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Courier or is not the specified courier.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the courier user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if there is an error retrieving data from the DAL.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public IEnumerable<BO.ClosedDeliveryInList> ReadClosedDeliveries(int requesterId, int courierId,
        BO.OrderType? filterBy = null, BO.ClosedDeliverySortBy? sortBy = null)
    {
        try
        {
            // 1. Authorization check: Verify that the requester is a Courier.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Courier)
                throw new BO.BlUnauthorizedAccessException("Only a courier can view delivery history.");

            // 2. Authorization check: Verify that the courier can only view their own history.
            if (requesterId != courierId)
                throw new BO.BlUnauthorizedAccessException("A courier can only view their own delivery history.");

            // 3. Delegation: Retrieve the closed deliveries history from the OrderManager.
            return Helpers.OrderManager.GetClosedDeliveriesHistory(courierId, filterBy, sortBy);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception.
            throw new BO.BlDoesNotExistException($"Error retrieving closed deliveries. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error retrieving closed deliveries. {ex.Message}");
        }
    }

    /// <summary>
    /// Returns a list of open orders that a courier can choose from.
    /// Only the courier himself can access this list.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the list (must be a Courier).</param>
    /// <param name="courierId">The ID of the courier for whom the list is being generated.</param>
    /// <param name="filterBy">Optional filtering criteria (e.g., by order type).</param>
    /// <param name="sortBy">Optional sorting parameter.</param>
    /// <returns>An enumerable collection of <see cref="BO.OpenOrderInList"/> objects.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Courier or is not the specified courier.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the courier user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if there is an error retrieving data from the DAL.</exception>
    /// <exception cref="BO.BlInvalidInputException">Thrown if the input parameters are invalid.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public IEnumerable<BO.OpenOrderInList> ReadOpenOrdersForCourier(int requesterId, int courierId,
        BO.OrderType? filterBy = null, BO.OpenOrderSortBy? sortBy = null)
    {
        try
        {
            // 1. Authorization check: Verify that the requester is a Courier.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Courier)
                throw new BO.BlUnauthorizedAccessException("Only a courier can view the list of open orders.");

            // 2. Authorization check: Verify that the courier can only view the list for themselves.
            if (requesterId != courierId)
                throw new BO.BlUnauthorizedAccessException("A courier can only view the open orders list for themselves.");

            // 3. Delegation: Retrieve the list of open orders from the OrderManager.
            return Helpers.OrderManager.GetOpenOrdersInList(courierId, filterBy, sortBy);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }

        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception.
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
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error retrieving open orders for courier ID={courierId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Reads the full details of a specific order.
    /// Only the manager can access full order details.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the details (must be a Manager).</param>
    /// <param name="orderId">The ID of the order to retrieve.</param>
    /// <returns>A detailed <see cref="BO.Order"/> object.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist or if the DAL throws a related error.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public async Task<BO.Order> ReadOrder(int requesterId, int orderId)
    {
        try
        {
            // 1. Authorization check: Verify that only a Manager can read the full order details.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager can read order details.");

            // 2. Delegation: Retrieve the order details from the OrderManager.
            return await Helpers.OrderManager.ReadOrderHelper(requesterId, orderId);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
            throw new BO.BlDoesNotExistException($"Order with ID {orderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error reading order {orderId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Allows a courier to select an open order and start processing it.
    /// Only the courier performing the action can select the order.
    /// </summary>
    /// <param name="requesterId">The ID of the user performing the action (must be a Courier).</param>
    /// <param name="courierId">The ID of the courier who is selecting the order.</param>
    /// <param name="orderId">The ID of the order to select for processing.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Courier or is not the specified courier.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist or cannot be selected (e.g., already taken).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public async Task SelectOrderToProcess(int requesterId, int courierId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Authorization check: Verify that the requester is a Courier.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Courier)
                throw new BO.BlUnauthorizedAccessException("Only a courier can select an order for processing.");

            // 2. Authorization check: Verify that the courier can only select an order for themselves.
            if (requesterId != courierId)
                throw new BO.BlUnauthorizedAccessException("A courier can only select an order for themselves.");

            // 3. Delegation: Select the order for processing via the OrderManager.
           await Helpers.OrderManager.SelectOrderForProcessing(requesterId, courierId, orderId);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
            throw new BO.BlDoesNotExistException($"Order with ID {orderId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error selecting order {orderId} for processing. {ex.Message}");
        }
    }

    /// <summary>
    /// Updates an existing order.
    /// Only the manager is allowed to update orders.
    /// </summary>
    /// <param name="requesterId">The ID of the user performing the update (must be a Manager).</param>
    /// <param name="order">The <see cref="BO.Order"/> object containing the updated details and the ID of the order to update.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester user does not exist.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the order does not exist or if the DAL throws a related error.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the update data is invalid for the order's current state.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public async Task UpdateOrder(int requesterId, BO.Order order)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Authorization check: Verify that only a Manager can update an order.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only admins can access to update orders.");

            // 2. Delegation: Update the order via the OrderManager.
           await Helpers.OrderManager.UpdateOrder(requesterId, order);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
            throw new BO.BlDoesNotExistException($"Order with ID {order.OrderId} does not exist. {ex.Message}");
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
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Error updating order {order.OrderId}. {ex.Message}");
        }
    }
}