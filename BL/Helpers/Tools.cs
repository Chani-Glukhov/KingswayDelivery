using DalApi;
using System;
using System.Text.Json;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Collections.Concurrent;


namespace Helpers;

/// <summary>
/// Provides general utility and extension methods for the application.
/// This class is internal, meaning it's only accessible within this assembly.
/// the class includes methods for reflection-based object reporting,
/// </summary>
internal static class Tools
{
    /// <summary>
    /// Cache for storing previously calculated distances between coordinate pairs.
    /// </summary>
    private static readonly ConcurrentDictionary<(string, double, double, double, double), double> _distanceCache = new();

    /// <summary>
    /// Provides access to the data store (DAL) operations using the Factory method.
    /// This is how the BL layer reads and writes data.
    /// </summary>
    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Represents the average radius of the Earth in kilometers (km), 
    /// used for geographical calculations like distance (e.g., Haversine formula).
    /// The value 6371.0 is the standardized mean Earth radius.
    /// </summary>
    private const double earthRadiusKm = 6371.0;

    /// <summary>
    /// LocationIQ API Key used for accessing geographical services such as Geocoding and Routing.
    /// </summary>
    private const string locationIqApiKey = Secrets.LocationIqApiKey;

    /// <summary>
    /// Generates a detailed string representation of any given object (T) 
    /// by using Reflection to read all its public properties.
    /// <typeparam name="T">The type of the object being extended (e.g., BO.Order).</typeparam>
    /// <param name="t">The object instance for which to generate the string report.</param>
    /// <returns>A multi-line string containing the name and value of every public property.
    /// This method is designed to handle collections (Lists) by going "deep" 
    /// to print their contents (a key feature for Partial Data Structures).</returns>
    /// exception cref="BO.BlProcessingException">Thrown if there is an error during reflection processing.</exception>
    /// </summary>
    public static string ToStringProperty<T>(this T t)
    {
        try
        {
            // Initializes an empty string to build the final report. 
            string str = "";

            // Get All Properties (Reflection)
            // Uses Reflection (typeof(T).GetProperties()) to read the object's structure 
            // and find all its public properties (like OrderId, CustomerName, DeliveryList).
            foreach (PropertyInfo item in typeof(T).GetProperties())
            {
                // Retrieve Property Value
                // Gets the actual data value stored in the object 't' for the current property 'item'.
                var value = item.GetValue(t, null);

                // Appends the property name followed by a colon and a space to the report.
                str += item.Name + ": ";

                // Check for Collections (Going Deep)
                // Checks if the value is a collection (IEnumerable) BUT NOT a standard string.
                // This is the logic to handle lists (PDS requirement).
                if (value is not string && value is IEnumerable)
                {
                    str += "\n\n";

                    // CRITICAL WARNING: This explicit cast to (IEnumerable<object>) is unsafe 
                    // and can cause runtime errors (InvalidCastException) if the collection 
                    // contains value types (like List<int> or List<DateTime>).
                    foreach (var it in (IEnumerable<object>)value)
                    {

                        // Appends the detailed string representation of the item in the list,
                        // followed by a new line. (e.g., the full details of a DeliveryInList object).
                        str += it?.ToString() + '\n';
                    }
                }
                // Handle Simple Values (Primitives, Strings, Nulls)
                else
                {
                    // For DateTime objects, use a specific format to avoid locale-based formatting issues.
                    if (value is DateTime dateTime)
                    {
                        str += dateTime.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) + '\n';

                    }
                    else
                    {
                        // Appends the value of the property to the string. 
                        // The 'value?.ToString()' uses the Null-Conditional Operator to safely call ToString() 
                        // only if 'value' is not null. If it's null, it returns null, which is then concatenated 
                        // as an empty string, preventing a crash.
                        str += value?.ToString() + '\n';
                    }
                }
            }
            // Return Final Report
            return str;
        }
        /// exeption BlProcessingException
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Reflection processing failed for object of type {typeof(T).Name}. Details: {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates the geographical coordinates (Latitude and Longitude) for a given address 
    /// by utilizing the LocationIQ geocoding service.
    /// </summary>
    /// <param name="address">The physical address to be converted into coordinates.</param>
    /// <returns>A Task representing the asynchronous operation. The result is a Tuple 
    /// containing the Latitude and Longitude.</returns>
    /// <exception cref="ArgumentException">Thrown if the address parameter is null or empty 
    /// (due to validation within the called method).</exception>
    /// <exception cref="BO.HttpRequestException">Thrown if there is a network error, 
    /// an invalid API key, or failure in processing the geocoding response.</exception>
    internal static async Task<(double Latitude, double Longitude)> CalculatingCoordinatesByAddress(string address)
    {
        // The API Key is hardcoded here, which is generally discouraged in production code.
        // This call forwards the address and API Key to the core geocoding function.
        return await GeocodeLocationIQAsync(address, locationIqApiKey);
    }

    /// <summary>
    /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "How do I call the LocationIQ API to get coordinates from an address? Handle the network part."
    /// Converts a textual address into geographical coordinates (Latitude, Longitude) using the LocationIQ API.
    /// </summary>
    /// <param name="address">The physical address requested for geocoding.</param>
    /// <param name="apiKey">The personal API key (access token) from LocationIQ.</param>
    /// <returns>A Tuple containing the latitude (lat) and longitude (lon).</returns>
    /// <exception cref="ArgumentException">Thrown if the address or apiKey parameters are null or empty.</exception>
    /// <exception cref="Exception">Thrown if no geocoding results are found.</exception>
    /// <exception cref="BO.HttpRequestException">Thrown for network/API errors or issues processing the response.</exception>
    internal static async Task<(double lat, double lon)> GeocodeLocationIQAsync(string address, string apiKey)
    {
        // Validate input parameters to prevent network requests with invalid data.
        if (string.IsNullOrEmpty(address))
            return (0, 0);

        if (string.IsNullOrEmpty(apiKey))
            return (0, 0);

        // 1. URL Encoding: Use Uri.EscapeDataString for robust, URL-safe data encoding.
        string encoded = Uri.EscapeDataString(address);

        // 2. API URL Construction: Include the API key, the encoded query (q), and format (json).
        // LocationIQ's endpoint for forward geocoding is search.php.
        string url =
            $"https://us1.locationiq.com/v1/search.php?key={apiKey}&q={encoded}&format=json&limit=1";

        // 3. Create and Execute the HTTP Request
        using var http = new HttpClient();

        // Set User-Agent header as a best practice for API consumption.
        http.DefaultRequestHeaders.UserAgent.ParseAdd("dotNet5786_8749_2188");

        try
        {
            // Execute the GET request and await the JSON response string.
            string json = await http.GetStringAsync(url);

            // 4. Response Extraction using System.Text.Json
            using JsonDocument doc = JsonDocument.Parse(json);  // ✅ System.Text.Json
            JsonElement root = doc.RootElement;

            // Validation
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
            {
                return (0, 0);
            }

            // Extract values
            JsonElement firstElement = root[0];
            string latStr = firstElement.GetProperty("lat").GetString() ?? "0";
            string lonStr = firstElement.GetProperty("lon").GetString() ?? "0";

            // 5. Convert Coordinates to double
            // Use InvariantCulture to ensure correct parsing of the decimal point ('.') regardless of local settings.
            double lat = double.Parse(latStr, CultureInfo.InvariantCulture);
            double lon = double.Parse(lonStr, CultureInfo.InvariantCulture);

            return (lat, lon);
        }
        ///exception BO.HttpRequestException
        catch (Exception)
        {
            return (0, 0);
        }
    }

    /// <summary>
    /// /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "How to calculate air distance between two latitude and longitude points in C# using the Haversine formula?"
    /// Calculates the great-circle distance (air distance) in kilometers (km) 
    /// between two geographical coordinates (Latitude and Longitude) using the Haversine formula.
    /// <param name="lat1">Latitude of the first point (in degrees).</param>
    /// <param name="lon1">Longitude of the first point (in degrees).</param>
    /// <param name="lat2">Latitude of the second point (in degrees).</param>
    /// <param name="lon2">Longitude of the second point (in degrees).</param>
    /// <returns>The calculated distance between the two points in kilometers.</returns>
    /// </summary>
    internal static double AirDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        // Convert the difference in latitude and longitude from degrees to radians.
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        // Convert starting coordinates to radians for the formula.
        lat1 = ToRadians(lat1);
        lat2 = ToRadians(lat2);

        // Haversine formula core calculation: a = sin²(Δφ/2) + cos(φ1) * cos(φ2) * sin²(Δλ/2)
        double a =
            Math.Pow(Math.Sin(dLat / 2), 2) +
            Math.Cos(lat1) * Math.Cos(lat2) *
            Math.Pow(Math.Sin(dLon / 2), 2);

        // Calculate the angular distance in radians: c = 2 * atan2(√a, √(1−a))
        // Note: Math.Asin is equivalent to atan2(√a, √(1-a)) when a <= 1.
        double c = 2 * Math.Asin(Math.Sqrt(a));

        // Calculate final distance: d = R * c
        // EarthRadiusKm is the defined mean Earth radius (~6371.0 km).
        return earthRadiusKm * c;
    }

