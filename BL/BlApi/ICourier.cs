using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

/// <summary>
/// Interface for courier operations.
/// Provides login, listing, reading, creating, updating, and deleting couriers.
/// All operations include permission checks.
/// </summary>
public interface ICourier : IObservable 
{
    /// <summary>
    /// Authenticates a user by ID and password and returns the user's role.
    /// Used when a user attempts to log into the system.
    /// </summary>
    /// <param name="id">The ID of the user attempting to log in.</param>
    /// <param name="passwordOfUser">The password provided by the user.</param>
    /// <returns>The role of the user (admin or courier).</returns>
    BO.UserRole Login(int requesterId, string passwordOfUser);

    /// <summary>
    /// Reads all couriers with optional filtering and sorting.
    /// </summary>
    /// <param name="requesterId">ID of the user requesting the list (permission check).</param>
    /// <param name="isActive">
    /// Optional filter: 
    /// true = active couriers only, 
    /// false = inactive couriers only, 
    /// null = no filtering.
    /// </param>
    /// <param name="sortBy">Optional sorting field for the courier list.</param>
    /// <returns>A collection of courier list objects.</returns>
    IEnumerable<BO.CourierInList> ReadAllCouriers(int requesterId, BO.CourierInListFilterBy? filterBy = null, object? filterValue = null, BO.CourierInListSortBy? sortBy = null);
    /// <summary>
    /// Reads a courier's full details by ID.
    /// Fails if the requester does not have permission.
    /// </summary>
    /// <param name="requesterId">ID of the user requesting the courier details.</param>
    /// <param name="courierId">The courier ID whose details are requested.</param>
    /// <returns>A BO.Courier object containing full courier details.</returns>
    Task<BO.Courier> ReadCourier(int requesterId, int courierId);

    /// <summary>
    /// Updates an existing courier's details.
    /// Performs permission validation and business rule checks.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the update.</param>
    /// <param name="courierWithUpdateDetails">A courier object containing the updated details.</param>
    void UpdateCourier(int requesterId, BO.Courier courierWithUpdateDetails);

    /// <summary>
    /// Deletes a courier if deletion rules allow it.
    /// The deletion requires permission and validation that the courier
    /// is not currently handling or has never handled any deliveries.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the deletion.</param>
    /// <param name="courierId">The ID of the courier to delete.</param>
    void DeleteCourier(int requesterId, int courierId);

    /// <summary>
    /// Creates a new courier in the system.
    /// Requires permission checks and validation of the courier data.
    /// </summary>
    /// <param name="requesterId">ID of the user performing the creation.</param>
    /// <param name="courier">A new courier object to add to the system.</param>
    void CreateCourier(int requesterId, BO.Courier courier);
}
