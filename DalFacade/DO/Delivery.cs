// Module Delivery.cs
namespace DO;

/// <summary>
/// represents a delivery in the delivery system.
/// </summary>
/// <param name="Id">Personal unique ID of the delivery (running Id)</param>
/// <param name="OrderId">Personal unique ID of the order (running Id)</param>
/// <param name="CourierId">Personal unique ID of the courier (as in national id card)</param>
/// <param name="ShippingType">The type of shipping the courier is associated with</param>
/// <param name="DeliveryStartTime">The time that the delivery was started</param>
/// <param name="ActualDistance">The distance of the customer from the company</param>
/// <param name="CompletionStatus">The status of the order upon completion</param>
/// <param name="DeliveryEndTime"></param>
public record Delivery
(
    int Id,
    int OrderId,
    int CourierId,
    Shipping ShippingType,
    DateTime DeliveryStartTime,
    double? ActualDistance = null,
    DeliveryCompletion? CompletionStatus = null,
    DateTime? DeliveryEndTime = null
)
{
    /// <summary>
    /// constructor to initialize a delivery with default values.
    /// </summary>
    public Delivery() : this(0, 0, 0, Shipping.Leg, DateTime.MinValue) { }    
}