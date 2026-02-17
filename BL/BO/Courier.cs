using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a courier entity in the business layer (BO).
/// Includes personal details, employment status, delivery metrics, and current assignment status.
/// </summary>
public class Courier
{
    /// <summary>
    /// Courier ID.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Full name of the courier.
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Mobile phone number.
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    ///Courier email address 
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Login password.
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Indicates if the courier is active
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Maximum personal delivery distance.
    /// Can be null.
    /// </summary>
    public double? MaxDisToDelivery { get; set; }

    /// <summary>
    /// Type of shipping the courier performs.
    /// Enum defined in the BL layer.
    /// </summary>
    public Shipping TypeOfshipping { get; set; }

    /// <summary>
    /// Date when the courier started working.
    /// </summary
    public DateTime TimeStartWork { get; init; }

    /// <summary>
    /// Total number of orders delivered on time.
    /// </summary>
    public int TotalOrdersDeliveredOnTime { get; init; }


    /// <summary>
    ///Total number of orders delivered late.
    /// </summary>
    public int TotalOrdersDeliveredNotInTime { get; init; }


    /// <summary>
    /// The order currently handled by the courier.
    /// Null if there is no active order.
    /// </summary>
    public BO.OrderInProgress? OrderHandledByCourier { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}
