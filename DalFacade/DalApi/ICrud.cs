using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi;


/// <summary>
/// generic interface for CRUD operations in DAL
/// </summary>
/// <typeparam name="T"></typeparam>
public interface ICrud<T> where T : class
{
    /// <summary>
    /// create a new entity object in DAL
    /// </summary>
    /// <param name="item">the entity object to create</param>
    void Create(T item);

    /// <summary>
    /// reads entity object by its ID
    /// </summary>
    /// <param name="id">id of the object</param>
    /// <returns> the entity object</returns>
    T? Read(int id);


    /// <summary>
    /// reads entity object by a given filter
    /// </summary>
    /// <param name="filter">the filter to check</param>
    /// <returns>the firs object that meets the condition</returns>
    T? Read(Func<T, bool> filter);

    /// <summary>
    /// reads all entity objects with optional filter
    /// </summary>
    /// <returns> list of the entities</returns>
    IEnumerable<T> ReadAll(Func<T, bool>? filter = null);

    /// <summary>
    /// updates entity object
    /// </summary>
    /// <param name="item">the entity to update</param>
    void Update(T item);

    /// <summary>
    /// deletes an object by its Id
    /// </summary>
    /// <param name="id">the id of the object</param>
    void Delete(int id);

    /// <summary>
    /// deletes all entity objects
    /// </summary>
    void DeleteAll();
}
