// Module Order.cs
namespace DO;
/// <summary>
/// represents an order in the delivery system. 
/// </summary>
/// <param name="Id">Personal unique ID of the order (running Id)</param>
/// <param name="TimeOpenOrder">The date and time when the order was opened</param>

public record Order
(
    int Id,
    DateTime TimeOpenOrder,
    OrderType TypeOfTheOrder = OrderType.Private,
    string? Description = null,
    string Address = "",
    double Longitude = 0,
    double Latitude = 0,
    string CustomerName = "",
    string CustomerPhone = "",
    double? Volume = null,
    double? WeightKg = null,
    bool Fragile = false,
    bool RequiresCooling = false,
    bool HazardousMaterials = false
)
{
    /// <summary>
    /// constructor to initialize an order with default values. 
    /// </summary>
    public Order() : this(0, DateTime.Now) { }
}

