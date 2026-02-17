namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the interface ICourier for Courier Data Access Layer CRUD operations. inherits from ICourier.
/// </summary>
internal class CourierImplementation : ICourier
{
    /// <summary>
    /// Creates a new courier in the data source. gives exception if the courier already exists and gets the courier item as parameter.
    /// </summary>
    /// <param name="item">get a courier to create</param>
    /// <exception cref="Exception">if the courier exist in the list</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Courier item)
    {
        if(Read(item.Id) is not null)//already exists
            throw new DalAlreadyExistsException($"Courier with Id {item.Id} already exists.");//throw exception
        else
            DataSource.Couriers.Add(item);//add the new courier (with CRUD)
    }

    /// <summary>
    /// deletes a courier from the data source by its ID. gives exception if the courier does not exist and gets the courier ID as parameter.
    /// </summary>
    /// <param name="id">the id of the courier</param>
    /// <exception cref="Exception">if the courier does not exist</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Courier? toDelete = Read(id);//find the courier to delete
        if (toDelete is null)//not found
            throw new  DalDoesNotExistException($"Courier with Id {id} does not exist.");
        else
        {
            DataSource.Couriers.Remove(toDelete);//remove the courier
        }
    }

    /// <summary>
    /// deletes all couriers from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Couriers.Clear();//clear the list of couriers
    }

    /// <summary>
    /// reads a courier from the data source by its ID. gets the courier ID as parameter.
    /// </summary>
    /// <param name="id">the id of the courier</param>
    /// <returns>return the courier</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id)///reads a courier from the data source by its ID.
    {
        return DataSource.Couriers.FirstOrDefault(courier => courier.Id == id);//find the courier by ID
    }

    /// <summary>
    /// reads a courier from the data source by a given filter.
    /// </summary>
    /// <param name="filter">the filter</param>
    /// <returns>the first courier object that meets to the filter</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter)
    {         
        return DataSource.Couriers.FirstOrDefault(courier => filter(courier));//find the courier by filter
    }

    /// <summary>
    /// reads all couriers from the data source with optional filter.
    /// </summary>
    /// <returns>return the list of the couriers with optional filter</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? filter = null)
        => filter == null
            ? DataSource.Couriers.Select(item => item)
            : DataSource.Couriers.Where(filter);

    /// <summary>
    /// updates a courier in the data source. gets the courier item as parameter.
    /// </summary>
    /// <param name="item">courier to update</param>
    /// <exception cref="Exception">if the courier dos not exist</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Courier item)
    {
        Courier? toUpdate = Read(item.Id);//find the courier to update
        if (toUpdate is null)//not found
            throw new DalDoesNotExistException($"Courier with Id {item.Id} does not exist.");
        else
        {
            DataSource.Couriers.Remove(toUpdate);//remove the old courier
            DataSource.Couriers.Add(item);//add the updated courier
        }
    }
}
