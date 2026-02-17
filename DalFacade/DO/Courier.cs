// Module Courier.cs
namespace DO;

/// <summary>
/// Represents a courier in the delivery system.
/// This is a positional record that carries the courier's identity and several optional
/// fields that can be set at creation time or left to their defaults.
/// </summary>
/// <remarks>
/// The record uses positional parameters so each parameter becomes an auto-property.
/// Optional fields have sensible defaults so callers can provide only the required values.
/// A parameterless constructor is provided for frameworks or serializers that require it.
/// </remarks>
/// <param name="Id">Unique personal ID of the courier (for example: national ID number).</param>
/// <param name="TimeStartWork">The date and time when the courier started working with the company.</param>
/// <param name="Name">Full name of the courier. Defaults to empty string.</param>
/// <param name="Phone">Phone number of the courier in a local format. Defaults to empty string.</param>
/// <param name="Email">Email address of the courier. Defaults to empty string.</param>
/// <param name="Password">Account password for courier access (store hashes in production). Defaults to empty string.</param>
/// <param name="IsActive">Indicates whether the courier is currently active and available for assignments. Defaults to <c>true</c>.</param>
/// <param name="MaxDistance">Optional maximum distance (in kilometers) the courier is willing to travel. Null means no explicit limit.</param>
/// <param name="ShippingType">Primary shipping method used by the courier (Car, Motorcycle, Bike, Leg). Defaults to <see cref="Shipping.Car"/>.</param>
public record Courier(
    int Id,
    DateTime TimeStartWork,
    string Name = "",
    string Phone = "",
    string Email = "",
    string Password = "",
    bool IsActive = true,
    double? MaxDistance = null,
    Shipping ShippingType = Shipping.Car
)
{
    /// <summary>
    /// Parameterless constructor that forwards to the primary constructor with safe defaults.
    /// Keep this constructor to support serializers, ORMs or test code that expect a
    /// public parameterless constructor.
    /// </summary>
    public Courier() : this(0, DateTime.MinValue) { }
}


