using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Represents the general configuration and settings for the business system.
/// This includes global parameters, default speeds, time constraints, and manager credentials.
/// </summary>
public class Config
{
    /// <summary>
    /// The current time used by the system clock.
    /// </summary>
    public DateTime Clock { get; set; }

    /// <summary>
    /// The unique identifier for the system manager or administrator.
    /// </summary>
    public int ManagerId { get; set; }

    /// <summary>
    /// The password credential for the system manager.
    /// </summary>
    public string ManagerPassword { get; set; }

    /// <summary>
    /// The main physical address of the company or central hub.
    /// Nullable.
    /// </summary>
    public string? CompanyAddress { get; set; }

    ///// <summary>
    ///// The geographical latitude of the company's central location.
    ///// Nullable.
    ///// </summary>
    //public double? Latitude { get; set; }

    ///// <summary>
    ///// The geographical longitude of the company's central location.
    ///// Nullable.
    ///// </summary>
    //public double? Longitude { get; set; }

    /// <summary>
    /// The maximum allowed direct (air) distance for a delivery, in kilometers.
    /// Nullable.
    /// </summary>
    public double? MaximumAirDistance { get; set; }

    /// <summary>
    /// The assumed average speed for car deliveries (e.g., in km/h).
    /// </summary>
    public double AverageCarSpeed { get; set; }

    /// <summary>
    /// The assumed average speed for motorcycle deliveries (e.g., in km/h).
    /// </summary>
    public double AverageMotorcycleSpeed { get; set; }

    /// <summary>
    /// The assumed average speed for bicycle deliveries (e.g., in km/h).
    /// </summary>
    public double AverageBikeSpeed { get; set; }

    /// <summary>
    /// The assumed average speed for deliveries made by foot (e.g., in km/h).
    /// </summary>
    public double AverageLegSpeed { get; set; }

    /// <summary>
    /// The maximum permissible time range for a delivery to be completed.
    /// </summary>
    public TimeSpan MaximumDeliveryTimeRange { get; set; }

    /// <summary>
    /// The time range used to define a delivery as being in a 'risk' status (e.g., nearing its maximum time).
    /// </summary>
    public TimeSpan RiskRange { get; set; }

    /// <summary>
    /// The time range after which an entity (e.g., a delivery person) is considered 'inactive'.
    /// </summary>
    public TimeSpan InactivityTimeRange { get; set; }

    /// <summary>
    /// Returns a detailed string representation of the current object using Reflection.
    /// </summary>
    /// <returns>A string containing the names and values of all public properties, 
    /// including deep traversal for collection properties.</returns>
    public override string ToString() => this.ToStringProperty();
}