using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;


/// <summary>
/// Interface for order operations.
/// Provides listing, reading, creating, updating, canceling,
/// and selecting orders for processing.
/// Also includes operations for retrieving delivery history.
/// </summary>
public interface IOrder : IObservable
{
    /// <summary>
    /// Returns an array summarizing the total number of orders
    /// in each status category.
    /// The array contains: [open, inProgress, completed].
    /// </summary>
    /// <param name="requesterId">ID of the user requesting the summary.</param>
    /// <returns>An array of three integers representing order counts by status.</returns>
    int[] GetOrderStatusSummary(int requesterId);

    /// <summary>
    /// Reads all orders in list form with optional filtering and sorting.
    /// Every order is represented by its latest delivery status.
    /// </summary>
    /// <param name="requesterId">ID of the requesting user.</param>
    /// <param name="filterBy">Optional filter field (nullable).</param>
    /// <param name="filterValue">Optional filter value (nullable).</param>
    /// <param name="sortBy">Optional sorting field (nullable).</param>
    /// <returns>A collection of BO.OrderInList objects.</returns>
    IEnumerable<BO.OrderInList> ReadAllOrdersInList(
        int requesterId,
        BO.OrderInListFilterBy? filterBy = null,
        object? filterValue = null,
        BO.OrderInListSortBy? sortBy = null);

    /// <summary>
    /// Reads an order by its unique ID.
    /// Includes permission and validity checks.
    /// </summary>
    /// <param name="requesterId">ID of the user requesting the order.</param>
    /// <param name="orderId">ID of the order to read.</param>
    /// <returns>A BO.Order object containing detailed order information.</returns>
    Task<BO.Order> ReadOrder(int requesterId, int orderId);

    /// <summary>
    /// Updates an order's details.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the update.</param>
    /// <param name="order">A BO.Order object containing updated fields.</param>
    Task UpdateOrder(int requesterId, BO.Order order);

    /// <summary>
    /// Cancels an order.
    /// Allowed only if the order is open or in-progress but not yet completed.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the cancellation.</param>
    /// <param name="orderId">ID of the order to cancel.</param>
    void CancelOrder(int requesterId, int orderId);

    /// <summary>
    /// Deletes an order.
    /// Used ONLY for BL testing (BlTest).
    /// The system does not normally allow order deletion.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the deletion.</param>
    /// <param name="orderId">ID of the order to delete.</param>
    void DeleteOrder(int requesterId, int orderId);

    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the creation.</param>
    /// <param name="order">A new BO.Order object to add to the system.</param>
    Task CreateOrder(int requesterId, BO.Order order);

    /// <summary>
    /// Processes the completion of a delivery for an order.
    /// Updates the delivery with finish time and completion type.
    /// </summary>
    /// <param name="requesterId">ID of the user submitting the completion.</param>
    /// <param name="courierId">ID of the courier who delivered the order.</param>
    /// <param name="deliveryId">ID of the delivery being completed.</param>
    /// <param name="completionType">The completion outcome to record (Provided, CustomerRefused, ...)</param>
    void OrderProcessingCompletion(int requesterId, int courierId, int deliveryId, BO.DeliveryCompletion completionType);

    /// <summary>
    /// Selects an order for a courier to begin processing.
    /// Creates a new delivery entry for the order.
    /// </summary>
    /// <param name="requesterId">ID of the user making the request.</param>
    /// <param name="courierId">ID of the courier who will handle the order.</param>
    /// <param name="orderId">ID of the order to process.</param>
    Task SelectOrderToProcess(int requesterId, int courierId, int orderId);

    /// <summary>
    /// Reads all closed (completed or ended) deliveries performed by a specific courier.
    /// Supports optional filtering by order type and optional sorting.
    /// </summary>
    /// <param name="requesterId">ID of the requesting user.</param>
    /// <param name="courierId">ID of the courier whose delivery history is requested.</param>
    /// <param name="filterBy">Optional filter by order type.</param>
    /// <param name="sortBy">Optional sorting rule.</param>
    /// <returns>A collection of BO.ClosedDeliveryInList objects.</returns>
    IEnumerable<BO.ClosedDeliveryInList> ReadClosedDeliveries(
        int requesterId,
        int courierId,
        BO.OrderType? filterBy = null,
        BO.ClosedDeliverySortBy? sortBy = null);

    IEnumerable<BO.OpenOrderInList> ReadOpenOrdersForCourier(int requesterId, int courierId,
        BO.OrderType? filterBy = null, BO.OpenOrderSortBy? sortBy = null);
}
