using Helpers;
using BO;
using BlApi;
namespace BlImplementation;


/// <summary>
/// Implementation of the <see cref="IAdmin"/> interface.
/// Provides administrative operations such as database management,
/// system clock control, and configuration handling.
/// </summary>
internal class AdminImplementation : IAdmin
{
    /// <summary>
    /// Adds an observer for clock changes.
    /// </summary>
    /// <param name="clockObserver"></param>
    public void AddClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers += clockObserver;

    /// <summary>
    /// Removes an observer for clock changes.
    /// </summary>
    /// <param name="clockObserver"></param>
    public void RemoveClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers -= clockObserver;

    /// <summary>
    /// Adds an observer for configuration changes.
    /// </summary>
    /// <param name="configObserver"></param>
    public void AddConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers += configObserver;

    /// <summary>
    /// Removes an observer for configuration changes.
    /// </summary>
    /// <param name="configObserver"></param>
    public void RemoveConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers -= configObserver;

    /// <summary>
    /// Resets the database to its initial empty state.
    /// Delegates the operation to AdminManager.ResetDB().
    /// </summary>
    /// <exception cref="BO.BlProcessingException">Thrown if the database reset operation fails.</exception>
    public void ResetDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7

        try
        {
            AdminManager.ResetDB();
        }
        catch (Exception ex)
        {

            throw new BO.BlProcessingException($"Failed to reset the database. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Initializes the database with initial seeded data.
    /// Delegates the operation to AdminManager.InitializeDB().
    /// </summary>
    /// <exception cref="BO.BlProcessingException">Thrown if the database initialization operation fails.</exception>
    public void InitializeDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            AdminManager.InitializeDB();
        }
        catch (Exception ex)
        {

            throw new BO.BlProcessingException($"Failed to initialize the database. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves the current system clock time.
    /// </summary>
    /// <returns>The current <see cref="DateTime"/> according to the system clock.</returns>
    public DateTime GetClock()
    {
        return AdminManager.Now;
    }

    /// <summary>
    /// Advances the system clock by one unit of the specified type.
    /// Uses a switch statement to add the correct time increment.
    /// </summary>
    /// <param name="unit">The unit of time to advance (<see cref="TimeUnit"/>: Minute, Hour, Day, Month, Year).</param>
    /// <exception cref="BO.BlProcessingException">Thrown if the clock update operation fails.</exception>
    public void ForwardClock(TimeUnit unit)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            DateTime currentTime = AdminManager.Now;

            DateTime updatedTime = unit switch
            {
                BO.TimeUnit.Minute => currentTime.AddMinutes(1),
                BO.TimeUnit.Hour => currentTime.AddHours(1),
                BO.TimeUnit.Day => currentTime.AddDays(1),
                BO.TimeUnit.Month => currentTime.AddMonths(1),
                BO.TimeUnit.Year => currentTime.AddYears(1),
                _ => currentTime
            };

            AdminManager.UpdateClock(updatedTime);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to forward the clock. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves the current configuration values.
    /// Delegates to AdminManager.GetConfig().
    /// </summary>
    /// <returns>A <see cref="Config"/> object containing current system configuration settings.</returns>
    public Config GetConfig()
    {
        return AdminManager.GetConfig();
    }

    /// <summary>
    /// Updates the system configuration based on the provided <see cref="BO.Config"/> object.
    /// Performs validation on time ranges, speeds, and geographical coordinates before saving.
    /// </summary>
    /// <param name="config">A <see cref="Config"/> object containing the configuration values to update.</param>
    /// <exception cref="BO.BlInvalidInputException">Thrown if any configuration value (e.g., non-positive speed, invalid coordinate range) is invalid.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown if an underlying error occurs while trying to save the configuration.</exception>
    public void SetConfig(Config config)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Validate time ranges (must be positive)

            if (config.Clock < DateTime.MinValue || config.Clock > DateTime.MaxValue)
            {
                throw new BO.BlInvalidInputException("Clock must be a valid date and time.");
            }
            if (config.MaximumDeliveryTimeRange.TotalSeconds <= 0)
            {
                throw new BO.BlInvalidInputException("Maximum delivery time (MaximumDeliveryTimeRange) must be a positive duration.");
            }
            if (config.RiskRange.TotalSeconds <= 0)
            {
                throw new BO.BlInvalidInputException("Risk range (RiskRange) must be a positive duration.");
            }
            if (config.InactivityTimeRange.TotalSeconds <= 0)
            {
                throw new BO.BlInvalidInputException("Inactivity time range (InactivityTimeRange) must be a positive duration.");
            }
            // Ensure risk range is smaller than the maximum delivery range
            if (config.RiskRange >= config.MaximumDeliveryTimeRange)
            {
                throw new BO.BlInvalidInputException("Risk range must be strictly smaller than the Maximum Delivery Time Range.");
            }

            // 2. Validate average speeds (must be positive)
            if (config.AverageCarSpeed <= 0)
            {
                throw new BO.BlInvalidInputException("Average car speed must be a positive value.");
            }
            if (config.AverageMotorcycleSpeed <= 0)
            {
                throw new BO.BlInvalidInputException("Average motorcycle speed must be a positive value.");
            }
            if (config.AverageBikeSpeed <= 0)
            {
                throw new BO.BlInvalidInputException("Average bike speed must be a positive value.");
            }
            if (config.AverageLegSpeed <= 0)
            {
                throw new BO.BlInvalidInputException("Average foot speed must be a positive value.");
            }
            // Validate maximum air distance (if set, must be positive)
            if (config.MaximumAirDistance.HasValue && config.MaximumAirDistance.Value <= 0)
            {
                throw new BO.BlInvalidInputException("Maximum air distance must be a positive number.");
            }

            //validate  for manager ID to be 9-digit number
            if (config.ManagerId < 100000000 || config.ManagerId > 999999999)
            {
                throw new BO.BlInvalidInputException("Manager ID must be a 9-digit number.");
            }

            // Only validate manager password if a new password was provided by the UI
            // AdminManager.GetConfig() returns a masked value ("************") and MainWindow
            // clears the bound password when not changed, so skip validation for empty/masked.
            if (!string.IsNullOrEmpty(config.ManagerPassword) && config.ManagerPassword != "••••••••••••")
            {
                if (!Tools.IsStrongPassword(config.ManagerPassword))
                    throw new BO.BlInvalidInputException("Manager password must meet complexity requirements.");
            }
            AdminManager.SetConfig(config);
        }
        catch (BO.BlInvalidInputException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to set configuration. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Starts the simulator with the specified interval.
    /// </summary>
    public void StartSimulator(int interval)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        AdminManager.Start(interval); 
    }

    /// <summary>
    /// Stops the simulator.
    /// </summary>
    public void StopSimulator()
    => AdminManager.Stop();
}