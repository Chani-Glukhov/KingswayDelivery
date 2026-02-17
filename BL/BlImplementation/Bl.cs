namespace BlImplementation;

using BlApi;

/// <summary>
/// The main Business Logic (BL) layer implementation class.
/// This class serves as the central access point for all services in the BL tier,
/// implementing the <see cref="IBl"/> interface.
/// </summary>
internal class Bl : IBl
{
    /// <summary>
    /// Gets the instance of the Courier management service.
    /// </summary>
    /// <value>A concrete implementation of the <see cref="ICourier"/> interface.</value>
    public ICourier Courier { get; } = new CourierImplementation();

    /// <summary>
    /// Gets the instance of the Order management service.
    /// </summary>
    /// <value>A concrete implementation of the <see cref="IOrder"/> interface.</value>
    public IOrder Order { get; } = new OrderImplementation();

    /// <summary>
    /// Gets the instance of the Administration service.
    /// </summary>
    /// <value>A concrete implementation of the <see cref="IAdmin"/> interface.</value>
    public IAdmin Admin { get; } = new AdminImplementation();
}