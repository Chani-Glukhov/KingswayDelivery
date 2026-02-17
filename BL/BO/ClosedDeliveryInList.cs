using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a closed (completed or ended) delivery in a list view.
/// This object holds key, read-only details for display in a collection.
/// </summary>
public class ClosedDeliveryInList
{
    /// <summary>
    /// Running delivery identifier.
    /// Read-only.
    /// </summary>
    public int DeliveryId { get; init; }

    /// <summary>
    /// Related order identifier.
    /// Read-only.
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// Type of the order.
    /// Read-only.
    /// </summary>
    public OrderType TypeOfOrder { get; init; }

    /// <summary>
    /// Full order address.
    /// Read-only.
    /// </summary>
    public string AddressOfOrder { get; init; }

    /// <summary>
    /// Shipping method.
    /// Read-only.
    /// </summary>
    public Shipping DeliveryType { get; init; }

    /// <summary>
    /// Actual distance (km).
    /// Nullable. Read-only.
    /// </summary>
    public double? RealDistance { get; init; }

    /// <summary>
    /// Total handling time (from start to end).
    /// Read-only.
    /// </summary>
    public TimeSpan TotalTime { get; init; }

    /// <summary>
    /// How the delivery ended.
    /// Nullable. Read-only.
    /// </summary>
    public DeliveryCompletion? DeliveryEndType { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();

}
