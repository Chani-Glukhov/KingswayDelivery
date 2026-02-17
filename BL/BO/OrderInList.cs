using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a simplified, read-only view of an order intended for display in a list or summary table.
/// It focuses on key metrics and the current status of the order's latest delivery attempt.
/// </summary>
public class OrderInList
{
    /// <summary>
    /// Delivery ID of the latest delivery for this order.
    /// May be null if no deliveries have been made for this order yet.
    /// Read-only.
    /// </summary>
    public int? DeliveryId { get; init; }

    /// <summary>
    /// Running Order ID.
    /// Cannot be null. Read-only.
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// Type of the order.
    /// Cannot be null. Read-only.
    /// </summary>
    public OrderType Type { get; init; }

    /// <summary>
    /// Air distance from company to customer.
    /// Cannot be null. Read-only.
    /// </summary>
    public double AirDistance { get; init; }

    /// <summary>
    /// Overall status of the order based on deliveries.
    /// Cannot be null. Read-only.
    /// </summary>
    public OrderStatus OrderStatus { get; init; }

    /// <summary>
    /// Schedule timing status of the latest delivery.
    /// Cannot be null. Read-only.
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; init; }

    /// <summary>
    /// Remaining time until the latest allowed delivery time.
    /// Cannot be null. Read-only.
    /// </summary>
    public TimeSpan RemainingTime { get; init; }

    /// <summary>
    /// Total processing time.
    /// Cannot be null. Read-only.
    /// </summary>
    public TimeSpan ProcessingTime { get; init; }

    /// <summary>
    /// Number of deliveries made for this order.
    /// Cannot be null. Read-only.
    /// </summary>
    public int TotalDeliveries { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}
