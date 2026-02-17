using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents a simplified, read-only view of a courier intended for display in a list or grid.
/// This object contains essential details and key performance indicators (KPIs).
/// </summary>
public class CourierInList
{
    /// <summary>
    /// Courier ID.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Full name (first + last).
    /// </summary>
    public string FullName { get; init; }

    /// <summary>
    /// Active status.
    /// </summary>
    public bool IsActive { get; init; }


    /// <summary>
    /// Type of shipping.
    /// Enum defined in BO.
    /// </summary>
    public Shipping TypeOfShipping { get; init; }

    /// <summary>
    /// Start working date.
    /// </summary>
    public DateTime TimeStartWork { get; init; }

    /// <summary>
    /// Total orders delivered on time.
    /// </summary>
    public int TotalOrdersDeliveredOnTime { get; init; }

    /// <summary>
    /// Total orders delivered late.
    /// </summary>
    public int TotalOrdersDeliveredLate { get; init; }

    /// <summary>
    /// Identifier of the order currently handled by the courier.
    /// Null if no active delivery exists.
    /// </summary>
    public int? ActiveOrderId { get; init; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}



