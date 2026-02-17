using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

/// <summary>
/// Specifies the modes of transportation used for delivery.
/// This enum is used to categorize both courier vehicles and delivery types.
/// </summary>
public enum Shipping
{
    // The following members define the available shipping methods for couriers.
    /// <summary>Delivery by Car.</summary>
    Car,
    /// <summary>Delivery by Motorcycle.</summary>
    Motorcycle,
    /// <summary>Delivery by Bicycle.</summary>
    Bike,
    /// <summary>Delivery by Foot.</summary>
    Leg,
    ///// <summary>Default value indicating no specific shipping method selected.</summary>
    //None
}

/// <summary>
/// Specifies the commercial type or category of an order.
/// </summary>
public enum OrderType
{
    // These members define the customer classification or nature of the goods.
    /// <summary>Order made by an individual private customer.</summary>
    Private,
    /// <summary>Order made by a business or commercial entity.</summary>
    Business,
    /// <summary>A large volume or bulk order.</summary>
    Wholesale
}

/// <summary>
/// Represents the timeliness status of a delivery relative to its deadline.
/// </summary>
public enum ScheduleStatus
{
    // These members indicate the delivery's temporal status based on estimated and maximum allowed times.
    /// <summary>The delivery is currently expected to be completed on time.</summary>
    OnTime,
    /// <summary>The delivery is at risk of being late (e.g., nearing its maximum allowed time).</summary>
    InRisk,
    /// <summary>The delivery is past its maximum allowed time and is considered late.</summary>
    Late,
}

/// <summary>
/// Represents the overall lifecycle status of an order.
/// </summary>
public enum OrderStatus
{
    // These members track the order's state from creation to final conclusion.
    /// <summary>The order has been created but not yet assigned to a courier.</summary>
    Open,
    /// <summary>The order is actively being handled or delivered by a courier.</summary>
    InProgress,
    /// <summary>The order was successfully delivered and concluded.</summary>
    Delivered,
    /// <summary>The customer refused to accept the goods upon delivery attempt.</summary>
    CostumerRefused,
    /// <summary>The order was cancelled before or during the delivery process.</summary>
    Cancelled
}

/// <summary>
/// Specifies the final outcome or completion status of a delivery attempt.
/// </summary>
public enum DeliveryCompletion //for delivery completion status
{
    // These members detail the reason for the conclusion of a delivery attempt.
    /// <summary>The delivery was completed successfully (e.g., goods provided to the customer).</summary>
    Provided,
    /// <summary>The customer refused to accept the delivery.</summary>
    CustomerRefused,
    /// <summary>The delivery was cancelled by the customer.</summary>
    CancelledByCustomer,
    /// <summary>The customer was not available at the delivery location to receive the goods.</summary>
    CustomerNotAvailable,
    /// <summary>The delivery attempt failed for reasons not covered by other statuses.</summary>
    Failed
}

/// <summary>
/// Defines the authorization level of a user in the system.
/// </summary>
public enum UserRole
{
    // These members represent the different user types with distinct permissions.
    /// <summary>System Administrator or privileged user.</summary>
    Manager,
    /// <summary>User responsible for physical delivery operations.</summary>
    Courier
}

/// <summary>
/// Defines the available criteria for filtering lists of couriers.
/// </summary>
public enum CourierInListFilterBy
{
    // These members are used to define filtering keys for courier lists.
    /// <summary>Filter by active status.</summary>
    IsActive,
    /// <summary>Filter by preferred delivery type/vehicle.</summary>
    TypeOfShipping,
}

/// <summary>
/// Defines the available criteria for sorting lists of couriers.
/// </summary>
public enum CourierInListSortBy
{
    // These members are used to define sorting keys for courier lists.
    /// <summary>Sort by Courier ID.</summary>
    Id,
    /// <summary>Sort by Courier Name.</summary>
    Name,
    /// <summary>Sort by active status.</summary>
    IsActive,
    /// <summary>Sort by preferred delivery type/vehicle.</summary>
    DeliveryType,
    /// <summary>Sort by the date the courier started working.</summary>
    StartWorkingDate,
    /// <summary>Sort by the percentage/count of deliveries completed on time.</summary>
    DeliveredOnTime,
    /// <summary>Sort by the percentage/count of deliveries completed late.</summary>
    DeliveredLate
}

