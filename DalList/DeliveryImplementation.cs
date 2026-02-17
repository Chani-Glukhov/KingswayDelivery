namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the interface IDelivery for Delivery Data Access Layer CRUD operations. inherits from IDelivery.
/// </summary>
internal class DeliveryImplementation : IDelivery
{
    /// <summary>
    /// creates a new delivery item. gives the delivery item as parameter and gives it a new ID.
    /// </summary>
    /// <param name="item">the delivery to add</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Delivery item)
    {
        Delivery newItem = item with { Id = Config.NextDeliveryId };//assign a new ID
        DataSource.Deliveries.Add(newItem);//add the new delivery
    }

    /// <summary>
    /// deletes a delivery by its ID. gives exception if the delivery does not exist and gets the delivery ID as parameter.
    /// </summary>
    /// <param name="id">the id of the delivery to delete</param>
    /// <exception cref="Exception">if the delivery does not exist</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)//deletes a delivery by its ID.
    {
        Delivery? toDelete = Read(id);//find the delivery to delete
        if (toDelete is null)//not found
            throw new DalDoesNotExistException($"Delivery with Id {id} does not exist.");
        else
        {
            DataSource.Deliveries.Remove(toDelete);//remove the delivery
        }
    }

    /// <summary>
    /// deletes all deliveries.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()//deletes all deliveries.
    {
        DataSource.Deliveries.Clear();//clear the list of deliveries
    }

    /// <summary>
    /// reads a delivery by its ID. gets the delivery ID as parameter.
    /// </summary>
    /// <param name="id">the id of the delivery to read</param>
    /// <returns>the delivery</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(int id)///reads a delivery by its ID.return null if not found.
    {
        return DataSource.Deliveries.FirstOrDefault(delivery => delivery.Id == id);//find the delivery by ID
    }

    /// <summary>
    /// reads a delivery from the data source by a given filter.
    /// </summary>
    /// <param name="filter">the filter</param>
    /// <returns>the first delivery object that meets to the filter</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        return DataSource.Deliveries.FirstOrDefault(delivery => filter(delivery));//find the courier by filter
    }

    /// <summary>
    /// reads all deliveries with optional filter.
    /// </summary>
    /// <returns>the list of the delivery with optionak filter</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null)
        => filter == null
            ? DataSource.Deliveries.Select(item => item)
            : DataSource.Deliveries.Where(filter);

    /// <summary>
    /// updates a delivery. gets the delivery item as parameter.
    /// </summary>
    /// <param name="item">the delivery to update</param>
    /// <exception cref="Exception">if the delivery does not exist</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Delivery item)///updates a delivery.
    {
        Delivery? toUpdate = Read(item.Id);//find the delivery to update
        if (toUpdate is null)//not found
            throw new DalDoesNotExistException($"Delivery with Id {item.Id} does not exist.");
        else//found
        {
            DataSource.Deliveries.Remove(toUpdate);//remove the old delivery
            DataSource.Deliveries.Add(item);//  add the updated delivery
        }
    }
}
