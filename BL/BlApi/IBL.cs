using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

/// <summary>
/// Main Business Logic interface (IBI).
/// Provides access to all logical service interfaces in the BL layer,
/// including Courier, Order, and Admin logical services.
/// </summary>
public interface IBl
{
    /// <summary>
    /// Provides access to all business logic operations
    /// related to couriers (reading, updating, listing, etc.).
    /// </summary>
    ICourier Courier { get; }

    /// <summary>
    /// Provides access to all business logic operations
    /// related to orders (creation, updating, listing, delivery processing, etc.).
    /// </summary>
    IOrder Order { get; }

    /// <summary>
    /// Provides access to administrative operations,
    /// including database initialization, clock control, and configuration management.
    /// </summary>
    IAdmin Admin { get; }
}

