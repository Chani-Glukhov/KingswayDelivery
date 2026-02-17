namespace BO;

// All custom exception classes in the Business Logic layer inherit from the base System.Exception class
// and are marked as [Serializable] for proper handling across application domains.

/// <summary>
/// Exception thrown when an attempt is made to create an entity that already exists in the system (e.g., adding a courier with an existing ID).
/// </summary>
[Serializable]
public class BlAlreadyExistsException : Exception
{
    // Default constructor that accepts a message.
    public BlAlreadyExistsException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception (used for wrapping DAL exceptions).
    public BlAlreadyExistsException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown for general, unexpected errors during the execution of business logic operations.
/// This typically wraps low-level technical or unknown failures.
/// </summary>
[Serializable]
public class BlProcessingException : Exception
{
    // Default constructor that accepts a message.
    public BlProcessingException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlProcessingException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a network or HTTP request fails during an operation (e.g., failure in connecting to external mapping services).
/// </summary>
[Serializable]
public class BlHttpRequestException : Exception
{
    // Default constructor that accepts a message.
    public BlHttpRequestException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlHttpRequestException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when an operation requires a specific user (e.g., login attempt) but the provided user ID does not exist.
/// </summary>
[Serializable]
public class BlUserNotFoundException : Exception
{
    // Default constructor that accepts a message.
    public BlUserNotFoundException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlUserNotFoundException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when the input provided by the user or client does not meet validation rules (e.g., invalid ID format, incorrect password).
/// </summary>
[Serializable]
public class BlInvalidInputException : Exception
{
    // Default constructor that accepts a message.
    public BlInvalidInputException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlInvalidInputException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when the internal state of an entity or system is inconsistent with the requested operation (e.g., trying to ship an already delivered order).
/// </summary>
[Serializable]
public class BlInvalidDataException : Exception
{
    // Default constructor that accepts a message.
    public BlInvalidDataException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlInvalidDataException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a user attempts an operation without the required permissions or authentication (e.g., non-manager trying to delete an order).
/// </summary>
[Serializable]
public class BlUnauthorizedAccessException : Exception
{
    // Default constructor that accepts a message.
    public BlUnauthorizedAccessException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlUnauthorizedAccessException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a resource or operation is temporarily unavailable (e.g., courier not available due to being busy with another delivery).
/// </summary>
[Serializable]
public class BLTemporaryNotAvailableException : Exception
{
    // Default constructor that accepts a message.
    public BLTemporaryNotAvailableException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BLTemporaryNotAvailableException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when an entity required for an operation is not found in the system (e.g., searching for a non-existent order ID).
/// This often wraps a corresponding DAL 'DoesNotExist' exception.
/// </summary>
[Serializable]
public class BlDoesNotExistException : Exception
{
    // Default constructor that accepts a message.
    public BlDoesNotExistException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlDoesNotExistException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown specifically when there is a failure in loading or creating the XML data file/storage at the BL level.
/// </summary>
[Serializable]
public class BlXMLFileLoadCreateException : Exception
{
    // Default constructor that accepts a message.
    public BlXMLFileLoadCreateException(string? message) : base(message) { }

    // Constructor that accepts a message and an inner exception.
    public BlXMLFileLoadCreateException(string message, Exception innerException)
        : base(message, innerException) { }
}