    /// <summary>
    /// /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "Degrees to radians conversion function."
    /// Converts an angle measurement from degrees to radians.
    /// This is a utility function required for most trigonometric geographical calculations.
    /// </summary>
    /// <param name="angle">The angle in degrees (e.g., Latitude or Longitude).</param>
    /// <returns>The equivalent angle in radians.</returns>
    internal static double ToRadians(double angle) =>
        Math.PI * angle / 180.0;

    /// <summary>
    /// /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "Need a function that uses LocationIQ to calculate road distance between two coordinates. returning the distance in kilometers."
    /// Core method to calculate the road distance in kilometers between two geographical points 
    /// using the LocationIQ routing service.
    /// </summary>
    /// <param name="lat1">Latitude of the origin point (in degrees).</param>
    /// <param name="lon1">Longitude of the origin point (in degrees).</param>
    /// <param name="lat2">Latitude of the destination point (in degrees).</param>
    /// <param name="lon2">Longitude of the destination point (in degrees).</param>
    /// <param name="profile">The travel mode (e.g., "driving", "walking", "cycling").</param>
    /// <param name="apiKey">The personal LocationIQ API key.</param>
    /// <returns>The calculated distance in kilometers (km) following the road network.</returns>
    /// <exception cref="ArgumentException">Thrown if the profile parameter is null or empty.</exception>
    /// <exception cref="Exception">Thrown if the API returns a response but no route is found between the points.</exception>
    /// <exception cref="BO.HttpRequestException">Thrown for network or general API errors (e.g., invalid API key, server down).</exception>
    internal static async Task<double> LocationIQDistanceKmAsync(double lat1, double lon1, double lat2, double lon2, string profile, string apiKey)
    {
        // Check Cache First
        var cacheKey = (profile, lat1, lon1, lat2, lon2);
        if (_distanceCache.TryGetValue(cacheKey, out double cachedDistance))
            return cachedDistance;

        // 1. Input Validation: Ensure the profile parameter is provided
        if (string.IsNullOrEmpty(profile))
            throw new ArgumentException("Profile cannot be null or empty.", nameof(profile));

        // 2. URL Construction: Build the API URL. 
        // LocationIQ Routing uses the format: /directions/{profile}/{lon1},{lat1};{lon2},{lat2}?key={apiKey}
        string url = $"https://us1.locationiq.com/v1/directions/{profile}/{lon1},{lat1};{lon2},{lat2}?key={apiKey}&overview=false";

        // 3. HTTP Request Setup
        using var http = new HttpClient();
        http.DefaultRequestHeaders.UserAgent.ParseAdd("CSharpApp/1.0");
        try
        {
            // 4. Execute Request and Deserialize Response
            string json = await http.GetStringAsync(url);

            // Deserialization using System.Text.Json
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            // Validation
            if (!root.TryGetProperty("code", out JsonElement codeElement) ||
                codeElement.GetString() != "Ok" ||
                !root.TryGetProperty("routes", out JsonElement routesElement) ||
                routesElement.ValueKind != JsonValueKind.Array ||
                routesElement.GetArrayLength() == 0)
            {
                // Extract code safely, defaulting to "N/A" if missing.
                string? statusCode = codeElement.GetString();
                throw new Exception($"Routing failed. Status code: {statusCode ?? "N/A"}. No route found.");
            }

            // Extraction
            JsonElement firstRoute = routesElement[0];
            double meters = firstRoute.GetProperty("distance").GetDouble();

            // Ensure distance is valid before dividing
            if (meters <= 0.0)
            {
                throw new Exception("Routing succeeded, but returned zero or negative distance.");
            }
            double distanceKm = meters / 1000.0;
            _distanceCache.TryAdd(cacheKey, distanceKm);

            return distanceKm; // Convert to kilometers
        }
        /// exception BO.HttpRequestException
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Error during LocationIQ routing request: {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates the walking distance in kilometers between two points 
    /// using the LocationIQ service ('walking' profile).
    /// </summary>
    /// <param name="lat1">Latitude of the origin point (in degrees).</param>
    /// <param name="lon1">Longitude of the origin point (in degrees).</param>
    /// <param name="lat2">Latitude of the destination point (in degrees).</param>
    /// <param name="lon2">Longitude of the destination point (in degrees).</param>
    /// <param name="apiKey">The personal LocationIQ API key.</param>
    /// <returns>The calculated distance in kilometers.</returns>
    internal static async Task<double> LocationIQWalkingDistanceKmAsync(double lat1, double lon1, double lat2, double lon2)
        => await LocationIQDistanceKmAsync(lat1, lon1, lat2, lon2, "walking", locationIqApiKey); // Simply calls the core method with the specific profile "walking".

    /// <summary>
    /// Calculates the driving distance in kilometers between two points 
    /// using the LocationIQ service ('driving' profile).
    /// </summary>
    /// <param name="lat1">Latitude of the origin point (in degrees).</param>
    /// <param name="lon1">Longitude of the origin point (in degrees).</param>
    /// <param name="lat2">Latitude of the destination point (in degrees).</param>
    /// <param name="lon2">Longitude of the destination point (in degrees).</param>
    /// <param name="apiKey">The personal LocationIQ API key.</param>
    /// <returns>The calculated distance in kilometers.</returns>
    internal static async Task<double> LocationIQDrivingDistanceKmAsync(double lat1, double lon1, double lat2, double lon2)
        => await LocationIQDistanceKmAsync(lat1, lon1, lat2, lon2, "driving", locationIqApiKey); // Simply calls the core method with the specific profile "driving".

    /// <summary>
    /// get the user role by user id
    /// </summary>
    /// <param name="UserId"> the id of the user</param>
    /// <returns> enum BO.UserRole </returns>
    /// <exception cref="BO.BlUserNotFoundException"></exception>
    internal static BO.UserRole GetUserRole(int UserId)
    {

        ///check if the user id is of manager
        lock (AdminManager.BlMutex)
            if (UserId == s_dal.Config.ManagerId) return BO.UserRole.Manager;

        DO.Courier? courier;
        lock (AdminManager.BlMutex)
            courier = s_dal.Courier.Read(UserId);

        if (courier == null)
            /// if not found throw exception BlUserNotFoundException
            throw new BO.BlUserNotFoundException($"User with ID {UserId} not found.");
        return BO.UserRole.Courier;
    }

    /// <summary>
    /// get the user password by user id
    /// </summary>
    /// <param name="UserId"> the id of the user</param>
    /// <returns> the password of the user</returns>
    /// <exception cref="BO.BlUserNotFoundException"></exception>
    internal static string GetUserPassword(int UserId)
    {
        lock (AdminManager.BlMutex)
        {
            if (UserId == s_dal.Config.ManagerId)
                return s_dal.Config.ManagerPassword;

            else
            {
                var courier = s_dal.Courier.Read(UserId);
                if (courier == null)
                    /// if not found throw exception BlUserNotFoundException
                    throw new BO.BlUserNotFoundException($"User with ID {UserId} not found.");
                return courier.Password;
            }
        }
    }

    /// <summary>
    /// checks if the password is strong enough
    /// </summary>
    /// <param name="password"> the password to check</param>
    /// <returns>true if the password is strong enough; otherwise, false.</returns>
    internal static bool IsStrongPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        if (password.Length < 8)
            return false;

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSymbol = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
            else hasSymbol = true;
        }

        return hasUpper && hasLower && hasDigit && hasSymbol;
    }

