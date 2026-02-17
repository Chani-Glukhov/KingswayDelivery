using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a simplified, read-only view of an order that is currently 'Open' 
/// (awaiting assignment or in progress) for display in a list or summary view.
/// Includes package details and critical time metrics.
/// </summary>
public class OpenOrderInList
{
    /// <summary>
    /// Courier identifier.
    /// May be null
    /// Read-only.
    /// </summary>
    public int? CourierId { get; init; }

    /// <summary>
    /// Running order identifier.
    /// Cannot be null. Read-only.
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// Type of the order (enum).
    /// Cannot be null. Read-only.
    /// </summary>
    public OrderType TypeOfOrder { get; init; }

    /// <summary>
    /// Package volume.
    /// Required.
    /// </summary>
    public double? Volume { get; init; }

    /// <summary>
    /// Package weight (kg).
    /// Required.
    /// </summary>
    public double? WeightKg { get; init; }

    /// <summary>
    /// Whether the package is fragile.
    /// Required.
    /// </summary>
    public bool Fragile { get; init; }

    /// <summary>
    /// Whether the package requires cooling.
    /// Required.
    /// </summary>
    public bool RequiresCooling { get; init; }

    /// <summary>
    /// Whether the package contains hazardous materials.
    /// Required.
    /// </summary>
    public bool HazardousMaterials { get; init; }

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
    /// Actual road distance.
    /// May be null until calculated.
    /// </summary>
    public double? RealDistance { get; init; }

    /// <summary>
    /// Estimated real delivery time.
    /// May be null until distance is calculated.
    /// </summary>
    public TimeSpan? EstimatedRealTime { get; init; }

    /// <summary>
    /// Status of time schedule (enum).
    /// Cannot be null. Read-only.
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; init; }

    /// <summary>
    /// Remaining time until maximum allowed delivery time.
    /// Cannot be null. Read-only.
    /// </summary>
    public TimeSpan RemainingTime { get; init; }

    /// <summary>
    /// Maximum allowed delivery time.
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime MaximumAllowedTime { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}
