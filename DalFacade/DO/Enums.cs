namespace DO;

///enums for the DO layer


/// <summary>
/// Represents the various shipping methods available.
/// </summary>
public enum Shipping//for courier type and delivery type
{
    Car,
    Motorcycle,
    Bike,
    Leg
}

/// <summary>
/// order types available in the system.
/// </summary>
public enum OrderType//for order type
{
    Private,
    Business,
    Wholesale
}

/// <summary>
/// delivery completion statuses.
/// </summary>
public enum DeliveryCompletion //for delivery completion status
{
    Provided, //successful delivery
    CustomerRefused, // customer refused to accept the delivery
    CancelledByCustomer, // customer cancelled the delivery
    CustomerNotAvailable, // customer was not available to receive the delivery
    Failed // delivery attempt failed for other reasons
}