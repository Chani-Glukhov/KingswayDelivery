using BO;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;

/// <summary>
/// Holds all helper methods for logical operations
/// concerning Couriers within the Business Logic (BL) layer.
/// </summary>
internal static class CourierManager
{
    /// <summary>
    /// observer manager for courier entities
    /// </summary>
    internal static ObserverManager Observers = new(); //stage 5 

    /// <summary>
    /// Provides access to the data store (DAL) operations using the Factory method.
    /// This is how the BL layer reads and writes data.
    /// </summary>
    private static IDal s_dal = Factory.Get;

    private static readonly Random s_rand = new(); //stage 7
    private static readonly AsyncMutex s_simulationMutex = new(); //stage 7


    /// <summary>
    /// Async mutex to prevent overlapping periodic updates.
    /// </summary>
    private static readonly AsyncMutex s_periodicMutex = new(); // stage 7

    /// <summary>
    /// Periodically checks all active couriers and sets them to inactive if they have not
    /// completed any delivery within the defined inactivity time range (from configuration).
    /// This method is designed to be called by a clock mechanism (e.g., AdminManager).
    /// Couriers with an open (active) delivery are never marked as inactive.
    /// </summary>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if an error occurs while reading the DAL configuration or data.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected general errors during the update process.</exception>
    internal static void UpdateInactiveCouriersActivity()
    {
        if (s_periodicMutex.CheckAndSetInProgress())
            return;

        try
        {
            DateTime inactiveThreshold;
            DateTime currentClock;
            List<DO.Delivery> deliveries;
            List<DO.Courier> couriers;

            lock (AdminManager.BlMutex)
            {
                inactiveThreshold = AdminManager.Now - s_dal.Config.InactivityTimeRange;
                currentClock = s_dal.Config.Clock;
                deliveries = s_dal.Delivery.ReadAll().ToList();
                couriers = s_dal.Courier.ReadAll(d => d.IsActive == true).ToList();
            }

            // LINQ Query Syntax: Find inactive couriers
            var inactiveCouriers =
              from courier in couriers // Iterate over currently active couriers
              let hasAnyDelivery = deliveries.Any(d => d.CourierId == courier.Id)
              // Check if courier has an OPEN delivery (started but not ended)
              let hasOpenDelivery = deliveries.Any(d => d.CourierId == courier.Id && d.DeliveryEndTime == null)
              let lastDeliveryTime = deliveries
                .Where(d => d.CourierId == courier.Id && d.DeliveryEndTime.HasValue)
                .Select(d => d.DeliveryEndTime ?? s_dal.Config.Clock)
                .DefaultIfEmpty(courier.TimeStartWork) // Use courier's start time instead of MinValue
                .Max()
              // Filter: Find couriers that should be marked INACTIVE
              // NEVER mark inactive if courier has an open delivery!
              // Case 1: NO deliveries at all → INACTIVE
              // Case 2: Has deliveries but last one is OLD (before threshold) AND no open delivery → INACTIVE
              where !hasOpenDelivery && (!hasAnyDelivery || lastDeliveryTime < inactiveThreshold)
              select courier; // Select the Courier DO

            // LINQ Method Syntax #2 & #3 (Select and ToList)
            // Create new DO objects with IsActive set to false (Mapping/Transformation)
            List<DO.Courier> couriersToUpdate = inactiveCouriers
                .Select(c => // Lambda expression used for mapping
                            {
                                // LINQ Query Syntax: Select New (Creating a new DO object with updated status)
                                return new DO.Courier
                                {
                                    // Copy all existing fields
                                    Id = c.Id,
                                    Name = c.Name,
                                    TimeStartWork = c.TimeStartWork,
                                    Phone = c.Phone,
                                    Email = c.Email,
                                    Password = c.Password,
                                    MaxDistance = c.MaxDistance,
                                    ShippingType = c.ShippingType,

                                    // Set the status to Inactive
                                    IsActive = false,
                                };
                            })
                .ToList();

            // Update DAL: Iterating over the list to perform the required action (Update)
            // (foreach is used because Update is a side-effect/action, not a LINQ query)
            foreach (var courierDo in couriersToUpdate)
            {
                lock (AdminManager.BlMutex)
                    s_dal.Courier.Update(courierDo);
                // Notify observers about the specific courier update
                Observers.NotifyItemUpdated(courierDo.Id);
            }
            // Notify observers if any couriers were updated
            if (couriersToUpdate.Any())
            {
                Observers.NotifyListUpdated();
            }
        }
        /// catch specific DAL exceptions and wrap them in BL exceptions
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Error during periodic update of courier activity. {ex.Message}");
        }
        /// catch general exceptions
        catch (Exception ex)
        {
            // Handle general technical failure during a background process
            throw new BO.BlProcessingException($"An unexpected error occurred during the periodic courier inactivity update.{ex.Message}");
        }
        finally
        {
            s_periodicMutex.UnsetInProgress();
        }
    }


    /// <summary>
    /// Gets a list of couriers, optionally filtered by activity status and sorted by a specified field.
    /// </summary>
    /// <param name="isActive">Optional filter: if true/false, only active/inactive couriers are returned. If null, all are returned.</param>
    /// <param name="sortBy">Optional sorting criteria for the returned list.</param>
    /// <returns>An enumerable collection of <see cref="BO.CourierInList"/> objects.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the underlying data objects do not exist.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during processing.</exception>
    internal static IEnumerable<BO.CourierInList> GetCourierList(
            BO.CourierInListFilterBy? filterBy,
            object? filterValue,
            BO.CourierInListSortBy? sortBy)
    {
        try
        {
            // 1. Define a variable to hold the final result list
            List<BO.CourierInList> finalResult;

            // 2. Use a lock only around the data retrieval and list construction
            lock (AdminManager.BlMutex) // stage 7
            {
                // The query itself was left exactly as before.
                // Only .ToList() was added at the end so the lock
                // actually protects the DAL access at this moment.
                finalResult = (from courier in s_dal.Courier.ReadAll()

                                   // Read all deliveries for the current courier
                               let courierDeliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courier.Id)

                               // Find the active delivery (started but not yet completed)
                               let activeDelivery = courierDeliveries.FirstOrDefault(
                                   d => d.DeliveryStartTime != null && d.DeliveryEndTime == null)

                               // Build the BO.CourierInList object
                               select new BO.CourierInList
                               {
                                   Id = courier.Id,
                                   FullName = courier.Name,
                                   IsActive = courier.IsActive,
                                   TypeOfShipping = (BO.Shipping)courier.ShippingType,
                                   TimeStartWork = courier.TimeStartWork,
                                   TotalOrdersDeliveredOnTime = GetTotalDeliveredOnTime(courier.Id),
                                   TotalOrdersDeliveredLate = GetTotalDeliveredLate(courier.Id),
                                   ActiveOrderId = GetActiveOrderId(courier.Id)
                               }).ToList();
            }

            // 3. Filtering and sorting are performed on the in-memory list (finalResult),
            //    outside of the lock
            var boList = finalResult.AsEnumerable();

            // Apply filtering if requested
            if (filterBy != null && filterValue != null)
            {
                boList = ApplyCourierFilter(boList, filterBy.Value, filterValue);
            }

            // Apply sorting (default sorting is by Id)
            boList = sortBy == null
                ? boList.OrderBy(c => c.Id)
                : ApplyCourierSort(boList, sortBy.Value);

            return boList;
        }
        catch (Exception ex)
        {
            // Wrap any exception in a BL processing exception
            throw new BO.BlProcessingException($"Error generating courier list: {ex.Message}");
        }
    }


    /// <summary>
    /// Applies a filter to a collection of CourierInList items based on the given filter type and value.
    /// </summary>
    /// <param name="list">The list of couriers to filter.</param>
    /// <param name="filterBy">The type of filter to apply.</param>
    /// <param name="filterValue">The value used for filtering.</param>
    /// <returns>A filtered collection of couriers.</returns>
    private static IEnumerable<BO.CourierInList> ApplyCourierFilter(IEnumerable<BO.CourierInList> list, BO.CourierInListFilterBy filterBy, object filterValue)
    {
        return filterBy switch
        {
            BO.CourierInListFilterBy.TypeOfShipping => list.Where(c => c.TypeOfShipping == (BO.Shipping)filterValue),
            BO.CourierInListFilterBy.IsActive => list.Where(c => c.IsActive == (bool)filterValue),
            _ => list
        };
    }

    /// <summary>
    /// Sorts a collection of CourierInList items according to the selected sorting option.
    /// </summary>
    /// <param name="list">The list of couriers to sort.</param>
    /// <param name="sortBy">The sorting criteria.</param>
    /// <returns>A sorted collection of couriers.</returns>
    private static IEnumerable<BO.CourierInList> ApplyCourierSort(IEnumerable<BO.CourierInList> list, BO.CourierInListSortBy sortBy)
    {
        return sortBy switch
        {
            BO.CourierInListSortBy.Id => list.OrderBy(c => c.Id),
            BO.CourierInListSortBy.Name => list.OrderBy(c => c.FullName),
            BO.CourierInListSortBy.IsActive => list.OrderByDescending(c => c.IsActive),
            BO.CourierInListSortBy.DeliveryType => list.OrderBy(c => c.TypeOfShipping),
            BO.CourierInListSortBy.StartWorkingDate => list.OrderBy(c => c.TimeStartWork),
            BO.CourierInListSortBy.DeliveredOnTime => list.OrderByDescending(c => c.TotalOrdersDeliveredOnTime),
            BO.CourierInListSortBy.DeliveredLate => list.OrderByDescending(c => c.TotalOrdersDeliveredLate),
            _ => list.OrderBy(c => c.Id)
        };
    }


    /// <summary>
    /// Calculates the total number of orders delivered on time by a specific courier.
    /// An order is considered "on time" if the total delivery duration is within <c>MaximumDeliveryTimeRange</c>.
    /// </summary>
    /// <param name="courierId">The ID of the courier.</param>
    /// <returns>The count of on-time deliveries.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if an underlying order or delivery is not found (e.g., during Order.Read).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for general technical failures.</exception>
    internal static int GetTotalDeliveredOnTime(int courierId)
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                /// Get all deliveries for the specified courier that were completed (regardless of status)
                return s_dal.Delivery.ReadAll(d => d.CourierId == courierId &&
        d.DeliveryEndTime.HasValue && // Delivery has ended (regardless of status)
                                      // The condition for "on time" is: DeliveryEndTime - TimeOpenOrder <= MaxDeliveryTime
 (d.DeliveryEndTime - s_dal.Order.Read(d.OrderId)!.TimeOpenOrder <= s_dal.Config.MaximumDeliveryTimeRange))
          .Count();
            }
        }
        /// Catch specific DAL exceptions and wrap them in BL exceptions
        catch (DO.DalDoesNotExistException ex)
        {
            // Thrown if Order.Read fails inside the LINQ expression
            throw new BO.BlDoesNotExistException($"Error reading delivery data for courier {courierId}. {ex.Message}");
        }
        /// catch general exceptions
        catch (Exception ex)
        {
            // Wrap general failure
            throw new BO.BlProcessingException($"Failed to calculate delivered on time count for courier {courierId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates the total number of orders delivered late by a specific courier.
    /// An order is considered "late" if the total delivery duration exceeds <c>MaximumDeliveryTimeRange</c>.
    /// </summary>
    /// <param name="courierId">The ID of the courier.</param>
    /// <returns>The count of late deliveries.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if an underlying order or delivery is not found (e.g., during Order.Read).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for general technical failures.</exception>
    internal static int GetTotalDeliveredLate(int courierId)
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                /// return all the deliveries for the specified courier that were late (regardless of completion status)
                return s_dal.Delivery.ReadAll(d => d.CourierId == courierId &&
                d.DeliveryEndTime.HasValue && // Delivery has ended (regardless of status)
                                              // The condition for "late" is: DeliveryEndTime - TimeOpenOrder > MaxDeliveryTime
           (d.DeliveryEndTime - s_dal.Order.Read(d.OrderId)!.TimeOpenOrder > s_dal.Config.MaximumDeliveryTimeRange))
                 .Count();
            }
        }
        /// Catch specific DAL exceptions and wrap them in BL exceptions
        catch (DO.DalDoesNotExistException ex)
        {
            // Thrown if Order.Read fails inside the LINQ expression
            throw new BO.BlDoesNotExistException($"Error reading delivery data for courier {courierId}. {ex.Message}");
        }
        /// catch general exceptions
        catch (Exception ex)
        {
            // Wrap general failure
            throw new BO.BlProcessingException($"Failed to calculate delivered on time count for courier {courierId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the ID of the order currently being handled by the courier (if any).
    /// A delivery is considered active if it has no <c>DeliveryEndTime</c>.
    /// </summary>
    /// <param name="courierId">The ID of the courier.</param>
    /// <returns>The ID of the active order, or null if no order is active.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if an underlying order is not found (e.g., during Order.Read).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for general technical failures.</exception>
    internal static int? GetActiveOrderId(int courierId)
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                // Find all deliveries for the courier that are not yet finished
                // Filter: only consider deliveries for this courier where DeliveryEndTime is null (still in progress)
                return s_dal.Delivery.ReadAll(d => d.CourierId == courierId && !d.DeliveryEndTime.HasValue)
      // Map the delivery object to the Order ID
      .Select(d => (int?)s_dal.Order.Read(d.OrderId).Id)
  // Return the ID of the first (or only) active order
  .FirstOrDefault();
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Thrown if Order.Read fails inside the LINQ expression
            throw new BO.BlDoesNotExistException($"Error reading delivery data for courier {courierId}. {ex.Message}");
        }
        catch (Exception ex)
        {
            // Wrap general failure
            throw new BO.BlProcessingException($"Failed to get active order ID for courier {courierId}. {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the full details of a specific courier, including their active delivery (if any).
    /// </summary>
    /// <param name="courierId">The ID of the courier.</param>
    /// <returns>A <see cref="BO.Courier"/> object with complete details.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier or related data is not found in the DAL.</exception>
    /// <exception cref="BO.BlInvalidInputException">Thrown for invalid input data.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for general technical failures.</exception>

    internal static async Task<BO.Courier> GetCourierDetails(int courierId)
    {
        try
        {
            DO.Courier? doCourier;
            DO.Delivery? activeDelivery;

            lock (AdminManager.BlMutex)
            {
                // Read the courier from DAL
                doCourier = s_dal.Courier.Read(courierId);

                // Find the most recent active delivery (where DeliveryEndTime is null AND CompletionStatus is null)
                // — require both to be null so deliveries that were "cancelled" (CompletionStatus == CancelledByCustomer)
                // or otherwise closed don't show as in-progress.
                activeDelivery = s_dal.Delivery
                    .ReadAll(d => d.CourierId == courierId && d.DeliveryEndTime == null && d.CompletionStatus == null)
                    .OrderByDescending(d => d.DeliveryStartTime)
                    .FirstOrDefault();
            }

            if (doCourier == null)
                throw new BO.BlDoesNotExistException("the courier does not exist");


            DO.Order? doOrder = null;
            DateTime expectedTime = DateTime.MinValue;

            if (activeDelivery != null)
            {
                lock (AdminManager.BlMutex)
                    // Get the associated order details if a delivery is active
                    doOrder = s_dal.Order.Read(activeDelivery.OrderId);
            }

            if (doOrder != null)
            {
                var expectedTimeResult = await Helpers.OrderManager.GetExpectedDeliveryTime(doOrder.Id);
                expectedTime = expectedTimeResult ?? DateTime.MinValue;
            }

            double configLat, configLon;
            TimeSpan maxDeliveryTime;
            lock (AdminManager.BlMutex)
            {
                configLat = s_dal.Config.Latitude ?? 0.0;
                configLon = s_dal.Config.Longitude ?? 0.0;
                maxDeliveryTime = s_dal.Config.MaximumDeliveryTimeRange;
            }

            // Map DO to BO.Courier and include OrderInProgress details if applicable
            return new BO.Courier
            {
                Id = doCourier.Id,
                FullName = doCourier.Name,
                PhoneNumber = doCourier.Phone,
                Email = doCourier.Email,
                Password = "••••••••••••",
                IsActive = doCourier.IsActive,
                MaxDisToDelivery = doCourier.MaxDistance,
                TypeOfshipping = (BO.Shipping)doCourier.ShippingType,
                TimeStartWork = doCourier.TimeStartWork,
                TotalOrdersDeliveredOnTime = GetTotalDeliveredOnTime(doCourier.Id),
                TotalOrdersDeliveredNotInTime = GetTotalDeliveredLate(doCourier.Id),
                OrderHandledByCourier = activeDelivery != null && doOrder != null ? new BO.OrderInProgress
                {
                    DeliveryId = activeDelivery.Id,
                    OrderId = activeDelivery.OrderId,
                    Type = (BO.OrderType)(doOrder.TypeOfTheOrder),
                    Description = doOrder.Description,
                    AddressOfOrder = doOrder.Address,
                    AirDistance = Helpers.Tools.AirDistanceKm(doOrder.Latitude, doOrder.Longitude, configLat, configLon),
                    RealDistance = await Helpers.Tools.GetActualRoadDistanceKmAsync(doOrder.Latitude, doOrder.Longitude, doCourier.ShippingType),
                    CustomerName = doOrder.CustomerName,
                    CustomerPhone = doOrder.CustomerPhone,
                    TimeOpenOrder = doOrder.TimeOpenOrder,
                    TimeDeliveryStarted = activeDelivery.DeliveryStartTime,
                    ExpectedDeliveryTime = expectedTime,
                    MaximumAllowedTime = doOrder.TimeOpenOrder.Add(maxDeliveryTime),
                    OrderStatus = OrderManager.GetOrderStatus(doOrder.Id),
                    ScheduleStatus = OrderManager.GetOrderScheduleStatus(doOrder.Id),
                    RemainingTime = Helpers.OrderManager.GetRemainingTime(activeDelivery.OrderId)
                } : null
            };
        }
        /// catch specific DAL exceptions and wrap them in BL exceptions
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (BO.BlDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (BO.BlInvalidInputException ex)
        {
            throw new BO.BlInvalidInputException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to retrieve courier details. {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the average speed in km/h for a given shipping type from the configuration.
    /// </summary>
    /// <param name="type">The shipping type (<see cref="BO.Shipping.Car"/>, <see cref="BO.Shipping.Motorcycle"/>, <see cref="BO.Shipping.Bike"/>, <see cref="BO.Shipping.Leg"/>).</param>
    /// <returns>The average speed in kilometers per hour.</returns>
    /// <exception cref="BO.BlInvalidInputException">Thrown if the shipping type is unknown.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for general technical failures.</exception>
    internal static double GetSpeedByShippingType(DO.Shipping type)
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                /// Return the average speed based on the shipping type
                return type switch
                {
                    DO.Shipping.Car => s_dal.Config.AverageCarSpeed,
                    DO.Shipping.Motorcycle => s_dal.Config.AverageMotorcycleSpeed,
                    DO.Shipping.Bike => s_dal.Config.AverageBikeSpeed,
                    DO.Shipping.Leg => s_dal.Config.AverageLegSpeed,
                    _ => throw new BO.BlInvalidInputException($"Unknown shipping type {type}")/// throw if its unknown shipping type
                };
            }
        }
        /// catch specific BL exceptions
        catch (BO.BlInvalidInputException ex)
        {
            throw new BO.BlInvalidInputException(ex.Message);
        }
        /// catch general exceptions
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to get speed by shipping type. {ex.Message}");
        }
    }

    /// <summary>
    /// Updates the details of an existing courier.
    /// Access is restricted: only the manager or the courier themselves can update their details.
    /// The 'IsActive' status can only be changed by a manager.
    /// </summary>
    /// <param name="requesterId">The ID of the user attempting the update (for authorization check).</param>
    /// <param name="courierWithUpdateDetails">A <see cref="BO.Courier"/> object containing the new data.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier is not found.</exception>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is neither the courier nor a manager.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the updated data fields are invalid (e.g., weak password, inconsistent activity status).</exception>
    /// <exception cref="BO.BlUserNotFoundException">Thrown if the requester ID is not found (when calling <c>GetUserRole</c>).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for general technical failures.</exception>
    internal static void UpdateCourierHelper(int requesterId, BO.Courier courierWithUpdateDetails)
    {
        try
        {
           
            /// Read the existing courier details from DAL
            DO.Courier? existing;

            // 2. lock around DAL read
            lock (AdminManager.BlMutex)
                existing = s_dal.Courier.Read(courierWithUpdateDetails.Id);

            if (existing == null)
            {
                throw new BO.BlDoesNotExistException($"Courier {courierWithUpdateDetails.Id} not found.");
            }

            /// Determine if the requester is a manager
            bool isManager = Helpers.Tools.GetUserRole(requesterId) == BO.UserRole.Manager;

            /// Check authorization: only the manager or the courier themselves can update details
            bool authorized = isManager || (requesterId == courierWithUpdateDetails.Id);

            if (!authorized)
            {
                throw new BO.BlUnauthorizedAccessException("Only the manager or the courier themselves can update courier details.");
            }
            /// the new activity status if for default the existing status
            bool newIsActive = existing.IsActive;
            /// just in case the courier is not handling an order
            if (courierWithUpdateDetails.OrderHandledByCourier == null)
            {  // Only a manager can change the 'IsActive' status, otherwise keep the existing status
                newIsActive = isManager ? courierWithUpdateDetails.IsActive : existing.IsActive;
            }
            else
            {
                // If the courier has an active delivery, they cannot be set to inactive
                if (!courierWithUpdateDetails.IsActive)
                {
                    throw new BO.BlInvalidDataException("Cannot update courier to inactive while they have an active delivery.");
                }
            }

            // Determine the password to use (BEFORE encryption, for validation)
            // If empty - keep existing; otherwise use the new one
            string passwordForValidation = string.IsNullOrWhiteSpace(courierWithUpdateDetails.Password)
                ? existing.Password  // Already encrypted - will pass validation
                : courierWithUpdateDetails.Password;  // New password - needs validation

            // Create a modified courier object for validation
            BO.Courier courierForValidation = new BO.Courier
            {
                Id = courierWithUpdateDetails.Id,
                FullName = courierWithUpdateDetails.FullName,
                PhoneNumber = courierWithUpdateDetails.PhoneNumber,
                Email = courierWithUpdateDetails.Email,
                Password = passwordForValidation,  // Use password BEFORE encryption for validation
                IsActive = newIsActive,
                MaxDisToDelivery = courierWithUpdateDetails.MaxDisToDelivery,
                TypeOfshipping = courierWithUpdateDetails.TypeOfshipping,
                TimeStartWork = courierWithUpdateDetails.TimeStartWork
            };

            // Validate the updated fields (pass requesterId for authorization-aware validation)
            Helpers.CourierManager.ValidateCourierBasicFieldsForUpdate(courierForValidation, newIsActive, requesterId);

            // NOW encrypt the password (after validation passed)
            string newPassword = string.IsNullOrWhiteSpace(courierWithUpdateDetails.Password)
                ? existing.Password
                : Tools.EncryptPassword(courierWithUpdateDetails.Password);

            // Build a new DO.Courier object by copying existing data and applying updates
            DO.Courier newCourier = existing with
            {
                Name = courierWithUpdateDetails.FullName,
                Phone = courierWithUpdateDetails.PhoneNumber,
                Email = courierWithUpdateDetails.Email,
                Password = newPassword,
                IsActive = newIsActive,
                MaxDistance = courierWithUpdateDetails.MaxDisToDelivery,
                ShippingType = (DO.Shipping)courierWithUpdateDetails.TypeOfshipping
            };

            lock (AdminManager.BlMutex)
                s_dal.Courier.Update(newCourier);

            // Notify observers about the update
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(courierWithUpdateDetails.Id);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Courier {courierWithUpdateDetails.Id} not found. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (BO.BlUserNotFoundException ex)
        {
            throw new BO.BlUserNotFoundException(ex.Message);
        }
        catch (BO.BlInvalidDataException ex)
        {
            throw new BO.BlInvalidDataException(ex.Message);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to update courier. {ex.Message}");
        }
    }

    /// <summary>
    /// Validates the basic fields of a courier (phone, email, password, activity status consistency, max distance, and shipping type) 
    /// before an update operation. This method ensures data integrity.
    /// </summary>
    /// <param name="updated">The <see cref="BO.Courier"/> object with the updated details.</param>
    /// <param name="proposedIsActive">The proposed new IsActive status (what will be set by the manager or kept from database).</param>
    /// <param name="requesterId">The ID of the user requesting the update (for authorization-aware validation).</param>
    /// <exception cref="BO.BlInvalidDataException">Thrown if any field validation fails.</exception>
    internal static void ValidateCourierBasicFieldsForUpdate(BO.Courier updated, bool proposedIsActive, int requesterId)
    {
        // --- Phone ---
        if (!Helpers.Tools.IsValidPhone(updated.PhoneNumber))
            throw new BO.BlInvalidDataException("Invalid phone number format.");

        // --- Email ---
        if (!Helpers.Tools.IsValidEmail(updated.Email))
            throw new BO.BlInvalidDataException("Invalid email format.");

        // --- Password ---
        // Only validate if password is NOT already encrypted (doesn't contain ':')
        if (!string.IsNullOrWhiteSpace(updated.Password) && !updated.Password.Contains(':'))
        {
            if (!Helpers.Tools.IsStrongPassword(updated.Password))
                throw new BO.BlInvalidDataException("Password is too weak.");
        }

        lock (AdminManager.BlMutex)
        {
            // --- Activity Consistency ---
            bool isManager = Helpers.Tools.GetUserRole(requesterId) == BO.UserRole.Manager;
            if (!IsCourierActivityValidWithStatus(updated.Id, proposedIsActive, isManager))
                throw new BO.BlInvalidDataException("Courier activity status is inconsistent with delivery history.");
        }

        lock (AdminManager.BlMutex)
        {
            // --- Max Distance ---
            if (!Helpers.Tools.IsValidMaxDistance(updated.MaxDisToDelivery))
                throw new BO.BlInvalidDataException("Invalid max distance");
        }

        // --- Shipping type ---
        if (!(updated.TypeOfshipping == BO.Shipping.Leg
    || updated.TypeOfshipping == BO.Shipping.Bike
          || updated.TypeOfshipping == BO.Shipping.Motorcycle
            || updated.TypeOfshipping == BO.Shipping.Car))
            throw new BO.BlInvalidDataException("Invalid shipping type.");
    }

    /// <summary>
    /// Validates whether a courier can have the proposed activity status based on their delivery history.
    /// This method checks if the courier's activity status is consistent with business rules.
    /// A courier can be set to active only if they have recent delivery activity within the inactivity threshold,
    /// or if the manager is explicitly setting the status.
    /// </summary>
    /// <param name="courierId">The ID of the courier to validate.</param>
    /// <param name="proposedIsActive">The proposed IsActive status to validate against.</param>
    /// <param name="isManager">Indicates whether the requester is a manager (managers have override privileges).</param>
    /// <returns>True if the proposed activity status is valid; otherwise false.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier is not found in the database.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during validation.</exception>
    internal static bool IsCourierActivityValidWithStatus(int courierId, bool proposedIsActive, bool isManager)
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                // Read the courier from the database
                DO.Courier courier = s_dal.Courier.Read(courierId);

                // Validate courier exists
                if (courier == null)
                    throw new BO.BlDoesNotExistException($"Courier {courierId} not found.");

                // If proposing to set inactive, always allow
                if (!proposedIsActive)
                    return true;

                // MANAGER OVERRIDE: allow managers to set active regardless of history
                if (isManager)
                    return true;

                bool hasActiveDelivery = s_dal.Delivery.ReadAll(d =>
                    d.CourierId == courierId && !d.DeliveryEndTime.HasValue).Any();

                if (hasActiveDelivery)
                    return true;

                // Calculate the threshold time for inactivity
                DateTime inactiveThreshold = AdminManager.Now - s_dal.Config.InactivityTimeRange;

                // Find the most recent delivery end time for this courier
                var lastDeliveryEndTime = s_dal.Delivery.ReadAll(d =>
                    d.CourierId == courierId && d.DeliveryEndTime.HasValue)
                    .OrderByDescending(d => d.DeliveryEndTime.Value)
                    .Select(d => d.DeliveryEndTime.Value)
                    .FirstOrDefault();

                // Check if the courier has any delivery history at all
                bool hasAnyDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courierId).Any();

                bool canBeActive;

                if (lastDeliveryEndTime != DateTime.MinValue)
                {
                    // Has completed deliveries - check if last delivery is recent enough
                    canBeActive = lastDeliveryEndTime >= inactiveThreshold;
                }
                else if (hasAnyDelivery)
                {
                    // Has deliveries but none completed - check start work time
                    canBeActive = courier.TimeStartWork >= inactiveThreshold;
                }
                else
                {
                    // New courier with no deliveries - only manager or keeping current status allowed
                    canBeActive = isManager || (courier.IsActive == proposedIsActive);
                }

                return canBeActive;
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Courier {courierId} not found. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to validate courier activity status. {ex.Message}");
        }
    }

    /// <summary>
    /// Validates whether a courier's current activity status in the database is consistent
    /// with their delivery history. This is used for periodic validation checks.
    /// Unlike IsCourierActivityValidWithStatus, this method compares the actual stored status
    /// against what it should be based on business rules.
    /// </summary>
    /// <param name="courierId">The ID of the courier to validate.</param>
    /// <returns>True if the courier's current activity status matches what it should be; otherwise false.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier is not found in the database.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during validation.</exception>
    internal static bool IsCourierActivityValid(int courierId)
    {
        try
        {
            lock (AdminManager.BlMutex)
            {

                // Read the courier from the database
                DO.Courier courier = s_dal.Courier.Read(courierId);

                // Validate courier exists
                if (courier == null)
                    throw new BO.BlDoesNotExistException($"Courier {courierId} not found.");

                // Calculate the threshold time for inactivity
                DateTime inactiveThreshold = AdminManager.Now - s_dal.Config.InactivityTimeRange;

                // Find the most recent delivery end time for this courier
                var lastDeliveryEndTime = s_dal.Delivery.ReadAll(d =>
                d.CourierId == courierId && d.DeliveryEndTime.HasValue)
           .OrderByDescending(d => d.DeliveryEndTime.Value)
            .Select(d => d.DeliveryEndTime.Value)
            .FirstOrDefault();

                // Check if the courier has any delivery history at all
                bool hasAnyDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courierId).Any();

                bool shouldBeActive;

                // Determine what the activity status should be based on delivery history
                if (lastDeliveryEndTime != DateTime.MinValue)
                {
                    // Case 1: Has completed deliveries - should be active if last delivery is recent
                    shouldBeActive = lastDeliveryEndTime >= inactiveThreshold;
                }
                else if (hasAnyDelivery)
                {
                    // Case 2: Has deliveries but none completed - check start work time
                    shouldBeActive = courier.TimeStartWork >= inactiveThreshold;
                }
                else
                {
                    // Case 3: No deliveries at all - should be inactive
                    shouldBeActive = false;
                }

                // Compare actual status with expected status
                return courier.IsActive == shouldBeActive;
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Courier {courierId} not found. {ex.Message}");
        }
        catch (BO.BlDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to validate courier activity status. {ex.Message}");
        }
    }

    /// <summary>
    /// Creates a new courier in the system. This operation is restricted to managers only.
    /// The method validates all courier fields, encrypts the password using AES-256 encryption,
    /// and stores the new courier in the database.
    /// </summary>
    /// <param name="requesterId">The ID of the user attempting to create the courier (must be a manager).</param>
    /// <param name="courier">The BO.Courier object containing the new courier's details.</param>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown if a courier with the same ID already exists.</exception>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a manager.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if any field validation fails (invalid ID, phone, email, password, etc.).</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during courier creation.</exception>
    internal static void CreateCourierHelper(int requesterId, BO.Courier courier)
    {
        try
        {
            lock (AdminManager.BlMutex)
                // Check if courier with this ID already exists
                if (s_dal.Courier.Read(courier.Id) != null)
                    throw new BO.BlAlreadyExistsException($"Courier with ID {courier.Id} already exists.");

            // Verify requester has manager privileges
            if (Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager may create a new courier.");

            // Validate all courier fields (ID, phone, email, password strength, etc.)
            ValidateCourierForCreate(courier);

            // Encrypt the password using AES-256 two-way encryption
            // The password is stored encrypted and can only be decrypted with the secret key
            string encryptedPassword = Tools.EncryptPassword(courier.Password);

            // Create the DO.Courier object with all validated and processed data
            DO.Courier courierDo = new DO.Courier()
            {
                Id = courier.Id,
                TimeStartWork = AdminManager.Now, // Set start time to current system time
                Name = courier.FullName,
                Phone = courier.PhoneNumber,
                Email = courier.Email,
                Password = encryptedPassword, // Store encrypted password
                IsActive = courier.IsActive,
                MaxDistance = courier.MaxDisToDelivery,
                ShippingType = (DO.Shipping)courier.TypeOfshipping
            };
            lock (AdminManager.BlMutex)
                s_dal.Courier.Create(courierDo);

            // Notify observers about the new courier
            Observers.NotifyListUpdated();
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Courier with ID {courier.Id} already exists.", ex);
        }
        catch (BO.BlAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException(ex.Message);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlInvalidDataException ex)
        {
            // Re-throw validation errors (weak password, invalid email, etc.)
            throw new BO.BlInvalidDataException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException("Failed to create courier.", ex);
        }
    }

    /// <summary>
    /// Validates all required fields for creating a new courier.
    /// This method performs comprehensive validation including:
    /// - ID format validation (9 digits)
    /// - Phone number format validation
    /// - Email format validation
    /// - Password strength validation (minimum 8 chars, upper, lower, digit, symbol)
    /// - Maximum distance validation
    /// - Shipping type validation
    /// </summary>
    /// <param name="courier">The BO.Courier object to validate.</param>
    /// <exception cref="BO.BlInvalidDataException">Thrown if any field validation fails.</exception>
    internal static void ValidateCourierForCreate(BO.Courier courier)
    {
        // Validate ID format (must be 9 digits, not starting with 0)
        if (!Helpers.Tools.IsValidId(courier.Id))
            throw new BO.BlInvalidDataException("Invalid ID number.");

        // Validate phone number format (Israeli format: 05X-XXXXXXX or international)
        if (!Helpers.Tools.IsValidPhone(courier.PhoneNumber))
            throw new BO.BlInvalidDataException("Invalid phone number format.");

        // Validate email format (must contain @, valid domain, etc.)
        if (!Helpers.Tools.IsValidEmail(courier.Email))
            throw new BO.BlInvalidDataException("Invalid email format.");

        // Validate password strength (min 8 chars, upper, lower, digit, symbol)
        if (!Helpers.Tools.IsStrongPassword(courier.Password))
            throw new BO.BlInvalidDataException("Password is too weak.");

        lock (AdminManager.BlMutex)
            // Validate maximum distance (must be non-negative and within company limits)
            if (!Helpers.Tools.IsValidMaxDistance(courier.MaxDisToDelivery))
                throw new BO.BlInvalidDataException("Invalid max distance");

        // Validate shipping type (must be one of the defined enum values)
        if (!(courier.TypeOfshipping == BO.Shipping.Leg
   || courier.TypeOfshipping == BO.Shipping.Bike
            || courier.TypeOfshipping == BO.Shipping.Motorcycle
         || courier.TypeOfshipping == BO.Shipping.Car))
            throw new BO.BlInvalidDataException("Invalid shipping type.");
    }

    /// <summary>
    /// Deletes a courier from the system. This operation is restricted to managers only.
    /// A courier can only be deleted if they have no active deliveries currently in progress.
    /// Couriers with delivery history can still be deleted if no delivery is currently active.
    /// </summary>
    /// <param name="requesterId">The ID of the user attempting to delete the courier (must be a manager).</param>
    /// <param name="courierId">The ID of the courier to delete.</param>
    /// <exception cref="BO.BlUnauthorizedAccessException">Thrown if the requester is not a manager.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the courier does not exist.</exception>
    /// <exception cref="BO.BlInvalidDataException">Thrown if the courier has an active delivery in progress.</exception>
    /// <exception cref="BO.BlProcessingException">Thrown for unexpected errors during deletion.</exception>
    internal static void DeleteCourierHelper(int requesterId, int courierId)
    {
        try
        {
            // Verify requester has manager privileges
            if (Tools.GetUserRole(requesterId) != BO.UserRole.Manager)
                throw new BO.BlUnauthorizedAccessException("Only a manager may delete a courier.");

            lock (AdminManager.BlMutex)
            {
                // Check if courier exists
                DO.Courier? existing = s_dal.Courier.Read(courierId);
                if (existing == null)
                    throw new BO.BlDoesNotExistException($"Courier {courierId} does not exist.");

                // Check if courier can be deleted (no active deliveries)
                if (!CanDeleteCourier(courierId))
                    throw new BO.BlInvalidDataException("Courier cannot be deleted because he has delivery history or is currently handling a delivery.");

                s_dal.Courier.Delete(courierId);
            }
            // Notify observers about the deletion
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(courierId);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Courier {courierId} does not exist.", ex);
        }
        catch (BO.BlDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
        catch (BO.BlUnauthorizedAccessException ex)
        {
            throw new BO.BlUnauthorizedAccessException(ex.Message);
        }
        catch (BO.BlInvalidDataException ex)
        {
            throw new BO.BlInvalidDataException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException("Failed to delete courier.", ex);
        }
    }

    /// <summary>
    /// Determines whether a courier can be deleted from the system.
    /// A courier can be deleted only if they have no active (in-progress) deliveries.
    /// Completed deliveries do not prevent deletion.
    /// </summary>
    /// <param name="courierId">The ID of the courier to check.</param>
    /// <returns>True if the courier can be deleted (no active deliveries); otherwise false.</returns>
    internal static bool CanDeleteCourier(int courierId)
    {
        lock (AdminManager.BlMutex)
        {
            // Get all deliveries for this courier
            var courierDeliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId);

            // Check if there are any deliveries at all
            bool hasHistory = courierDeliveries.Any();

            return !hasHistory;
        }
    }


    /// <summary>
    /// simulates courier activity asynchronously.
    /// </summary>
    /// <returns></returns>
    internal static async Task SimulateCourierActivityAsync() // stage 7 - async without Task<>
    {
        // 1. prevent running twice at the same time
        if (s_simulationMutex.CheckAndSetInProgress())
            return;

        try
        {
            List<DO.Courier> activeCouriers;

            // 2. get all active couriers (with lock)
            lock (AdminManager.BlMutex)
            {
                // convert to List to avoid lazy execution outside the lock
                activeCouriers = s_dal.Courier.ReadAll(c => c.IsActive).ToList();
            }

            foreach (var courier in activeCouriers)
            {
                // get current delivery of the courier (if exists)
                DO.Delivery? currentDelivery;
                lock (AdminManager.BlMutex)
                {
                    currentDelivery = s_dal.Delivery
                        .ReadAll(d => d.CourierId == courier.Id && d.DeliveryEndTime == null)
                        .OrderByDescending(d => d.DeliveryStartTime)
                        .FirstOrDefault();
                }

                // case A: courier has no delivery
                if (currentDelivery == null)
                {
                    // 15% chance the courier looks for work
                    if (s_rand.NextDouble() < 0.15)
                    {
                        // get open orders (async, outside lock)
                        var openOrders =
                            OrderManager.GetOpenOrdersInList(courier.Id, null, null).ToList();

                        if (openOrders.Any() && s_rand.NextDouble() < 0.50)
                        {
                            // choose random order
                            int randomIndex = s_rand.Next(openOrders.Count);
                            int selectedOrderId = openOrders[randomIndex].OrderId;

                            // assign courier to order
                            await OrderManager.SelectOrderForProcessing(
                                0, courier.Id, selectedOrderId);
                        }
                    }
                }
                // case B: courier has a delivery
                else
                {

                    DateTime now = AdminManager.Now;
                    double elapsedMinutes =
                        (now - currentDelivery.DeliveryStartTime).TotalMinutes;

                    DateTime? expectedTime = await OrderManager.GetExpectedDeliveryTime(currentDelivery.OrderId);

                    if (expectedTime != null)
                    {
  
                        double requiredMinutes = (expectedTime.Value - currentDelivery.DeliveryStartTime).TotalMinutes
                                                 + s_rand.Next(2, 10);   // buffer

                        if (elapsedMinutes >= requiredMinutes)
                        {
                            // complete delivery
                            double chance = s_rand.NextDouble();
                            BO.DeliveryCompletion completion = chance switch
                            {
                                < 0.70 => BO.DeliveryCompletion.Provided,           // 70%  ordinary success
                                < 0.80 => BO.DeliveryCompletion.CustomerRefused,   // 10%  customer refused
                                < 0.90 => BO.DeliveryCompletion.CancelledByCustomer, // 10%  cancelled by customer
                                < 0.95 => BO.DeliveryCompletion.CustomerNotAvailable, // 5%   customer not available
                                _ => BO.DeliveryCompletion.Failed                  // 5%   failed
                            };

                            OrderManager.CompleteDelivery(
                                0, courier.Id, currentDelivery.Id, completion);
                        }
                        else
                        {
                            // 5% chance the manager cancels the order
                            if (s_rand.NextDouble() < 0.05)
                            {
                                OrderManager.CancelOrder(0, currentDelivery.OrderId);
                            }
                        }
                    }
                }
            }
        }
        catch (BO.BlDoesNotExistException) { throw; }
        catch (BO.BlInvalidDataException) { throw; }
        catch (BO.BlInvalidInputException) { throw; }
        catch (BO.BlUnauthorizedAccessException) { throw; }
        catch (BO.BlUserNotFoundException) { throw; }
        catch (Exception ex)
        {

            throw new BO.BlProcessingException($"An unexpected error occurred: {ex.Message}", ex);
        }
        finally
        {
            // 3. release mutex
            s_simulationMutex.UnsetInProgress();
        }
    }

}

