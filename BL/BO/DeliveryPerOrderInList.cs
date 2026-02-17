using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a simplified, read-only view of a delivery, specifically designed to be displayed
/// within the context of its associated Order (e.g., in a list of deliveries for a single order).
/// </summary>
public class DeliveryPerOrderInList
{
    /// <summary>
    /// Running delivery identifier.
    /// Cannot be null. Read-only.
    /// </summary>
    public int DeliveryId { get; init; }

    /// <summary>
    /// Courier identifier.
    /// May be null. Read-only.
    /// </summary>
    public int? CourierId { get; init; }

    /// <summary>
    /// Courier full name.
    /// Cannot be null. Read-only.
    /// </summary>
    public string CourierName { get; init; }

    /// <summary>
    /// Type of delivery (enum).
    /// Cannot be null. Read-only.
    /// </summary>
    public Shipping ShippingType { get; init; }

    /// <summary>
    /// Delivery start time.
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime TimeStartDelivery { get; init; }

    /// <summary>
    /// Type of delivery end (enum).
    /// May be null. Read-only.
    /// </summary>
    public DeliveryCompletion? EndTypeDelivery { get; init; }

    /// <summary>
    /// Delivery end time.
    /// May be null. Read-only.
    /// </summary>
    public DateTime? TimeEndDelivery { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}
