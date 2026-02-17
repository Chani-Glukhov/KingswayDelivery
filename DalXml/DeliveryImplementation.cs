namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq; // Added System.Linq for FirstOrDefault, Where
using System.Runtime.CompilerServices;

/// <summary>
/// Implementation of the IDelivery interface using XML serialization (XmlSerializer).
/// This class manages Delivery entities by saving and loading the entire List<Delivery> to/from an XML file.
/// </summary>
internal class DeliveryImplementation : IDelivery
{

    /// <summary>
    /// Creates a new delivery entry in the XML file (CRUD: Create).
    /// Assigns a unique ID to the new delivery using Config.NextDeliveryId.
    /// </summary>
    /// <param name="item">The Delivery object to add (without a final ID).</param>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Delivery item)
    {

        try
        {
            /// 1. Load: Load the entire list of Deliveries from XML.
            List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

            /// 2. Modify: Add the new item using the 'with' expression to set the unique ID from Config.
            /// Note: The original item is cloned and modified with the new ID.
            Deliveries.Add(item with { Id = Config.NextDeliveryId });

            /// 3. Save: Save the entire updated list back to the XML file.
            XMLTools.SaveListToXMLSerializer(Deliveries, Config.s_deliveries_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }


    /// <summary>
    /// Deletes a specific Delivery by ID from the XML file (CRUD: Delete).
    /// </summary>
    /// <param name="id">The ID of the Delivery to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the Delivery is not found.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        try
        {
            /// 1. Load: Load the entire list of Deliveries from XML.
            List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

            /// 2. Modify: Remove all matching deliveries by ID. RemoveAll returns the count of items removed.
            if (Deliveries.RemoveAll(it => it.Id == id) == 0)
                throw new DO.DalDoesNotExistException($"Delivery with ID={id} does Not exist");

            /// 3. Save: Save the updated list back to the XML file.
            XMLTools.SaveListToXMLSerializer(Deliveries, Config.s_deliveries_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes all deliveries entries by overwriting the XML file with an empty list.
    /// </summary>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        try
        {
            /// 1. Save: Overwrite the XML file with a new, empty List<Delivery>.
            XMLTools.SaveListToXMLSerializer(new List<Delivery>(), Config.s_deliveries_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }
    /// <summary>
    /// Retrieves a single Delivery object by ID (CRUD: Read).
    /// </summary>
    /// <param name="id">The ID of the Delivery to retrieve.</param>
    /// <returns>The Delivery object, or null if not found.</returns>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(int id)
    {
        try
        {
            /// 1. Load: Load the entire list of Deliveries from XML.
            List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

            /// 2. Find: Use LINQ's FirstOrDefault to find the specific item by ID.
            return Deliveries.FirstOrDefault(it => it.Id == id);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves a single Delivery object based on a custom filter predicate (CRUD: Read).
    /// </summary>
    /// <param name="filter">The predicate function used for filtering.</param>
    /// <returns>The first delivery object matching the filter, or null.</returns>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        try
        {
            /// 1. Load: Load the entire list of Deliveries from XML.
            List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

            /// 2. Find: Use LINQ's FirstOrDefault to find the first item that satisfies the custom filter.
            return Deliveries.FirstOrDefault(filter);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves all Delivery objects, with an optional filter (CRUD: ReadAll).
    /// </summary>
    /// <param name="filter">The optional predicate function used for filtering.</param>
    /// <returns>An IEnumerable of matching delivery objects.</returns>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null)
    {
        try
        {
            /// 1. Load: Load the entire list of Deliveries from XML.
            List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

            /// 2. Filter: If a filter exists, apply LINQ's Where clause; otherwise, return the whole list.
            return filter == null ? Deliveries : Deliveries.Where(filter);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Updates an existing delivery entry in the XML file using a Remove-and-Add strategy (CRUD: Update).
    /// </summary>
    /// <param name="item">The updated delivery object.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the delivery is not found.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Delivery item)
    {
        try
        {
            /// 1. Load: Load the entire list of Deliveries from XML.
            List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

            /// 2. Modify (Remove Old): Remove the existing version of the delivery.
            if (Deliveries.RemoveAll(it => it.Id == item.Id) == 0)
                throw new DO.DalDoesNotExistException($"Delivery with ID={item.Id} does Not exist");

            /// 3. Modify (Add New): Add the updated Delivery object back to the list.
            Deliveries.Add(item);

            /// 4. Save: Save the entire updated list back to the XML file.
            XMLTools.SaveListToXMLSerializer(Deliveries, Config.s_deliveries_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DO.DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }

    }
}