using DalApi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal;
/// <summary>
/// implementation of IDal interface using  xml files   
/// </summary>
sealed internal class DalXml : IDal
{
    /// <summary>
    /// The Lazy<T> wrapper holds the method (the lambda expression) 
    /// needed to create the DalXml object, but does not execute it immediately.
    /// </summary>
    private static readonly Lazy<IDal> lazyInstance = new Lazy<IDal>(() => new DalXml());

    /// <summary>
    /// Provides a unified, global access point to the single instance of the Data Access Layer (DAL).
    /// Uses Lazy Initialization for optimal resource usage.
    /// </summary>
    public static IDal Instance => lazyInstance.Value;

    /// <summary>
    /// A private constructor prevents external instantiation of the class,
    /// enforcing the Singleton pattern.
    /// </summary>
    private DalXml() { }

    /// <summary>
    /// implementation of Courier DAL operations
    /// </summary>
    public ICourier Courier { get; } = new CourierImplementation();

    /// <summary>
    /// implementation of Order DAL operations
    /// </summary>
    public IOrder Order { get; } = new OrderImplementation();

    /// <summary>
    /// implementation of Delivery DAL operations
    /// </summary>
    public IDelivery Delivery { get; } = new DeliveryImplementation();

    /// <summary>
    /// implementation of Config DAL operations
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// reset the database to its initial state
    /// </summary>
    public void ResetDB()
    {
        Courier.DeleteAll();
        Order.DeleteAll();
        Delivery.DeleteAll();
        Config.Reset();
    }
}