    /// <summary>
    /// calculates the travel time based on distance and speed
    /// </summary>
    /// <param name="distanceKm">The distance in kilometers.</param>
    /// <param name="speedKmH">The speed in kilometers per hour.</param>
    /// <returns>The estimated travel time.</returns>
    /// <exception cref="BO.BlInvalidInputException">Thrown when speed is zero or negative.</exception>
    internal static TimeSpan CalculateTravelTime(double distanceKm, double speedKmH)
    {
        if (speedKmH <= 0)
            throw new BO.BlInvalidInputException("Speed must be positive");

        double hours = distanceKm / speedKmH;// time = distance / speed
        return TimeSpan.FromHours(hours);// convert hours to TimeSpan
    }

    /// <summary>
    /// get the actual road distance in kilometers between the company and the customer
    /// </summary>
    /// <param name="customerLat">the latitude of the customer</param>
    /// <param name="customerLon">the longitude of the customer</param>
    /// <param name="type">the type of shipping</param>
    /// <returns>the actual road distance in kilometers</returns>
    /// <exception cref="BO.BlInvalidInputException"></exception>
    internal static async Task<double> GetActualRoadDistanceKmAsync(double customerLat, double customerLon, DO.Shipping type)
    {
        double compLat;
        double compLon;
        lock (AdminManager.BlMutex) // stage 7
        {
            compLat = s_dal.Config.Latitude ?? throw new BO.BlInvalidInputException("Company lat missing");
            compLon = s_dal.Config.Longitude ?? throw new BO.BlInvalidInputException("Company lon missing");
        }

        string profile = type switch
        {
            DO.Shipping.Leg or DO.Shipping.Bike => "walking",
            DO.Shipping.Motorcycle or DO.Shipping.Car => "driving",
            _ => throw new BO.BlInvalidInputException("Unknown shipping type")
        };

        return await LocationIQDistanceKmAsync(compLat, compLon, customerLat, customerLon, profile, locationIqApiKey);
    }

