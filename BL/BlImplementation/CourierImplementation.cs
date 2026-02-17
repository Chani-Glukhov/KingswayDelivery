using DalApi;
using Helpers;
using System;
using System.Collections.Generic;

namespace BlImplementation;

using BlApi;
using System.Threading.Tasks;

/// <summary>
/// Implementation of the <see cref="ICourier"/> interface, providing business logic
/// for managing courier and user operations.
/// </summary>
internal class CourierImplementation : ICourier
{
    /// <summary>
    /// Adds or removes observers for courier-related events.
    /// </summary>
    /// <param name="listObserver"></param>
    public void AddObserver(Action listObserver) =>
        CourierManager.Observers.AddListObserver(listObserver); //stage 5

    /// <summary>
    /// Adds an observer for a specific courier identified by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="observer"></param>
    public void AddObserver(int id, Action observer) =>
        CourierManager.Observers.AddObserver(id, observer); //stage 5

    /// <summary>
    /// Removes an observer for courier-related events.
    /// </summary>
    /// <param name="listObserver"></param>
    public void RemoveObserver(Action listObserver) =>
        CourierManager.Observers.RemoveListObserver(listObserver); //stage 5

    /// <summary>
    /// Removes an observer for a specific courier identified by ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="observer"></param>
    public void RemoveObserver(int id, Action observer) =>
        CourierManager.Observers.RemoveObserver(id, observer); //stage 5


