namespace Dal;

using DO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

static class XMLTools
{
    const string s_xmlDir = @"..\xml\";
    static XMLTools()
    {
        if (!Directory.Exists(s_xmlDir))
            Directory.CreateDirectory(s_xmlDir);
    }

    #region SaveLoadWithXMLSerializer
    public static void SaveListToXMLSerializer<T>(List<T> list, string xmlFileName) where T : class
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            using FileStream file = new(xmlFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
            new XmlSerializer(typeof(List<T>)).Serialize(file, list);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to create xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    public static List<T> LoadListFromXMLSerializer<T>(string xmlFileName) where T : class
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (!File.Exists(xmlFilePath)) return new();
            using FileStream file = new(xmlFilePath, FileMode.Open);
            XmlSerializer x = new(typeof(List<T>));
            return x.Deserialize(file) as List<T> ?? new();
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to load xml file: {xmlFilePath}, {ex.Message}");
        }
    }
    #endregion

    #region SaveLoadWithXElement
    public static void SaveListToXMLElement(XElement rootElem, string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            rootElem.Save(xmlFilePath);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to create xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    public static XElement LoadListFromXMLElement(string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (File.Exists(xmlFilePath))
                return XElement.Load(xmlFilePath);
            XElement rootElem = new(xmlFileName);
            rootElem.Save(xmlFilePath);
            return rootElem;
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to load xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    #endregion

    #region XmlConfig
    public static int GetAndIncreaseConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        int nextId = root.ToIntNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        root.Element(elemName)?.SetValue((nextId + 1).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
        return nextId;
    }
    public static int GetConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        int num = root.ToIntNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return num;
    }

    /// <summary>
    /// method to get string? value from config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name to get</param>
    /// <returns>elemnt value</returns>
    /// <exception cref="FormatException">if the string is null</exception>
    public static string? GetConfigStrNullableVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        return (string)root.Element(elemName);
    }

    /// <summary>
    /// method to get string value from config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name</param>
    /// <returns>element value</returns>
    public static string GetConfigStrVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        string? str = (string?)root.Element(elemName);
        if (str == null)
            throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return str;
    }

    /// <summary>
    /// method to get double? value from config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name</param>
    /// <returns>element value</returns>
    public static double? GetConfigDoubleNullableVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        return root.ToDoubleNullable(elemName);
    }

    /// <summary>
    /// method to get double value from config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name</param>
    /// <returns>element value</returns>
    /// <exception cref="FormatException">if the element value is null</exception>
    public static double GetConfigDoubleVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        double num = root.ToDoubleNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return num;
    }

    /// <summary>
    /// method to get time span value from config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name</param>
    /// <returns>the time in days</returns>
    public static TimeSpan GetConfigTimeSpanFromDaysVal(string xmlFileName, string elemName)
    {
        int totalDays = GetConfigIntVal(xmlFileName, elemName);
        return TimeSpan.FromDays(totalDays);
    }

    public static DateTime GetConfigDateVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        DateTime dt = root.ToDateTimeNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return dt;
    }
    //public static DateTime GetConfigDateVal(string xmlFileName, string elemName)
    //{
    //    XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
    //    string? dateStr = (string?)root.Element(elemName);

    //    if (string.IsNullOrEmpty(dateStr))
    //        throw new FormatException($"can't convert: {xmlFileName}, {elemName}");

    //    // Try exact format first (dd/MM/yyyy)
    //    string[] formats = { "dd/MM/yyyy HH:mm:ss", "MM/dd/yyyy HH:mm:ss", "yyyy-MM-dd HH:mm:ss" };

    //    if (DateTime.TryParseExact(dateStr, formats,
    //        System.Globalization.CultureInfo.InvariantCulture,
    //        System.Globalization.DateTimeStyles.None, out DateTime dt))
    //    {
    //        return dt;
    //    }

    //    throw new FormatException($"can't convert: {xmlFileName}, {elemName}");
    //}
    public static void SetConfigIntVal(string xmlFileName, string elemName, int elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue((elemVal).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

   /// <summary>
   /// method to set string value to config XML file.
   /// </summary>
   /// <param name="xmlFileName">file name</param>
   /// <param name="elemName">element name</param>
   /// <param name="elemVal">element value</param>
    public static void SetConfigStrVal(string xmlFileName, string elemName, string? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue((elemVal).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// method to set double? value to config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name</param>
    /// <param name="elemVal">element value</param>
    public static void SetConfigDoubleVal(string xmlFileName, string elemName, double? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue(elemVal.ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// method to set time span value to config XML file.
    /// </summary>
    /// <param name="xmlFileName">file name</param>
    /// <param name="elemName">element name</param>
    /// <param name="elemVal">element value</param>
    public static void SetConfigTimeSpanFromDaysVal(string xmlFileName, string elemName, TimeSpan elemVal)
    {
        int totalDays = (int)elemVal.TotalDays;
        SetConfigIntVal(xmlFileName, elemName, totalDays);
    }

    
    public static void SetConfigDateVal(string xmlFileName, string elemName, DateTime elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue(elemVal.ToString("dd/MM/yyyy HH:mm:ss"));
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    #endregion


    #region ExtensionFuctions
    public static T? ToEnumNullable<T>(this XElement element, string name) where T : struct, Enum =>
        Enum.TryParse<T>((string?)element.Element(name), out var result) ? (T?)result : null;
    public static DateTime? ToDateTimeNullable(this XElement element, string name) =>
        DateTime.TryParse((string?)element.Element(name), out var result) ? (DateTime?)result : null;
    public static double? ToDoubleNullable(this XElement element, string name) =>
        double.TryParse((string?)element.Element(name), out var result) ? (double?)result : null;
    public static int? ToIntNullable(this XElement element, string name) =>
        int.TryParse((string?)element.Element(name), out var result) ? (int?)result : null;
    #endregion

}