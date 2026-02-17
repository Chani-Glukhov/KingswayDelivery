namespace Dal;
using DalApi;
using DO;
using System; // Added System to use Func and Exception
using System.Collections.Generic;
using System.Runtime.CompilerServices;

/// <summary>
/// This class is the implementation for the **IOrder** interface.
/// It handles **CRUD** (Create, Read, Update, Delete) operations for **Order** objects 
/// by interacting with the static **DataSource**.
/// </summary>
internal class OrderImplementation : IOrder
{
    // The implementation for the Order Data Access Layer (DAL).

    /// <summary>
    /// **Adds a new Order** to the data source (list).
    /// </summary>
    /// <param name="item">The Order object to be created and added.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Order item)
    {
        // Creates a new Order record by assigning it a new unique ID.
        // 'with' is a C# 9 feature for record types, used here to create a copy of 'item'
        // but with the Id property changed to a new value from Config.
        Order newItem = item with { Id = Config.NextOrderId };

        // Adds the new Order (with the unique ID) to the static list of Orders.
        DataSource.Orders.Add(newItem);
    }

    /// <summary>
    /// **Removes an Order** from the data source using its ID.
    /// </summary>
    /// <param name="id">The unique ID of the Order to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if no Order with the given ID is found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        // Tries to find the Order to delete using the Read method.
        Order? toDelete = Read(id);

        // Check if the Order was not found (is null).
        if (toDelete is null)
            // If not found, throw a specific exception to indicate the Order doesn't exist.
            throw new DalDoesNotExistException($"Order with Id {id} does not exist.");
        else
        {
            // If the Order is found, remove it from the static list of Orders.
            DataSource.Orders.Remove(toDelete);
        }
    }

    /// <summary>
    /// **Removes ALL Orders** from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        // Uses the Clear() method to empty the static list that holds all orders.
        DataSource.Orders.Clear();
    }

    /// <summary>
    /// **Reads (retrieves) one Order** from the data source by its ID.
    /// </summary>
    /// <param name="id">The unique ID of the Order to find.</param>
    /// <returns>The found Order object, or **null** if no Order matches the ID.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id)
    {
        // Uses LINQ's FirstOrDefault() to search the Orders list.
        // It returns the first Order where its Id matches the input 'id', or null if none is found.
        return DataSource.Orders.FirstOrDefault(order => order.Id == id);
    }

    /// <summary>
    /// **Reads (retrieves) one Order** from the data source using a custom filter function.
    /// </summary>
    /// <param name="filter">A function (predicate) that takes an Order and returns true or false.</param>
    /// <returns>The **first** Order object that meets the filter condition, or **null** if none meets it.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter)
    {
        // Uses LINQ's FirstOrDefault() to search the Orders list.
        // It returns the first Order that satisfies the boolean condition defined by the 'filter' function.
        return DataSource.Orders.FirstOrDefault(order => filter(order));
    }

    /// <summary>
    /// **Reads (retrieves) ALL Orders** from the data source.
    /// An optional filter can be used to get a subset of orders.
    /// </summary>
    /// <param name="filter">An optional function (predicate) to filter the list of Orders. Defaults to null (no filter).</param>
    /// <returns>An **IEnumerable** (a collection) of Order objects, either all of them or only those that pass the filter.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        // This is a short way (ternary operator) to handle the optional filter:
        return filter == null
            // If 'filter' is null, return all orders by simply selecting every item.
            ? DataSource.Orders.Select(item => item)
            // If 'filter' is NOT null, use LINQ's Where() method to return only the orders that match the filter.
            : DataSource.Orders.Where(filter);
    }

    /// <summary>
    /// **Updates an existing Order** in the data source.
    /// </summary>
    /// <param name="item">The Order object with the updated information. The ID is used to find the old record.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if no Order with the given ID is found to update.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        // Tries to find the existing Order using the ID of the incoming updated item.
        Order? toUpdate = Read(item.Id);

        // Check if the Order was not found (is null).
        if (toUpdate is null)
            // If not found, throw an exception because we cannot update a non-existent item.
            throw new DalDoesNotExistException($"Order with Id {item.Id} does not exist.");
        else
        {
            // First, remove the old version of the Order from the list.
            DataSource.Orders.Remove(toUpdate);

            // Second, add the new, updated version of the Order to the list.
            DataSource.Orders.Add(item);
        }
    }
}