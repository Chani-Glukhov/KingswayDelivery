using DO;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a comprehensive, read-only view of a single order that is currently 
/// active and being delivered by a courier. This model includes real-time tracking metrics.
/// </summary>
public class OrderInProgress
{
    /// <summary>
    /// Delivery identifier 
    /// Cannot be null. Read-only.
    /// </summary>
    public int DeliveryId { get; init; }

    /// <summary>
    /// Order identifier 
    /// Cannot be null. Read-only.
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// Type of order (enum). 
    /// Cannot be null. Read-only.
    /// </summary>
    public OrderType Type { get; init; }

    /// <summary>
    /// Text description of the order.
    /// May be null. Read-only.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Full address of the order. 
    /// Cannot be null. Read-only.
    /// </summary>
    public string AddressOfOrder { get; init; }

    /// <summary>
    /// Air distance from company to customer.
    /// Cannot be null. Read-only.
    /// </summary>
    public double AirDistance { get; init; }

    /// <summary>
    /// Actual driving distance. May be null.
    /// Read-only.
    /// </summary>
    public double? RealDistance { get; init; }

    /// <summary>
    /// Full name of the customer. 
    /// Cannot be null. Read-only.
    /// </summary>
    public string CustomerName { get; init; }

    /// <summary>
    /// Phone number of the customer.
    /// Cannot be null. Read-only.
    /// </summary>
    public string CustomerPhone { get; init; }

    /// <summary>
    /// Time the order was opened. 
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime TimeOpenOrder { get; init; }

    /// <summary>
    /// Time the delivery started.
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime TimeDeliveryStarted { get; init; }

    /// <summary>
    /// Expected delivery time.
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime ExpectedDeliveryTime { get; init; }

    /// <summary>
    /// Maximum allowed delivery time.
    /// Cannot be null. Read-only. 
    /// </summary>
    public DateTime MaximumAllowedTime { get; init; }

    /// <summary>
    /// Status of the order (enum).
    /// Cannot be null. Read-only.
    /// </summary>
    public OrderStatus OrderStatus { get; init; }

    /// <summary>
    /// Time schedule status (enum).
    /// Cannot be null. Read-only.
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; init; }

    /// <summary>
    /// Remaining time until the latest allowed delivery time.
    /// Cannot be null. Read-only.
    /// </summary>
    public TimeSpan RemainingTime { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}