    /// <summary>
    /// Checks whether an email address is valid according to basic rules.
    /// This method does not use regex, only simple structural checks.
    /// </summary>
    /// <param name="email">The email address to validate.</param>
    /// <returns>True if the email format is valid; otherwise false.</returns>
    internal static bool IsValidEmail(string email)
    {
        /// Email cannot be empty or whitespace
        if (string.IsNullOrWhiteSpace(email))
            return false;

        email = email.Trim();

        /// Must contain exactly one '@'
        int atIndex = email.IndexOf('@');
        if (atIndex <= 0 || atIndex != email.LastIndexOf('@'))
            return false;

        /// Split into local part (before '@') and domain part (after '@')
        string local = email[..atIndex];
        string domain = email[(atIndex + 1)..];

        /// Local part must not be empty
        if (local.Length == 0)
            return false;

        /// Domain cannot start or end with a dot
        if (domain.StartsWith('.') || domain.EndsWith('.'))
            return false;

        /// Domain must contain at least one dot, not at the start or end
        int dotIndex = domain.IndexOf('.');
        if (dotIndex <= 0 || dotIndex == domain.Length - 1)
            return false;

        /// Domain cannot contain consecutive dots
        if (domain.Contains(".."))
            return false;

        /// All checks passed — email is valid
        return true;
    }

