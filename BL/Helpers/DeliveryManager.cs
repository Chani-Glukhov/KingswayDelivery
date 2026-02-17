using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;

/// <summary>
/// Holds all helper methods for logical operations 
/// concerning Deliveries within the Business Logic (BL) layer.
/// </summary>
internal static class DeliveryManager
{
    /// <summary>
    /// observer manager for delivery entities
    /// </summary>
    internal static ObserverManager Observers = new(); //stage 5 

    /// <summary>
    /// Provides access to the data store (DAL) operations using the Factory method.
    /// This is how the BL layer reads and writes data.
    /// </summary>
    private static IDal s_dal = Factory.Get;
}
