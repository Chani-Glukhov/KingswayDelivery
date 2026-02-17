using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

/// <summary>
/// Interface for administrative operations in the system.
/// Provides functionality for database management, clock control,
/// and configuration handling.
/// </summary>
public interface IAdmin
{
    /// <summary>
    /// Adds an observer for configuration changes.
    /// </summary>
    /// <param name="configObserver"></param>
    void AddConfigObserver(Action configObserver);

    /// <summary>
    /// Removes an observer for configuration changes.
    /// </summary>
    /// <param name="configObserver"></param>
    void RemoveConfigObserver(Action configObserver);

    /// <summary>
    /// Adds an observer for clock changes.
    /// </summary>
    /// <param name="clockObserver"></param>
    void AddClockObserver(Action clockObserver);

    /// <summary>
    /// Removes an observer for clock changes.
    /// </summary>
    /// <param name="clockObserver"></param>
    void RemoveClockObserver(Action clockObserver);

    /// <summary>
    /// Resets the database to its initial empty state.
    /// Should remove all existing data and recreate basic structures.
    /// </summary>
    void ResetDB();

    /// <summary>
    /// Initializes the database with initial seeded data.
    /// Used in development and testing environments.
    /// </summary>
    void InitializeDB();

    /// <summary>
    /// Retrieves the current system clock time as maintained by the admin layer.
    /// </summary>
    /// <returns>The current system DateTime.</returns>
    DateTime GetClock();

    /// <summary>
    /// Advances the system clock by a specified time unit.
    /// The method calculates the new time based on the current clock
    /// and sends the updated time to AdminManager.UpdateClock().
    /// </summary>
    /// <param name="unit">The unit of time to advance (minute, hour, day, month, year).</param>
    void ForwardClock(BO.TimeUnit unit);

    /// <summary>
    /// Retrieves the current system configuration values as a BO.Config object.
    /// Only configuration fields relevant to the UI should be returned.
    /// </summary>
    /// <returns>A BO.Config object containing configuration values.</returns>
    BO.Config GetConfig();

    /// <summary>
    /// Updates the system configuration based on the given BO.Config object.
    /// Only UI-provided configuration values should be modified.
    /// </summary>
    /// <param name="config">A BO.Config object containing the updated configuration values.</param>
    void SetConfig(BO.Config config);

    /// <summary>
    /// Starts the simulator with the specified interval in milliseconds.
    /// </summary>
    void StartSimulator(int interval);

    /// <summary>
    /// Stops the simulator.
    /// </summary>
    void StopSimulator();

}

