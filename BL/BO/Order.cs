using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a full, detailed order entity in the business layer (BO).
/// This includes customer details, package specifications, location coordinates,
/// and detailed tracking of its status and associated deliveries.
/// </summary>
public class Order
{
    /// <summary>
    /// Running order identifier.
    /// Read-only. Cannot be null.
    /// </summary>
    public int OrderId { get; init; }

    /// <summary>
    /// Type of the order (enum).
    /// Can be updated by manager.
    /// Cannot be null.
    /// </summary>
    public OrderType Type { get; set; }

    /// <summary>
    /// Text description of the order.
    /// Optional. Can be updated by manager.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Full address of the order.
    /// Cannot be null. Can be updated by manager.
    /// </summary>
    public string AddressOfOrder { get; set; }

    /// <summary>
    /// Latitude of the order address
    /// Cannot be null.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Longitude  of the order address
    /// Cannot be null.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Air distance from company.
    /// Computed automatically. Cannot be null.
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// Full name of the customer.
    /// Cannot be null. Can be updated by manager.
    /// </summary>
    public string CustomerName { get; set; }

    /// <summary>
    /// Phone number of the customer.
    /// Cannot be null. Can be updated by manager.
    /// </summary>
    public string CustomerPhone { get; set; }

    /// <summary>
    /// Package volume.
    /// </summary>
    public double? Volume { get; set; }

    /// <summary>
    /// Package weight (kg).
    /// </summary>
    public double? WeightKg { get; set; }

    /// <summary>
    /// Indicates if the package is fragile.
    /// </summary>
    public bool Fragile { get; set; }

    /// <summary>
    /// Indicates if the package must be cooled.
    /// </summary>
    public bool RequiresCooling { get; set; }

    /// <summary>
    /// Indicates if the package contains hazardous materials.
    /// </summary>
    public bool HazardousMaterials { get; set; }


    /// <summary>
    /// Time when the order was created.
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime TimeOpenOrder { get; init; }

    /// <summary>
    /// Expected delivery time 
    /// Cannot be null. Read-only.
    /// </summary>
    public DateTime? ExpectedDeliveryTime { get; init; }

    /// <summary>
    /// Maximum allowed delivery time 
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
    /// Remaining time until the maximum allowed delivery time.
    /// Cannot be null. Read-only.
    /// </summary>
    public TimeSpan RemainingTime { get; init; }

    /// <summary>
    /// List of all deliveries made for this order.
    /// Can be null if no deliveries yet.
    /// Read-only for UI.
    /// </summary>
    public List<DeliveryPerOrderInList>? DeliveryList { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}