    /// <summary>
    /// Authenticates a user based on their ID and password.
    /// </summary>
    /// <param name="requesterId">The ID of the user attempting to log in (must be 9 digits).</param>
    /// <param name="passwordOfUser">The password provided by the user.</param>
    /// <returns>The <see cref="BO.UserRole"/> of the authenticated user.</returns>
    /// <exception cref="BO.BlInvalidInputException">Thrown if the requester ID format is invalid or the password is incorrect.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the user ID does not exist in the system.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error during the login process.</exception>
    public BO.UserRole Login(int requesterId, string passwordOfUser)
    {
        try
        {
            // 1. Input validation: Check if the ID is within the expected range (9 digits).
            if ((requesterId <= 111111111 || (requesterId > 999999999)))
            {
                throw new BO.BlInvalidInputException("The requester ID is invalid (less than or equal to zero).");
            }

            // 2. Authentication: Verify the password against the stored hash.
            string storedHashedPassword = Helpers.Tools.GetUserPassword(requesterId);
            if (!Helpers.Tools.VerifyPassword(passwordOfUser, storedHashedPassword))
            {
                throw new BO.BlInvalidInputException("The password is incorrect.");
            }

            // 3. Success: Retrieve and return the user's role.
            return Helpers.Tools.GetUserRole(requesterId);
        }
        catch (BO.BlUserNotFoundException ex)
        {
            // Re-throw specific exception type for user not found errors.
            throw new BO.BlUserNotFoundException(ex.Message);
        }
        catch (BO.BlInvalidInputException)
        {
            // Re-throw specific exception for invalid input (e.g., password check failed).
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure
            throw new BO.BlProcessingException($"An unexpected error occurred during login. {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves a list of all couriers in the system, potentially filtered and sorted.
    /// Access is restricted to Managers.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the list (must be a Manager).</param>
    /// <param name="isActive">Optional filter: if true, returns only active couriers; if false, only inactive couriers; if null, returns all.</param>
    /// <param name="sortBy">Optional sorting parameter for the list.</param>
    /// <returns>An enumerable collection of <see cref="BO.CourierInList"/> objects.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a Manager.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if an error occurs while retrieving data from the DAL.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public IEnumerable<BO.CourierInList> ReadAllCouriers(int requesterId,
        BO.CourierInListFilterBy? filterBy = null,
        object? filterValue = null,
        BO.CourierInListSortBy? sortBy = null)
    {
        try
        {
            // 1. Authorization check: Ensure only Managers can access the full courier list.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
            {
                throw new BO.BlUnauthorizedAccessException("Only admins can access the list of couriers.");
            }

            // 2. Delegation: Get the filtered and sorted list from the helper/manager class.
            return Helpers.CourierManager.GetCourierList(filterBy, filterValue, sortBy);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception into a BL exception.
            throw new BO.BlDoesNotExistException($"Error retrieving courier list. {ex.Message}");
        }

        catch (BO.BlDoesNotExistException ex)
        {
            // Re-throw specific BL exception.
            throw;
        }
        catch (Exception ex)
        {
            // Wrap general technical failure
            throw new BO.BlProcessingException($"An unexpected error occurred while retrieving the courier list. {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves detailed information about a specific courier.
    /// Access is restricted to the courier themselves or a Manager.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the details.</param>
    /// <param name="courierId">The ID of the courier to retrieve.</param>
    /// <returns>A detailed <see cref="BO.Courier"/> object.</returns>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is neither the courier nor a Manager.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier does not exist.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the user (requester) does not exist.</exception>
    /// <exception cref="BO.BlInvalidInputException">Thrown if the input (e.g., ID format) is invalid.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public async Task<BO.Courier> ReadCourier(int requesterId, int courierId)
    {
        try
        {
            // 1. Authorization check: Allow Managers OR the courier themselves to read details.
            if (Helpers.Tools.GetUserRole(requesterId) != BO.UserRole.Manager && requesterId != courierId)
            {
                throw new BO.BlUnauthorizedAccessException("Not authorized to perform the operation.");
            }

            // 2. Delegation: Get the courier details.
            return await CourierManager.GetCourierDetails(courierId);
        }
        catch (BO.BlUnauthorizedAccessException)
        {
            throw;
        }
        catch (BO.BlUserNotFoundException)
        {
            throw;
        }
        catch (BO.BlDoesNotExistException ex)
        {
            throw;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception into a BL exception.
            throw new BO.BlDoesNotExistException(ex.Message);
        }

        catch (BO.BlInvalidInputException ex)
        {
            // Catch and rethrow internal BL exception
            throw new BO.BlInvalidInputException(ex.Message);
        }

        catch (Exception ex)
        {
            // Wrap general technical failure
            throw new BO.BlProcessingException($"Failed to retrieve courier details. {ex.Message}");
        }

    }

    /// <summary>
    /// Updates the details of an existing courier.
    /// </summary>
    /// <param name="requesterId">The ID of the user performing the update.</param>
    /// <param name="courierWithUpdateDetails">The <see cref="BO.Courier"/> object containing the ID and the updated details.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier or an associated entity (e.g., the requester) does not exist.</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the user (requester) does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the provided update data is invalid.</exception>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not authorized to perform the update.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public void UpdateCourier(int requesterId, BO.Courier courierWithUpdateDetails)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Delegation: Call the helper method to handle update logic and authorization checks.
            Helpers.CourierManager.UpdateCourierHelper(requesterId, courierWithUpdateDetails);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
            throw new BO.BlDoesNotExistException($"Courier {courierWithUpdateDetails.Id} not found. {ex.Message}");
        }

        catch (BO.BlDoesNotExistException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlDoesNotExistException(ex.Message);
        }

        catch (BO.BlUserNotFoundException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlUserNotFoundException(ex.Message);
        }

        catch (BO.BlInvalidDataException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlInvalidDataException(ex.Message);
        }

        catch (BO.BlUnauthorizedAccessException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }

        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException($"Failed to get speed by shipping type. {ex.Message}");
        }
    }

    /// <summary>
    /// Adds a new courier to the system.
    /// /// </summary>
    /// <param name="requesterId">The ID of the user requesting the creation (must be a Manager).</param>
    /// <param name="courier">The <see cref="BO.Courier"/> object containing the details of the new courier.</param>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown if a courier with the same ID already exists.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public void CreateCourier(int requesterId, BO.Courier courier)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Delegation: Call the helper method to handle creation logic and authorization checks.
            Helpers.CourierManager.CreateCourierHelper(requesterId, courier);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            // Wrap DAL exception for existing entity.
            throw new BO.BlAlreadyExistsException($"Courier with ID {courier.Id} already exists.", ex);
        }
        catch (BO.BlAlreadyExistsException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlAlreadyExistsException(ex.Message);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            // Re-throw authorization exception.
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlInvalidDataException ex)
        {
            // Re-throw validation errors (weak password, invalid email, etc.)
            throw new BO.BlInvalidDataException(ex.Message);
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException("Failed to create courier.", ex);
        }
    }

    /// <summary>
    /// Deletes a courier from the system.
    /// </summary>
    /// <param name="requesterId">The ID of the user requesting the deletion (must be a Manager).</param>
    /// <param name="courierId">The ID of the courier to delete.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier does not exist.</exception>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not authorized.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the courier is currently associated with active tasks (e.g., carrying an order).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for any unexpected internal error.</exception>
    public void DeleteCourier(int requesterId, int courierId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        try
        {
            // 1. Delegation: Call the helper method to handle deletion logic and authorization checks.
            Helpers.CourierManager.DeleteCourierHelper(requesterId, courierId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Wrap DAL exception for non-existence.
            throw new BO.BlDoesNotExistException($"Courier with ID {courierId} does not exist. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlInvalidDataException ex)
        {
            // Re-throw specific BL exception.
            throw new BO.BlInvalidDataException(ex.Message);
        }
        catch (Exception ex)
        {
            // Wrap general technical failure.
            throw new BO.BlProcessingException("Failed to delete courier.", ex);
        }
    }
}
