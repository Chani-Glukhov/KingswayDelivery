using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

/// <summary>
/// The Data Access Layer (DAL) implementation for managing Order entities using XML files.
/// </summary>
namespace Dal;

/// <summary>
/// The concrete implementation of the IOrder interface, handling Order data access using XML files.
/// </summary>
internal class OrderImplementation : IOrder
{

    /// <summary>
    /// Adds a new Order entity to the XML data source.
    /// </summary>
    /// <param name="item">The Order object to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Order item)
    {
        try
        {
            // Load the root element of the orders XML file
            XElement root = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            // Create a new XElement for the Order, using the next available ID
            XElement orderElem = new XElement("Order",
                new XElement("Id", Config.NextOrderId), // Use the next ID from Config
                new XElement("TimeOpenOrder", item.TimeOpenOrder),
                new XElement("TypeOfTheOrder", item.TypeOfTheOrder),
                new XElement("Description", item.Description),
                new XElement("Address", item.Address),
                new XElement("Longitude", item.Longitude),
                new XElement("Latitude", item.Latitude),
                new XElement("CustomerName", item.CustomerName),
                new XElement("CustomerPhone", item.CustomerPhone),
                new XElement("Volume", item.Volume),
                new XElement("WeightKg", item.WeightKg),
                new XElement("Fragile", item.Fragile),
                new XElement("RequiresCooling", item.RequiresCooling),
                new XElement("HazardousMaterials", item.HazardousMaterials)
            );

            // Add the new Order element to the root
            root.Add(orderElem);

            // Save the updated list back to the XML file
            XMLTools.SaveListToXMLElement(root, Config.s_orders_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes an Order entity from the XML data source by its unique ID.
    /// </summary>
    /// <param name="id">The ID of the Order to delete.</param>
    /// <exception cref="DO.DalDoesNotExistException">Thrown if no Order with the given ID is found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        try
        {
            // Load the root element of the orders XML file
            XElement root = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            // Find the Order element with the matching ID
            XElement? toDelete = root.Elements("Order")
                .FirstOrDefault(e => (int?)e.Element("Id") == id);

            // Check if the Order was found
            if (toDelete == null)
                throw new DO.DalDoesNotExistException($"Order with ID={id} does not exist");

            // Remove the found element
            toDelete.Remove();

            // Save the updated list back to the XML file
            XMLTools.SaveListToXMLElement(root, Config.s_orders_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Clears all Order entities from the XML data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        try
        {
            /// 1. Load: Load the XML root element into memory.
            XElement ordersRootElem = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            /// 2. Modify: Remove all Order elements from the root.
            ordersRootElem.RemoveAll();

            /// 3. Save: Save the now-empty root element back to the XML file.
            XMLTools.SaveListToXMLElement(ordersRootElem, Config.s_orders_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Reads a single Order entity from the XML data source by its unique ID.
    /// </summary>
    /// <param name="id">The ID of the Order to read.</param>
    /// <returns>The found Order object, or null if no matching Order is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id)
    {
        try
        {
            // Load the root element of the orders XML file
            XElement root = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            // Find the first Order element with the matching ID
            XElement? orderElem = root.Elements("Order")
                .FirstOrDefault(e => (int?)e.Element("Id") == id);

            // If found, convert the XElement to an Order object, otherwise return null
            return orderElem == null ? null : ParseOrder(orderElem);
        }
        /// exception handling for parseOrder
        catch (FormatException ex)
        {
            throw new FormatException($"Failed to convert XML element to Order object: {ex.Message}");
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Reads a single Order entity that matches a given filter predicate.
    /// </summary>
    /// <param name="filter">The predicate function to filter Orders.</param>
    /// <returns>The first matching Order object, or null if no match is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter)
    {
        try
        {
            // Load the root element of the orders XML file
            XElement root = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            // Select all orders, convert them to Order objects, and then apply the filter.
            return root.Elements("Order")
                .Select(ParseOrder)
                .FirstOrDefault(filter);
        }
        /// exception handling for parseOrder
        catch (FormatException ex)
        {
            throw new FormatException($"Failed to convert XML element to Order object: {ex.Message}");
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Reads all Order entities from the XML data source, with an optional filter.
    /// </summary>
    /// <param name="filter">An optional predicate function to filter the list of Orders.</param>
    /// <returns>An IEnumerable collection of matching Order objects.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        try
        {
            // Load the root element of the orders XML file
            XElement root = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            // Convert all Order elements to Order objects
            var orders = root.Elements("Order").Select(ParseOrder);

            // Return all orders or the filtered list
            return filter == null ? orders : orders.Where(filter);
        }
        /// exception handling for parseOrder
        catch (FormatException ex)
        {
            throw new FormatException($"Failed to convert XML element to Order object: {ex.Message}");
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Updates an existing Order entity in the XML data source.
    /// </summary>
    /// <param name="item">The Order object with the updated values. The Id must match an existing Order.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if no Order with the given ID is found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        try
        {
            // Load the root element of the orders XML file
            XElement root = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

            // Find the element to update by its ID
            XElement? toUpdate = root.Elements("Order")
                .FirstOrDefault(e => (int?)e.Element("Id") == item.Id);

            // Check if the Order was found
            if (toUpdate == null)
                throw new DO.DalDoesNotExistException($"Order with ID={item.Id} does not exist");

            // Replace the old element with a new element containing the updated values
            toUpdate.Remove();
            root.Add(createOrderElement(item));

            // Save the updated list back to the XML file
            XMLTools.SaveListToXMLElement(root, Config.s_orders_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Converts an XElement representing an Order into a DO.Order structure.
    /// </summary>
    /// <param name="e">The XElement to parse.</param>
    /// <returns>A new DO.Order object.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    private static Order ParseOrder(XElement e) => new DO.Order
    {
        /// Mandatory fields conversion, uses extension methods (ToIntNullable, ToDateTimeNullable, etc.)
        Id = e.ToIntNullable("Id") ?? throw new FormatException("can't convert Id"),
        TimeOpenOrder = e.ToDateTimeNullable("TimeOpenOrder") ?? throw new FormatException("can't convert TimeOpenOrder"),
        Longitude = e.ToDoubleNullable("Longitude") ?? throw new FormatException("can't convert Longitude"),
        Latitude = e.ToDoubleNullable("Latitude") ?? throw new FormatException("can't convert Latitude"),
        TypeOfTheOrder = e.ToEnumNullable<OrderType>("TypeOfTheOrder") ?? throw new FormatException("can't convert TypeOfTheOrder"),

        /// Non-critical string/bool conversions (defaults to empty string or false if missing)
        Description = (string?)e.Element("Description") ?? string.Empty,
        Address = (string?)e.Element("Address") ?? string.Empty,
        CustomerName = (string?)e.Element("CustomerName") ?? string.Empty,
        CustomerPhone = (string?)e.Element("CustomerPhone") ?? string.Empty,
        Fragile = (bool?)e.Element("Fragile") ?? false,
        RequiresCooling = (bool?)e.Element("RequiresCooling") ?? false,
        HazardousMaterials = (bool?)e.Element("HazardousMaterials") ?? false,

        /// Nullable field conversion
        Volume = e.ToDoubleNullable("Volume"),
        WeightKg = e.ToDoubleNullable("WeightKg")
    };

    /// <summary>
    /// Private helper method to create the XML element structure for a single Order object.
    /// </summary>
    /// <param name="item">The Order object to convert to XML.</param>
    /// <returns>An XElement containing all Order properties as child elements.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    private XElement createOrderElement(DO.Order item)
    {
        var orderElement = new XElement("Order",
            new XElement("Id", item.Id),
            new XElement("TimeOpenOrder", item.TimeOpenOrder),
            new XElement("TypeOfTheOrder", item.TypeOfTheOrder.ToString()),
            new XElement("Description", item.Description),
            new XElement("Address", item.Address),
            new XElement("Longitude", item.Longitude),
            new XElement("Latitude", item.Latitude),
            new XElement("CustomerName", item.CustomerName),
            new XElement("CustomerPhone", item.CustomerPhone),
            new XElement("Fragile", item.Fragile),
            new XElement("RequiresCooling", item.RequiresCooling),
            new XElement("HazardousMaterials", item.HazardousMaterials)
        );

        if (item.Volume != null)
            orderElement.Add(new XElement("Volume", item.Volume.Value));

        if (item.WeightKg != null)
            orderElement.Add(new XElement("WeightKg", item.WeightKg.Value));

        return orderElement;
    }
}