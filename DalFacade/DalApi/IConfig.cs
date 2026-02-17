namespace DalApi;
using DO;
/// <summary>
/// interface for configuration settings, including properties for all the configurable parameters.
/// </summary>
public interface IConfig
{
    /// <summary>
    /// Gets or sets the current system clock time.
    /// </summary>
    DateTime Clock { get; set; }

    /// <summary>
    /// manager id system with options to get and set.
    /// </summary>
    int ManagerId { get; set; }

    /// <summary>
    /// manager system password, with options to get and set.
    /// </summary>
    string ManagerPassword { get; set; }

    /// <summary>
    /// company address. 
    /// </summary>
    string? CompanyAddress { get; set; }

    /// <summary>
    /// company latitude coordinate.
    /// </summary>
    double? Latitude { get; set; }

    /// <summary>
    /// company longitude coordinate.
    /// </summary>
    double? Longitude { get; set; }

    /// <summary>
    /// maximum air distance for deliveries. from company to customer (in km).
    /// </summary>
    double? MaximumAirDistance { get; set; }

    /// <summary>
    /// average speed for cars (in km/h).
    /// </summary>
    double AverageCarSpeed { get; set; }

    /// <summary>
    /// average speed for motorcycles (in km/h).
    /// </summary>
    double AverageMotorcycleSpeed { get; set; }

    /// <summary>
    /// average speed for bikes (in km/h).
    /// </summary>
    double AverageBikeSpeed { get; set; }

    /// <summary>
    /// average speed for legs (in km/h).
    /// </summary>
    double AverageLegSpeed { get; set; }

    /// <summary>
    /// Maximum delivery time that the company has committed to the customer in which he should receive his shipment
    /// </summary>
    TimeSpan MaximumDeliveryTimeRange { get; set; }
    /// <summary>
    /// risk time range for deliverie that if the delivery exceeds this time range it is considered a risky delivery.
    /// </summary>
    TimeSpan RiskRange { get; set; }

    /// <summary>
    /// the time range the courier is considered inactive.
    /// </summary>
    TimeSpan InactivityTimeRange { get; set; }

    /// <summary>
    /// method to reset the configuration to default values.
    /// </summary>
    void Reset();
}
