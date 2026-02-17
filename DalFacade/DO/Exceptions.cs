namespace DO;

/// <summary>
/// exception that is thrown when a requested data access layer (DAL) entity does not exist.
/// </summary>
[Serializable]
public class DalDoesNotExistException(string? message) : Exception(message) { }


/// <summary>
/// exception that is thrown when a requested data access layer (DAL) entity already exists.
/// and the requested isn't allowed to be duplicated.(for example: adding a new entity with an ID that is already in use)
/// </summary>
[Serializable]
public class  DalAlreadyExistsException(string? message) : Exception(message) { }

/// <summary>
/// exception that is thrown when an invalid operation or request is made in the data access layer (DAL).
/// and the requested operation violates the rules or constraints of the DAL.
/// </summary>
[Serializable]
public class InvalidInputException(string? message) : Exception(message) { }

/// <summary>
/// exception that is thrown when there is an error loading or creating the XML file used for data storage in the data access layer (DAL).
/// and the requested file cannot be accessed or created.
/// </summary>
[Serializable]
public class DalXMLFileLoadCreateException(string? message) : Exception(message) { }