/// <summary>
/// Defines the available criteria for sorting order lists.
/// </summary>
public enum OrderInListSortBy
{
    // These members are used to define sorting keys for general order lists.
    /// <summary>Sort by Delivery ID.</summary>
   // DeliveryId,
    /// <summary>Sort by Order ID.</summary>
    OrderId,
    /// <summary>Sort by the commercial type of the order.</summary>
    Type,
    /// <summary>Sort by the air distance to the target location.</summary>
    AirDistance,
    /// <summary>Sort by the current overall status of the order (e.g., Open, Delivered).</summary>
    OrderStatus,
    /// <summary>Sort by the timeliness status of the delivery (e.g., OnTime, Late).</summary>
    ScheduleStatus,
    /// <summary>Sort by the remaining time until the deadline.</summary>
    RemainingTime,
    /// <summary>Sort by the total time spent processing the order so far.</summary>
    ProcessingTime
}

/// <summary>
/// Defines the available criteria for filtering order lists.
/// </summary>
public enum OrderInListFilterBy
{
    // These members are used to define filtering keys for general order lists.
    /// <summary>Filter by the commercial type of the order.</summary>
    Type,
    /// <summary>Filter by the current overall status of the order.</summary>
    OrderStatus,
    /// <summary>Filter by the timeliness status of the delivery.</summary>
    ScheduleStatus,
    /// <summary>Filter by air distance to the target location.</summary>
 //   AirDistance,
    /// <summary>Filter by remaining time until the deadline.</summary>
 //   RemainingTime
}

/// <summary>
/// Defines the available criteria for sorting lists of closed deliveries.
/// </summary>
public enum ClosedDeliverySortBy
{
    // These members are used to define sorting keys for closed delivery history lists.
    /// <summary>Sort by Order ID.</summary>
    OrderId,
    /// <summary>Sort by the commercial type of the order.</summary>
    TypeOfOrder,
    /// <summary>Sort by the actual shipping type used.</summary>
    DeliveryType,
    /// <summary>Sort by the measured real distance traveled.</summary>
    RealDistance,
    /// <summary>Sort by the total time taken for the delivery.</summary>
    TotalTime,
    /// <summary>Sort by the final outcome/completion type of the delivery.</summary>
    DeliveryEndType
}

/// <summary>
/// Defines the available criteria for sorting lists of open orders ready for assignment.
/// </summary>
public enum OpenOrderSortBy
{
    // These members are used to define sorting keys for open order lists (from the courier's perspective).
    /// <summary>Sort by Order ID.</summary>
    OrderId,
    /// <summary>Sort by the commercial type of the order.</summary>
    TypeOfOrder,
    /// <summary>Sort by item volume.</summary>
    Volume,
    /// <summary>Sort by item weight in kilograms.</summary>
    WeightKg,
    /// <summary>Sort by fragility flag.</summary>
    Fragile,
    /// <summary>Sort by cooling requirement flag.</summary>
    RequiresCooling,
    /// <summary>Sort by hazardous materials flag.</summary>
    HazardousMaterials,
    /// <summary>Sort by the air distance to the target location.</summary>
    AirDistance,
    /// <summary>Sort by the timeliness status of the delivery.</summary>
    ScheduleStatus,
    /// <summary>Sort by the maximum allowed time for delivery.</summary>
    MaximumAllowedTime
}

/// <summary>
/// Units of time by which the system clock can be advanced.
/// Used by the admin command ForwardClock.
/// </summary>
public enum TimeUnit
{
    // These members define the units for time manipulation commands.
    /// <summary>Advance time by minutes.</summary>
    Minute,
    /// <summary>Advance time by hours.</summary>
    Hour,
    /// <summary>Advance time by days.</summary>
    Day,
    /// <summary>Advance time by months.</summary>
    Month,
    /// <summary>Advance time by years.</summary>
    Year
}