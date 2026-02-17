using DO;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Dal;

/// <summary>
/// Provides static configuration settings for the Data Access Layer (DAL).
/// All settings are persisted to and retrieved from the data-config.xml file.
/// </summary>
internal static class Config
{
    /// <summary>
    /// File name constant for the general configuration XML file.
    /// </summary>
    internal const string s_data_config_xml = "data-config.xml";
    /// <summary>
    /// File name constant for the couriers data XML file.
    /// </summary>
    internal const string s_couriers_xml = "couriers.xml";
    /// <summary>
    /// File name constant for the orders data XML file.
    /// </summary>
    internal const string s_orders_xml = "orders.xml";
    /// <summary>
    /// File name constant for the deliveries data XML file.
    /// </summary>
    internal const string s_deliveries_xml = "deliveries.xml";

    /// <summary>
    /// Gets the next available Order ID and automatically increments it in the XML config file.
    /// </summary>
    internal static int NextOrderId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextOrderId"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting NextOrderId: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting NextOrderId: {ex.Message}"); return -1; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        private set
        {
            try { XMLTools.SetConfigIntVal(s_data_config_xml, "NextOrderId", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting NextOrderId: {ex.Message}"); }
        } 
    }

    /// <summary>
    /// Gets the next available Delivery ID and automatically increments it in the XML config file.
    /// </summary>
    internal static int NextDeliveryId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextDeliveryId"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting NextDeliveryId: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting NextDeliveryId: {ex.Message}"); return -1; }
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        private set
        {
            try { XMLTools.SetConfigIntVal(s_data_config_xml, "NextDeliveryId", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting NextDeliveryId: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the system's current simulated clock time.
    /// </summary>
    internal static DateTime Clock
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDateVal(s_data_config_xml, "Clock"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting Clock: {ex.Message}"); return DateTime.MinValue; }
            catch (FormatException ex) { Console.WriteLine($"Error getting Clock: {ex.Message}"); return DateTime.MinValue; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDateVal(s_data_config_xml, "Clock", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting Clock: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the default manager ID.
    /// </summary>
    internal static int ManagerId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigIntVal(s_data_config_xml, "ManagerId"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting ManagerId: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting ManagerId: {ex.Message}"); return -1; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigIntVal(s_data_config_xml, "ManagerId", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting ManagerId: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the manager's password.
    /// </summary>
    internal static string ManagerPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigStrVal(s_data_config_xml, "ManagerPassword"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting ManagerPassword: {ex.Message}"); return string.Empty; }
            catch (FormatException ex) { Console.WriteLine($"Error getting ManagerPassword: {ex.Message}"); return string.Empty; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigStrVal(s_data_config_xml, "ManagerPassword", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting ManagerPassword: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the company's main address. Returns null if the XML value is empty or not set.
    /// </summary>
    internal static string? CompanyAddress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try
            {
                string? val = XMLTools.GetConfigStrNullableVal(s_data_config_xml, "CompanyAddress");
                return string.IsNullOrEmpty(val) ? null : val;
            }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting CompanyAddress: {ex.Message}"); return null; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigStrVal(s_data_config_xml, "CompanyAddress", value ?? ""); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting CompanyAddress: {ex.Message}"); }
        }
      
    }

    /// <summary>
    /// Gets or sets the company's latitude coordinate. Nullable.
    /// </summary>
    internal static double? Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleNullableVal(s_data_config_xml, "Latitude"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting Latitude: {ex.Message}"); return null; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "Latitude", value ?? 0.0); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting Latitude: {ex.Message}"); }
        }
    }
    /// <summary>
    /// Gets or sets the company's longitude coordinate. Nullable.
    /// </summary>
    internal static double? Longitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleNullableVal(s_data_config_xml, "Longitude"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting Longitude: {ex.Message}"); return null; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "Longitude", value ?? 0.0); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting Longitude: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the maximum allowed air distance for deliveries (in km). Nullable.
    /// </summary>
    internal static double? MaximumAirDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleNullableVal(s_data_config_xml, "MaximumAirDistance"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting MaximumAirDistance: {ex.Message}"); return null; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "MaximumAirDistance", value ?? 0.0); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting MaximumAirDistance: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the average car speed (in km/h).
    /// </summary>
    internal static double AverageCarSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleVal(s_data_config_xml, "AverageCarSpeed"); }
            catch( DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting AverageCarSpeed: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting AverageCarSpeed: {ex.Message}"); return -1; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "AverageCarSpeed", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting AverageMotorcycleSpeed: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the average motorcycle speed (in km/h).
    /// </summary>
    internal static double AverageMotorcycleSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleVal(s_data_config_xml, "AverageMotorcycleSpeed"); }
            catch( DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting AverageMotorcycleSpeed: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting AverageMotorcycleSpeed: {ex.Message}"); return -1; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "AverageMotorcycleSpeed", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting AverageMotorcycleSpeed: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the average bike speed (in km/h).
    /// </summary>
    internal static double AverageBikeSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleVal(s_data_config_xml, "AverageBikeSpeed"); }
            catch( DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting AverageBikeSpeed: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting AverageBikeSpeed: {ex.Message}"); return -1; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "AverageBikeSpeed", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting AverageBikeSpeed: {ex.Message}"); }
        }
      
    }

    /// <summary>
    /// Gets or sets the average walking speed (in km/h).
    /// </summary>
    internal static double AverageLegSpeed
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigDoubleVal(s_data_config_xml, "AverageLegSpeed"); }
            catch( DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting AverageLegSpeed: {ex.Message}"); return -1; }
            catch (FormatException ex) { Console.WriteLine($"Error getting AverageLegSpeed: {ex.Message}"); return -1; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigDoubleVal(s_data_config_xml, "AverageLegSpeed", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting AverageLegSpeed: {ex.Message}"); }
        }
 
    }

    /// <summary>
    /// Gets or sets the maximum allowed time range for a delivery (stored as total days).
    /// </summary>
    internal static TimeSpan MaximumDeliveryTimeRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigTimeSpanFromDaysVal(s_data_config_xml, "MaximumDeliveryTimeRange"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting MaximumDeliveryTimeRange: {ex.Message}"); return TimeSpan.Zero; }
            catch (FormatException ex) { Console.WriteLine($"Error getting MaximumDeliveryTimeRange: {ex.Message}"); return TimeSpan.Zero; }
        }
        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigTimeSpanFromDaysVal(s_data_config_xml, "MaximumDeliveryTimeRange", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting MaximumDeliveryTimeRange: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the time range considered for risk/delays calculations (stored as total days).
    /// </summary>
    internal static TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigTimeSpanFromDaysVal(s_data_config_xml, "RiskRange"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting RiskRange: {ex.Message}"); return TimeSpan.Zero; }
            catch (FormatException ex) { Console.WriteLine($"Error getting RiskRange: {ex.Message}"); return TimeSpan.Zero; }
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigTimeSpanFromDaysVal(s_data_config_xml, "RiskRange", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting RiskRange: {ex.Message}"); }
        }
    }

    /// <summary>
    /// Gets or sets the time range after which an entity is considered inactive (stored as total days).
    /// </summary>
    internal static TimeSpan InactivityTimeRange
    {

        [MethodImpl(MethodImplOptions.Synchronized)]
        get
        {
            try { return XMLTools.GetConfigTimeSpanFromDaysVal(s_data_config_xml, "InactivityTimeRange"); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error getting InactivityTimeRange: {ex.Message}"); return TimeSpan.Zero; }
            catch (FormatException ex) { Console.WriteLine($"Error getting InactivityTimeRange: {ex.Message}"); return TimeSpan.Zero; }
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        set
        {
            try { XMLTools.SetConfigTimeSpanFromDaysVal(s_data_config_xml, "InactivityTimeRange", value); }
            catch (DalXMLFileLoadCreateException ex) { Console.WriteLine($"Error setting InactivityTimeRange: {ex.Message}"); }
        }
        
    }

    /// <summary>
    /// Resets all configuration settings to their default, hardcoded values.
    /// Note: This triggers the 'set' accessors, saving the default values back to the XML file.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Reset()
    {
        NextOrderId = 0; /// resets the running IDs.
        NextDeliveryId = 0; /// resets the running IDs.
        Clock = DateTime.Now; /// resets the clock to current time.
        ManagerId = 123456789; /// default manager ID.
        ManagerPassword = "ABC123TRE678"; /// default manager password.
        CompanyAddress = "Ma'ase Khoshev 3,Jerusalem"; /// default company address.
        Latitude = 31.752241381842477; /// default company latitude.
        Longitude = 35.21676330421691; /// default company longitude.
        MaximumAirDistance = 100; /// default maximum air distance in km.
        AverageCarSpeed = 90; /// default average car speed in km/h.
        AverageMotorcycleSpeed = 100; /// default average motorcycle speed in km/h.
        AverageBikeSpeed = 30; /// default average bike speed in km/h.
        AverageLegSpeed = 5; /// default average leg speed in km/h.
        MaximumDeliveryTimeRange = TimeSpan.FromDays(10); /// default maximum delivery time range.
        RiskRange = TimeSpan.FromDays(5); /// default risk range.
        InactivityTimeRange = TimeSpan.FromDays(30); /// default inactivity time range.
    }
}