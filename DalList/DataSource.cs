namespace Dal;
/// <summary>
/// data source class to store lists of data objects for the DAL layer.
/// </summary>
internal static class DataSource
{
    // Internal lists to store data objects
    internal static List<DO.Courier> Couriers { get; } = new ();// List to store Courier objects
    internal static List<DO.Order> Orders { get; } = new ();// List to store Order objects
    internal static List<DO.Delivery> Deliveries { get; } = new ();// List to store Delivery objects

}
