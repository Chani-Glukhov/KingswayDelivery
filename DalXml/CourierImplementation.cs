namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

/// <summary>
/// Implementation of the ICourier interface using XML files and LINQ to XML logic.
/// This class handles all CRUD operations for Courier entities.
/// </summary>
internal class CourierImplementation : ICourier
{
    /// <summary>
    /// Helper method to convert an XElement (XML node) into a Courier data object (DO.Courier).
    /// </summary>
    /// <param name="c">The XElement representing a single Courier.</param>
    /// <returns>A fully populated Courier object.</returns>
    /// <exception cref="FormatException">Thrown if mandatory fields (Id, TimeStartWork, ShippingType) fail conversion.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    static Courier getCourier(XElement c)
    {
        return new DO.Courier()
        {
            /// Mandatory fields conversion, uses extension methods (ToIntNullable, ToDateTimeNullable, etc.)
            Id = c.ToIntNullable("Id") ?? throw new FormatException("can't convert id"),
            TimeStartWork = c.ToDateTimeNullable("TimeStartWork") ?? throw new FormatException("can't convert TimeStartWork"),

            /// Non-critical string/bool conversions (defaults to empty string or false if missing)
            Name = (string?)c.Element("Name") ?? string.Empty,
            Phone = (string?)c.Element("Phone") ?? string.Empty,
            Email = (string?)c.Element("Email") ?? string.Empty,
            Password = (string?)c.Element("Password") ?? string.Empty,
            IsActive = (bool?)c.Element("IsActive") ?? false,

            /// Nullable field conversion
            MaxDistance = c.ToDoubleNullable("MaxDistance"),

            /// Enum conversion (mandatory)
            ShippingType = c.ToEnumNullable<Shipping>("ShippingType") ?? throw new FormatException("can't convert ShippingType"),
        };
    }

