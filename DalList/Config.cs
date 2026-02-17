using System.Runtime.CompilerServices;

namespace Dal;

/// <summary>
/// internal configuration settings for the DAL layer. this class  restart all the configuration parameters to default values.
/// </summary>
internal static class Config
{
    /// <summary>
    /// running ID start for orders. from 1.
    /// </summary>
    internal const int StartOrderId = 1;
    private static int nextOrderId = StartOrderId;
    internal static int NextOrderId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextOrderId++;
    }

    /// <summary>
    /// running ID start for deliveries. from 1.
    /// </summary>
    internal const int StartDeliveryId = 1;
    private static int nextDeliveryId = StartDeliveryId;
    internal static int NextDeliveryId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextDeliveryId++;
    }

    /// <summary>
    /// Gets or sets the current system clock time. default is DateTime.Now.
    /// </summary>
    internal static DateTime Clock
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get; 
        [MethodImpl(MethodImplOptions.Synchronized)]
        set; 
    } = DateTime.Now;

    /// <summary>
    /// manager system unique ID.
    /// </summary>
    internal static int ManagerId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set; 
    } = 0;

    /// <summary>
    /// manager  system password.
    /// </summary>
    internal static string ManagerPassword { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = "";

    /// <summary>
    /// company address.
    /// </summary>
    internal static string? CompanyAddress { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = null;

    /// <summary>
    /// company latitude coordinate.
    /// </summary>
    internal static double? Latitude { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = null;

    /// <summary>
    /// company longitude coordinate.
    /// </summary>
    internal static double? Longitude { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = null;

    /// <summary>
    /// maximum air distance for deliveries. from company to customer (in km).
    /// </summary>
    internal static double? MaximumAirDistance { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = null;

    /// <summary>
    /// average speed for cars (in km/h).
    /// </summary>
    internal static double AverageCarSpeed { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = 0;

    /// <summary>
    /// average speed for motorcycles (in km/h).
    /// </summary>
    internal static double AverageMotorcycleSpeed { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = 0;

    /// <summary>
    /// average speed for bikes (in km/h).
    /// </summary>
    internal static double AverageBikeSpeed { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = 0;

    /// <summary>
    /// average speed for legs (in km/h).
    /// </summary>
    internal static double AverageLegSpeed { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = 0;

    /// <summary>
    /// maximum delivery time range. if the delivery exceeds this time range it is considered late. maximum is 7 days.
    /// </summary>
    internal static TimeSpan MaximumDeliveryTimeRange { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = TimeSpan.FromDays(7);

    /// <summary>
    /// risk range for deliveries. if the delivery exceeds this time range it is considered a risky delivery. its from the 5th day to the maximum delivery time range.
    /// </summary>
    internal static TimeSpan RiskRange { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = TimeSpan.FromDays(5);

    /// <summary>
    /// the time range the courier is considered inactive.
    /// </summary>
    internal static TimeSpan InactivityTimeRange { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = TimeSpan.FromDays(30);

    /// <summary>
    /// method to reset the configuration to default values.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Reset()// resets all configuration parameters to default values.
    {
        nextOrderId = StartOrderId; // resets the running IDs.
        nextDeliveryId = StartDeliveryId; // resets the running IDs.
        Clock = DateTime.Now; // resets the clock to current time.
        ManagerId = 123456789; // default manager ID.
        ManagerPassword = "ABC123TRE678"; // default manager password.
        CompanyAddress = "Ma'ase Khoshev 3,Jerusalem"; // default company address.
        Latitude = 31.752241381842477; // default company latitude.
        Longitude = 35.21676330421691; // default company longitude.
        MaximumAirDistance = 100; // default maximum air distance in km.
        AverageCarSpeed = 90; // default average car speed in km/h.
        AverageMotorcycleSpeed = 100; // default average motorcycle speed in km/h.
        AverageBikeSpeed = 30; // default average bike speed in km/h.
        AverageLegSpeed = 5; // default average leg speed in km/h.
        MaximumDeliveryTimeRange = TimeSpan.FromDays(10); // default maximum delivery time range.
        RiskRange = TimeSpan.FromDays(5); // default risk range.
        InactivityTimeRange = TimeSpan.FromDays(30); // default inactivity time range.
    }
}