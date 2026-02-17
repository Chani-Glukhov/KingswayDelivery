using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DO;
using DalApi;

namespace Dal;

/// <summary>
/// Implementation of the IConfig interface for the Data Access Layer (DAL).
/// This class acts as a proxy, providing public access to the static configuration
/// settings stored and managed by the internal XML-based Config class.
/// </summary>
internal class ConfigImplementation : IConfig
{
    /// <summary>
    /// Clock instance. gets or sets the current system clock time. default is DateTime.Now.
    /// </summary>
    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }
    /// <summary>
    /// manager unique ID.
    /// </summary>
    public int ManagerId
    {
        get => Config.ManagerId;
        set => Config.ManagerId = value;
    }
    /// <summary>
    /// manager password.
    /// </summary>
    public string ManagerPassword
    {
        get => Config.ManagerPassword;
        set => Config.ManagerPassword = value;
    }
    /// <summary>
    /// company address.
    /// </summary>
    public string? CompanyAddress
    {
        get => Config.CompanyAddress;
        set => Config.CompanyAddress = value;
    }
    /// <summary>
    /// latitude coordinate of the company.
    /// </summary>
    public double? Latitude
    {
        get => Config.Latitude;
        set => Config.Latitude = value;
    }
    /// <summary>
    /// longitude coordinate of the company.
    /// </summary>
    public double? Longitude
    {
        get => Config.Longitude;
        set => Config.Longitude = value;
    }
    /// <summary>
    /// maximum air distance for deliveries. from company to customer (in km).
    /// </summary>
    public double? MaximumAirDistance
    {
        get => Config.MaximumAirDistance;
        set => Config.MaximumAirDistance = value;
    }
    /// <summary>
    /// average speed for cars (in km/h).
    /// </summary>
    public double AverageCarSpeed
    {
        get => Config.AverageCarSpeed;
        set => Config.AverageCarSpeed = value;
    }
    /// <summary>
    /// average speed for motorcycles (in km/h).
    /// </summary>
    public double AverageMotorcycleSpeed
    {
        get => Config.AverageMotorcycleSpeed;
        set => Config.AverageMotorcycleSpeed = value;
    }
    /// <summary>
    ///    average speed for bikes (in km/h).
    /// </summary>
    public double AverageBikeSpeed
    {
        get => Config.AverageBikeSpeed;
        set => Config.AverageBikeSpeed = value;
    }
    /// <summary>
    ///    average speed for legs (in km/h).
    /// </summary>
    public double AverageLegSpeed
    {
        get => Config.AverageLegSpeed;
        set => Config.AverageLegSpeed = value;
    }
    /// <summary>
    /// maximum delivery time range. if the delivery exceeds this time range it is considered late. maximum is 7 days.
    /// </summary>
    public TimeSpan MaximumDeliveryTimeRange
    {
        get => Config.MaximumDeliveryTimeRange;
        set => Config.MaximumDeliveryTimeRange = value;
    }
    /// <summary>
    /// risk range. if the delivery exceeds this time range it is considered a risky delivery.
    /// </summary>
    public TimeSpan RiskRange
    {
        get => Config.RiskRange;
        set => Config.RiskRange = value;
    }
    /// <summary>
    /// inactivity time range. if a courier is inactive for this time range, they are considered inactive.
    /// </summary>
    public TimeSpan InactivityTimeRange
    {
        get => Config.InactivityTimeRange;
        set => Config.InactivityTimeRange = value;
    }
    /// <summary>
    /// method to reset the configuration to default values.
    /// </summary>
    public void Reset()
    {
        Config.Reset();/// resets all configuration parameters to default values.
    }
}