    /// <summary>
    /// Creates a new Courier entry in the XML file (CRUD: Create).
    /// </summary>
    /// <param name="item">The Courier object to add.</param>
    /// <exception cref="DalAlreadyExistsException">Thrown if a Courier with the same ID already exists.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Courier item)
    {
        try
        {
            /// 1. Pre-check: Verify ID uniqueness.
            if (Read(item.Id) is not null)
                throw new DO.DalAlreadyExistsException($"Courier with ID={item.Id} already exists");

            /// 2. Load: Load the XML root element into memory.
            XElement couriersRootElem = XMLTools.LoadListFromXMLElement(Config.s_couriers_xml);

            /// 3. Modify: Add the new Courier as an XElement to the root element in memory.
            couriersRootElem.Add(createCourierElement(item));

            /// 4. Save: Save the entire updated list back to the XML file.
            XMLTools.SaveListToXMLElement(couriersRootElem, Config.s_couriers_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception

        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes a specific Courier by ID from the XML file (CRUD: Delete).
    /// </summary>
    /// <param name="id">The ID of the Courier to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the Courier is not found.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        try
        {
            /// 1. Load: Load the XML root element into memory.
            XElement couriersRootElem = XMLTools.LoadListFromXMLElement(Config.s_couriers_xml);

            /// 2. Modify: Find the element using LINQ, check for existence, and remove it from memory.
            (couriersRootElem.Elements().FirstOrDefault(c => (int?)c.Element("Id") == id)
                ?? throw new DO.DalDoesNotExistException($"Courier with ID={id} does Not exist"))
                .Remove();

            /// 3. Save: Save the updated list back to the XML file.
            XMLTools.SaveListToXMLElement(couriersRootElem, Config.s_couriers_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes all Courier entries by clearing all child elements from the XML root.
    /// </summary>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        try
        {
            /// 1. Load: Load the XML root element into memory.
            XElement couriersRootElem = XMLTools.LoadListFromXMLElement(Config.s_couriers_xml);

            /// 2. Modify: Remove all Courier elements from the root.
            couriersRootElem.RemoveAll();

            /// 3. Save: Save the now-empty root element back to the XML file.
            XMLTools.SaveListToXMLElement(couriersRootElem, Config.s_couriers_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves a single Courier object by ID (CRUD: Read).
    /// This uses efficient LINQ to XML filtering before object conversion.
    /// </summary>
    /// <param name="id">The ID of the Courier to retrieve.</param>
    /// <returns>The Courier object, or null if not found.</returns>
    /// <exception cref="FormatException">Thrown if XML data is corrupted and conversion fails.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id)
    {
        try
        {
            /// 1. Load & Find: Find the XElement by Id using LINQ to XML.
            XElement? courierElem =
            XMLTools.LoadListFromXMLElement(Config.s_couriers_xml).Elements().FirstOrDefault(c => (int?)c.Element("Id") == id);

            /// 2. Convert: If found, convert the XElement to a Courier object.
            return courierElem is null ? null : getCourier(courierElem);
        }
        /// exception handling for getcourierexception
        catch (FormatException ex)
        {
            throw new FormatException($"Failed to convert XML element to Courier object: {ex.Message}");
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves a single Courier object based on a custom filter predicate (CRUD: Read).
    /// </summary>
    /// <param name="filter">The predicate function used for filtering.</param>
    /// <returns>The first Courier object matching the filter, or null.</returns>
    /// <exception cref="FormatException">Thrown if XML data is corrupted and conversion fails.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter)
    {
        try
        {
            /// 1. Load & Convert: Load all elements and convert them to Courier objects (Select).
            /// 2. Find: Apply the filter on the resulting list of Courier objects.
            return XMLTools.LoadListFromXMLElement(Config.s_couriers_xml).Elements().Select(c => getCourier(c)).FirstOrDefault(filter);
        }
        /// exception handling for getcourierexception
        catch (FormatException ex)
        {
            throw new FormatException($"Failed to convert XML element to Courier object: {ex.Message}");
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }


    /// <summary>
    /// Retrieves all Courier objects, with an optional filter (CRUD: ReadAll).
    /// </summary>
    /// <param name="filter">The optional predicate function used for filtering.</param>
    /// <returns>An IEnumerable of matching Courier objects.</returns>
    /// <exception cref="FormatException">Thrown if XML data is corrupted and conversion fails.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? filter = null)
    {
        try
        {
            /// 1. Load & Convert: Load all elements and convert them to Courier objects (Select).
            /// 2. Filter: Apply the optional filter using the .Where() clause.
            return XMLTools.LoadListFromXMLElement(Config.s_couriers_xml).Elements().Select(c => getCourier(c)).Where(c => filter == null || filter(c));
        }
        /// exception handling for getcourierexception
        catch (FormatException ex)
        {
            throw new FormatException($"Failed to convert XML element to Courier object: {ex.Message}");
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }
    }

    /// <summary>
    /// Updates an existing Courier entry in the XML file using a Remove-and-Add strategy (CRUD: Update).
    /// </summary>
    /// <param name="item">The updated Courier object.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the Courier is not found.</exception>
    /// <exception cref="DalXMLFileLoadCreateException">Thrown on file/IO errors.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Courier item)
    {
        try
        {
            /// 1. Load: Load the XML root element into memory.
            XElement couriersRootElem = XMLTools.LoadListFromXMLElement(Config.s_couriers_xml);

            /// 2. Modify (Remove Old): Find the old element by ID and remove it from memory.
            (couriersRootElem.Elements().FirstOrDefault(c => (int?)c.Element("Id") == item.Id)
            ?? throw new DO.DalDoesNotExistException($"Courier with ID={item.Id} does Not exist"))
            .Remove();

            /// 3. Modify (Add New): Add the updated Courier object (as a new XElement) to the list.
            couriersRootElem.Add(createCourierElement(item));

            /// 4. Save: Save the entire updated list back to the XML file.
            XMLTools.SaveListToXMLElement(couriersRootElem, Config.s_couriers_xml);
        }
        /// Exception handling for savelisttoxmlelementexception and loadlistfromxmlelementexception
        catch (DalXMLFileLoadCreateException ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create or load XML file: {ex.Message}");
        }

    }

    /// <summary>
    /// Private helper method to create the XML element structure for a single Courier object.
    /// </summary>
    /// <param name="item">The Courier object to convert to XML.</param>
    /// <returns>An XElement containing all Courier properties as child elements.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    private XElement createCourierElement(Courier item)
    {
        var courierElement = new XElement("Courier",
            new XElement("Id", item.Id),
            new XElement("TimeStartWork", item.TimeStartWork),
            new XElement("Name", item.Name),
            new XElement("Phone", item.Phone),
            new XElement("Email", item.Email),
            new XElement("Password", item.Password),
            new XElement("IsActive", item.IsActive),
            new XElement("ShippingType", item.ShippingType.ToString())
        );

        if (item.MaxDistance != null)
            courierElement.Add(new XElement("MaxDistance", item.MaxDistance));

        return courierElement;
    }
}