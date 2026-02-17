using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi;

public interface IDal
{
    /// <summary>
    /// property for Courier DAL operations
    /// </summary>
    ICourier Courier { get; }

    /// <summary>
    /// property for Order DAL operations
    /// </summary>
    IOrder Order { get; }

    /// <summary>
    /// property for Delivery DAL operations
    /// </summary>
    IDelivery Delivery { get; }

    /// <summary>
    /// property for Config DAL operations
    /// </summary>
    IConfig Config { get; }

    /// <summary>
    /// method to reset the database to its initial state
    /// </summary>
    void ResetDB();

}