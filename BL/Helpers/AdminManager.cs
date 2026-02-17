using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Helpers;

/// <summary>
/// Internal BL manager for all Application's Configuration Variables and Clock logic policies.
/// Includes methods for updating and getting configuration and clock values,
/// and events for notifying observers on configuration and clock updates.
/// Also manages the system simulator thread and synchronization objects.
/// </summary>
internal static class AdminManager //stage 4
{
    #region Stage 4-7
    // Static reference to the DAL layer factory instance.
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4

    /// <summary>
    /// Property for providing current application's clock value for any BL class that may need it.
    /// This value is retrieved directly from the DAL configuration.
    /// </summary>
    internal static DateTime Now { get => s_dal.Config.Clock; } //stage 4

    // Event used to notify components when the configuration settings are updated.
    internal static event Action? ConfigUpdatedObservers; //stage 5 - for config update observers
    // Event used to notify components when the system clock is advanced.
    internal static event Action? ClockUpdatedObservers; //stage 5 - for clock update observers

    // Task object for running asynchronous periodic updates in stage 7.
    private static Task? _periodicTask = null; //stage 7

    /// <summary>
    /// Method to update application's clock from any BL class as may be required.
    /// After updating the clock, it triggers periodic BL updates and notifies observers.
    /// </summary>
    /// <param name="newClock">Updated clock value.</param>
    /// <exception cref="BO.BlProcessingException">Thrown when clock updating fails.</exception>
    internal static void UpdateClock(DateTime newClock) //stage 4-7
    {
        try
        {
            // 1. Record the old time and update the DAL configuration with the new time.
            var oldClock = s_dal.Config.Clock; //stage 4
            s_dal.Config.Clock = newClock; //stage 4

            // Add calls here to any logic method that should be called periodically,
            // after each clock update
            // for example, Periodic students' updates:
            // - Go through all students to update properties that are affected by the clock update
            // - (students become not active after 5 years etc.)

            // TO_DO: //stage 4
            // StudentManager.PeriodicStudentsUpdates(oldClock, newClock); //stage 4. to be removed in stage 7 and replaced as below

            // 2. Perform periodic updates based on the clock change (e.g., check for inactive couriers).
            _ = Task.Run(() => Helpers.CourierManager.UpdateInactiveCouriersActivity());

            //...

            // TO_DO: //stage 7
            // This is placeholder logic for running periodic updates asynchronously.
            // if (_periodicTask is null || _periodicTask.IsCompleted) //stage 7
            //     _periodicTask = Task.Run(() => StudentManager.PeriodicStudentsUpdates(oldClock, newClock));
            //...

            // 3. Notify all subscribed observers about the clock update.
            ClockUpdatedObservers?.Invoke(); //prepared for stage 5
        }
        /// <exception cref="BO.BlProcessingException">Thrown when clock updating fails.</exception>
        catch (Exception ex)
        {
            // Wrap any failure as a BL Processing Exception.
            throw new BO.BlProcessingException($"Failed to update the system clock. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Method for providing current configuration variables values for any BL class that may need it.
    /// Retrieves all configuration values from the DAL and maps them to a BO.Config object.
    /// </summary>
    /// <returns>A <see cref="BO.Config"/> object containing the current system configuration.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    internal static BO.Config GetConfig() //stage 4
    => new BO.Config()
    {
        // Assigning configuration variables to the configuration object from the DAL.
        Clock = s_dal.Config.Clock,

        ManagerId = s_dal.Config.ManagerId,
        // Password is hashed - cannot be decrypted, show masked value
        ManagerPassword = "••••••••••••",

        CompanyAddress = s_dal.Config.CompanyAddress,
        //Latitude = s_dal.Config.Latitude,
        //Longitude = s_dal.Config.Longitude,

        MaximumAirDistance = s_dal.Config.MaximumAirDistance,
        MaximumDeliveryTimeRange = s_dal.Config.MaximumDeliveryTimeRange,
        RiskRange = s_dal.Config.RiskRange,
        InactivityTimeRange = s_dal.Config.InactivityTimeRange,

        AverageCarSpeed = s_dal.Config.AverageCarSpeed,
        AverageMotorcycleSpeed = s_dal.Config.AverageMotorcycleSpeed,
        AverageBikeSpeed = s_dal.Config.AverageBikeSpeed,
        AverageLegSpeed = s_dal.Config.AverageLegSpeed,
    };

    /// <summary>
    /// Method for setting current configuration variables values.
    /// Updates the DAL configuration only if a value has changed and triggers an observer notification if any change occurred.
    /// </summary>
    /// <param name="configuration">The new <see cref="BO.Config"/> object containing updated values.</param>
    /// <exception cref="BO.BlProcessingException">Thrown when configuration setting fails.</exception>
    /// 
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    internal static void SetConfig(BO.Config configuration) //stage 4
    {
        try
        {
            bool configChanged = false; // stage 5

            // Configuration Update and Synchronization Logic
            // Iterates all configuration fields (ManagerId, Speeds, TimeRanges, etc.).
            // Updates the static DAL value only if the incoming BO value is different, 
            // and sets a flag if any change occurred to trigger an update notification (Observer pattern).

            // Manager Details & Clock
            // Check and update Manager ID.
            if (s_dal.Config.ManagerId != configuration.ManagerId)
            {
                s_dal.Config.ManagerId = configuration.ManagerId;
                configChanged = true;
            }

            // Check and update Manager Password.
            if (!string.IsNullOrEmpty(configuration.ManagerPassword) 
                && configuration.ManagerPassword != "••••••••••••")
            {
                // Only update if password is different from current AND not the masked placeholder
                if (s_dal.Config.ManagerPassword != configuration.ManagerPassword)
                {
                    // Check if the new password is plain text (doesn't contain ':')
                    // If plain text, encrypt it before storing
                    if (!configuration.ManagerPassword.Contains(':'))
                    {
                        s_dal.Config.ManagerPassword = Helpers.Tools.EncryptPassword(configuration.ManagerPassword);
                    }
                    else
                    {
                        // Already encrypted, store as-is
                        s_dal.Config.ManagerPassword = configuration.ManagerPassword;
                    }
                    configChanged = true;
                }
            }

            // Check and update Clock (should ideally use UpdateClock, but here it's part of the general config setting).
            if (s_dal.Config.Clock != configuration.Clock)
            {
                s_dal.Config.Clock = configuration.Clock;
                configChanged = true;
            }

            // Company Location and Coordinates
            // Check and update Company Address. If changed, recalculate coordinates.
            if (s_dal.Config.CompanyAddress != configuration.CompanyAddress)
            {
                s_dal.Config.CompanyAddress = configuration.CompanyAddress;
                Task.Run(async () =>
                {
                    try
                    {
                        var coords = await Helpers.Tools.CalculatingCoordinatesByAddress(configuration.CompanyAddress!);

                        lock (BlMutex)
                        {
                            s_dal.Config.Latitude = coords.Latitude;
                            s_dal.Config.Longitude = coords.Longitude;
                        }

                        ConfigUpdatedObservers?.Invoke();
                    }
                    catch { }
                });
                //(s_dal.Config.Latitude, s_dal.Config.Longitude) = Helpers.Tools.CalculatingCoordinatesByAddress(configuration.CompanyAddress!);
                configChanged = true;
            }

            // Check and update Maximum Air Distance.
            if (s_dal.Config.MaximumAirDistance != configuration.MaximumAirDistance)
            {
                s_dal.Config.MaximumAirDistance = configuration.MaximumAirDistance;
                configChanged = true;
            }

            // Average Speeds
            // Check and update Car Speed.
            if (s_dal.Config.AverageCarSpeed != configuration.AverageCarSpeed)
            {
                s_dal.Config.AverageCarSpeed = configuration.AverageCarSpeed;
                configChanged = true;
            }

            // Check and update Motorcycle Speed.
            if (s_dal.Config.AverageMotorcycleSpeed != configuration.AverageMotorcycleSpeed)
            {
                s_dal.Config.AverageMotorcycleSpeed = configuration.AverageMotorcycleSpeed;
                configChanged = true;
            }

            // Check and update Bike Speed.
            if (s_dal.Config.AverageBikeSpeed != configuration.AverageBikeSpeed)
            {
                s_dal.Config.AverageBikeSpeed = configuration.AverageBikeSpeed;
                configChanged = true;
            }

            // Check and update Leg Speed.
            if (s_dal.Config.AverageLegSpeed != configuration.AverageLegSpeed)
            {
                s_dal.Config.AverageLegSpeed = configuration.AverageLegSpeed;
                configChanged = true;
            }

            // Time Range Limits
            // Check and update Maximum Delivery Time Range.
            if (s_dal.Config.MaximumDeliveryTimeRange != configuration.MaximumDeliveryTimeRange)
            {
                s_dal.Config.MaximumDeliveryTimeRange = configuration.MaximumDeliveryTimeRange;
                configChanged = true;
            }

            // Check and update Risk Range.
            if (s_dal.Config.RiskRange != configuration.RiskRange)
            {
                s_dal.Config.RiskRange = configuration.RiskRange;
                configChanged = true;
            }

            // Check and update Inactivity Time Range.
            if (s_dal.Config.InactivityTimeRange != configuration.InactivityTimeRange)
            {
                s_dal.Config.InactivityTimeRange = configuration.InactivityTimeRange;
                configChanged = true;
            }

            // Calling all the observers of configuration update
            if (configChanged) // stage 5
                // Notify observers if any configuration setting was modified.
                ConfigUpdatedObservers?.Invoke(); // stage 5
        }
        /// <exception cref="BO.BlProcessingException">Thrown when configuration setting fails.</exception>
        catch (Exception ex)
        {
            // Wrap any failure as a BL Processing Exception.
            throw new BO.BlProcessingException($"Failed to set configuration. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Resets the database to its initial state, including clearing data and resetting configuration.
    /// </summary>
    /// <exception cref="BO.BlProcessingException">Thrown when database reset fails.</exception>
    internal static void ResetDB() //stage 4-7
    {
        try
        {
            // Use the BL Mutex to ensure exclusive access during the database operation.
            lock (BlMutex) //stage 7
            {
                // Delegate the reset operation to the DAL.
                s_dal.ResetDB(); //stage 4

                // Update the clock and configuration in the BL/PL to reflect the reset state.
                AdminManager.UpdateClock(AdminManager.Now); //stage 5 - needed since we want the label on Pl to be updated
                ConfigUpdatedObservers?.Invoke(); //stage 5 - needed to update PL 
            }
        }
        /// <exception cref="BO.BlProcessingException">Thrown when database reset fails.</exception>
        catch (Exception ex)
        {
            // Wrap any failure as a BL Processing Exception.
            throw new BO.BlProcessingException($"Failed to reset the database. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Initializes all data in the system using predetermined test data.
    /// </summary>
    /// <exception cref="BO.BlProcessingException">Thrown when database initialization fails.</exception>
    internal static void InitializeDB() //stage 4-7
    {
        try
        {
            // Use the BL Mutex to ensure exclusive access during the database operation.
            lock (BlMutex) //stage 7
            {
                // Delegate the initialization operation to the DAL test utilities.
                DalTest.Initialization.Do(); //stage 4

                //  Migrate all plain-text passwords to hashed passwords
                // This is a one-time operation that hashes any plain-text passwords in the database
                Tools.MigrateAllCourierPasswords();
                Tools.MigrateManagerPassword();

                // Update the clock and configuration in the BL/PL to reflect the new state.
                AdminManager.UpdateClock(AdminManager.Now);  //stage 5 - needed since we want the label on Pl to be updated           
                ConfigUpdatedObservers?.Invoke(); //stage 5 - needed for update the PL
            }
        }
        /// <exception cref="BO.BlProcessingException">Thrown when database initialization fails.</exception>
        catch (Exception ex)
        {
            // Wrap any failure as a BL Processing Exception.
            throw new BO.BlProcessingException($"BL Error: Database initialization failed. {ex.Message}");
        }
    }

    #endregion Stage 4-7

    //---------------------------------------------------------------------------------------------------------

    #region Stage 7 base

    /// <summary>      
    /// Mutex to use from BL methods to get mutual exclusion while the simulator is running.
    /// Used to synchronize access to shared resources across multiple threads.
    /// </summary>
    internal static readonly object BlMutex = new(); // BlMutex = s_dal; // This field is actually the same as s_dal - it is defined for readability of locks

    /// <summary>
    /// The thread dedicated to running the clock simulator.
    /// </summary>
    private static volatile Thread? s_thread;

    /// <summary>
    /// The Interval for clock updating (in minutes per second).
    /// Default value is 1, will be set on Start().
    /// </summary>
    private static int s_interval = 1;

    /// <summary>
    /// The flag that signals whether the simulator is running.
    /// </summary>
    private static volatile bool s_stop = false;

    /// <summary>
    /// Throws an exception if the simulation clock thread is currently running.
    /// Used to prevent modifying data during simulation.
    /// </summary>
    /// <exception cref="BO.BLTemporaryNotAvailableException">Thrown if the simulator thread is active.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                         
    public static void ThrowOnSimulatorIsRunning()
    {
        // Check if the simulator thread has been initialized and is active.
        if (s_thread is not null)
            throw new BO.BLTemporaryNotAvailableException("Cannot perform the operation since Simulator is running");
    }

    /// <summary>
    /// Starts the clock simulation thread with a specified time interval.
    /// </summary>
    /// <param name="interval">The number of minutes the clock should advance per second of real time.</param>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                         
    internal static void Start(int interval)
    {
        // Check if the simulator is already running to prevent double-starting.
        if (s_thread is null)
        {
            s_interval = interval;
            s_stop = false;
            // Initialize and start the new thread running the clockRunner method.
            s_thread = new(clockRunner) { Name = "ClockRunner" };
            s_thread.Start();
        }
    }

    /// <summary>
    /// Stops the clock simulation thread.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                         
    internal static void Stop()
    {
        // Check if the simulator thread is active.
        if (s_thread is not null)
        {
            // Set the stop flag to true, interrupting the clockRunner loop.
            s_stop = true;
            s_thread.Interrupt(); //awake a sleeping thread
            s_thread.Name = "ClockRunner stopped";
            s_thread = null;
        }
    }

    // Task for running any required asynchronous simulations.
    private static Task? _simulateTask = null;

    /// <summary>
    /// The main loop for the clock simulation thread. Advances the system clock periodically.
    /// </summary>
    private static void clockRunner()
    {
        // Loop runs until the stop flag is set to true.
        while (!s_stop)
        {
            // Advance the clock by the set interval.
            UpdateClock(Now.AddMinutes(s_interval));

            // TO_DO: //stage 7
            // Add calls here to any logic simulation that was required in stage 7
            // for example: course registration simulation
            if (_simulateTask is null || _simulateTask.IsCompleted)//stage 7
                _simulateTask = Task.Run(() => CourierManager.SimulateCourierActivityAsync());

            // etc...

            try
            {
                // Pause the thread for 1 second of real time.
                Thread.Sleep(1000); // 1 second
            }
            // Catch the interrupt signal used to stop the thread gracefully.
            catch (ThreadInterruptedException) { }
        }
    }

    #endregion Stage 7 base
}