    /// <summary>
    /// Validates a phone number using simple structural rules.
    /// Supports both local numbers and international numbers starting with '+'.
    /// </summary>
    /// <param name="phone">The phone number to validate.</param>
    /// <returns>True if the phone number format is valid; otherwise false.</returns>
    internal static bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        string cleanedPhone = new string(
            phone.Where(c => char.IsDigit(c) || c == '+' || c == '*' || c == '#').ToArray()
        );

        if (cleanedPhone.StartsWith('+'))
        {
            if (cleanedPhone.Length < 9 || cleanedPhone.Length > 17)
                return false;
            return System.Text.RegularExpressions.Regex.IsMatch(
                cleanedPhone,
                @"^\+?[0-9]{7,17}$"
            );
        }

        // Israeli mobile: 05X-XXXXXXX = 10 digits (050, 052, 053, 054, 055, 058)
        // Israeli landline: 0X-XXXXXXX = 9 digits (02, 03, 04, 08, 09)

        // Mobile must be 10 digits and start with 05
        if (cleanedPhone.StartsWith("05"))
        {
            return cleanedPhone.Length == 10 &&
                   System.Text.RegularExpressions.Regex.IsMatch(cleanedPhone, @"^05[0-9]{8}$");
        }

        // Landline must be 9 digits and start with 02, 03, 04, 08, 09
        return cleanedPhone.Length == 9 &&
               System.Text.RegularExpressions.Regex.IsMatch(cleanedPhone, @"^0[2-4,8-9][0-9]{7}$");
    }

    /// <summary>
    /// Checks whether an ID number is valid.
    /// A valid ID must contain exactly 9 digits and cannot start with 0.
    /// </summary>
    /// <param name="id">The ID number to check.</param>
    /// <returns>True if the ID is valid; otherwise false.</returns>
    internal static bool IsValidId(int id)
    {
        return id >= 100000000 && id <= 999999999;
    }

    /// <summary>
    /// Validates a maximum allowed distance value.
    /// Null is considered valid.
    /// The distance must be non-negative and cannot exceed the configured maximum.
    /// </summary>
    /// <param name="distance">The distance to validate.</param>
    /// <returns>True if the distance is valid; otherwise false.</returns>
    internal static bool IsValidMaxDistance(double? distance)
    {
        if (distance is null)
            return true;

        if (distance < 0)
            return false;

        if (distance > s_dal.Config.MaximumAirDistance)
            return false;

        return true;
    }

    // AES-256 Secret Key - Used for two-way password encryption
    // This key must remain constant and secret - it is used to encrypt and decrypt all passwords
    // Key length: 32 characters = 256 bits (required for AES-256)
    private static readonly byte[] AesKey = Encoding.UTF8.GetBytes(Secrets.EncryptionKey);

    /// <summary>
    /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "How to implement AES-256 two-way encryption for passwords in C#? 
    /// I need to encrypt passwords so they can be decrypted later, using a secret key."
    /// 
    /// Encrypts a password using AES-256 symmetric encryption algorithm.
    /// This is a TWO-WAY encryption method, meaning the encrypted password can be decrypted
    /// back to its original form using the same secret key.
    /// 
    /// The method generates a random Initialization Vector (IV) for each encryption operation,
    /// ensuring that the same password encrypted multiple times will produce different ciphertext.
    /// 
    /// Output format: "IV:EncryptedData" where both parts are Base64 encoded.
    /// - IV (16 bytes): Random initialization vector, unique per encryption
    /// - EncryptedData: The AES-256 encrypted password
    /// </summary>
    /// <param name="password">The plain text password to encrypt.</param>
    /// <returns>Encrypted password string in format "IV:EncryptedData" (Base64 encoded).</returns>
    /// <exception cref="ArgumentException">Thrown if password is null, empty, or whitespace.</exception>
    internal static string EncryptPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be null or empty.", nameof(password));

        using (Aes aes = Aes.Create())
        {
            aes.Key = AesKey;
            aes.GenerateIV(); // Random IV for each encryption

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(password);
                    }
                }
                // Format: "IV:EncryptedData"
                return $"{Convert.ToBase64String(aes.IV)}:{Convert.ToBase64String(ms.ToArray())}";
            }
        }
    }

    /// <summary>
    /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "How to verify a plain text password against an AES encrypted password?
    /// I need to check if a user-entered password matches the stored encrypted version."
    /// 
    /// Verifies whether a plain text password matches an encrypted password.
    /// This method is used during user authentication (login) to validate credentials.
    /// 
    /// The verification process:
    /// 1. Extracts the IV from the stored encrypted password
    /// 2. Encrypts the user-entered password using the SAME IV
    /// 3. Compares the two encrypted results
    /// 4. Returns true if they match, false otherwise
    /// 
    /// This approach ensures passwords are NEVER decrypted in the application.
    /// Decryption is only possible with the external tool using the secret key.
    /// </summary>
    /// <param name="plainPassword">The plain text password entered by the user.</param>
    /// <param name="storedEncryptedPassword">The encrypted password stored in the database.</param>
    /// <returns>True if the passwords match; otherwise false.</returns>
    internal static bool VerifyPassword(string plainPassword, string storedEncryptedPassword)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            return false;

        if (string.IsNullOrWhiteSpace(storedEncryptedPassword))
            return false;

        // If stored password is not encrypted (no ':'), compare directly (backward compatibility)
        if (!storedEncryptedPassword.Contains(':'))
            return plainPassword == storedEncryptedPassword;

        try
        {
            // Extract IV from the stored encrypted password
            string[] parts = storedEncryptedPassword.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] storedIV = Convert.FromBase64String(parts[0]);
            byte[] storedEncryptedBytes = Convert.FromBase64String(parts[1]);

            // Encrypt the plain password using the SAME IV from stored password
            using (Aes aes = Aes.Create())
            {
                aes.Key = AesKey;
                aes.IV = storedIV; // Use the SAME IV as the stored password

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainPassword);
                        }
                    }

                    byte[] newEncryptedBytes = ms.ToArray();

                    // Compare the two encrypted byte arrays
                    if (storedEncryptedBytes.Length != newEncryptedBytes.Length)
                        return false;

                    for (int i = 0; i < storedEncryptedBytes.Length; i++)
                    {
                        if (storedEncryptedBytes[i] != newEncryptedBytes[i])
                            return false;
                    }

                    return true;
                }
            }
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "How to migrate existing plain text passwords to encrypted format in a database?
    /// I need to update all courier records to have encrypted passwords."
    /// 
    /// Migrates all courier passwords from plain text format to encrypted format.
    /// This method should be called once during database initialization to ensure
    /// all existing passwords are properly encrypted.
    /// 
    /// The migration process:
    /// 1. Reads all couriers from the database
    /// 2. For each courier, checks if password is already encrypted (contains ':')
    /// 3. If not encrypted, encrypts the password and updates the courier record
    /// 
    /// Passwords that are already encrypted (contain ':' separator) are skipped.
    /// </summary>
    /// <exception cref="BO.BlProcessingException">Thrown if migration fails for any courier.</exception>
    internal static void MigrateAllCourierPasswords()
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                var allCouriers = s_dal.Courier.ReadAll();

                foreach (var courier in allCouriers)
                {
                    // Check if password is already encrypted (contains ':')
                    if (!string.IsNullOrEmpty(courier.Password) && !courier.Password.Contains(':'))
                    {
                        string encryptedPassword = EncryptPassword(courier.Password);

                        var updatedCourier = new DO.Courier
                        {
                            Id = courier.Id,
                            Name = courier.Name,
                            Phone = courier.Phone,
                            Email = courier.Email,
                            Password = encryptedPassword,
                            IsActive = courier.IsActive,
                            TimeStartWork = courier.TimeStartWork,
                            MaxDistance = courier.MaxDistance,
                            ShippingType = courier.ShippingType
                        };

                        s_dal.Courier.Update(updatedCourier);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to migrate courier passwords: {ex.Message}");
        }
    }

    /// <summary>
    /// **AI Source Note:** This method was written with help from an AI.
    /// **Original Prompt:** "How to encrypt the manager/admin password stored in configuration?"
    /// 
    /// Migrates the manager password from plain text format to encrypted format.
    /// This method should be called once during database initialization to ensure
    /// the manager password is properly encrypted.
    /// 
    /// The migration process:
    /// 1. Reads the current manager password from configuration
    /// 2. Checks if password is already encrypted (contains ':')
    /// 3. If not encrypted, encrypts the password and updates the configuration
    /// 
    /// Passwords that are already encrypted (contain ':' separator) are skipped.
    /// </summary>
    /// <exception cref="BO.BlProcessingException">Thrown if migration fails.</exception>
    internal static void MigrateManagerPassword()
    {
        try
        {
            lock (AdminManager.BlMutex)
            {
                var config = s_dal.Config;

                if (!string.IsNullOrEmpty(config.ManagerPassword) && !config.ManagerPassword.Contains(':'))
                {
                    string encryptedPassword = EncryptPassword(config.ManagerPassword);
                    config.ManagerPassword = encryptedPassword;
                }
            }
        }
        catch (Exception ex)
        {
            throw new BO.BlProcessingException($"Failed to migrate manager password: {ex.Message}");
        }
    }



}