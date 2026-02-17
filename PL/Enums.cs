using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace PL;

/// <summary>
/// Provides a collection of Shipping enum values.
/// </summary>
public class ShippingCollection : IEnumerable
{
    /// <summary>
    /// Holds all Shipping enum values.
    /// </summary>
    static readonly IEnumerable<BO.Shipping> s_enums =
        (Enum.GetValues(typeof(BO.Shipping)) as IEnumerable<BO.Shipping>)!;

    /// <summary>
    /// Returns an enumerator for the Shipping values.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Provides a collection of DeliveryCompletion enum values.
/// </summary>
public class DeliveryCompletionCollection : IEnumerable
{
    /// <summary>
    /// Holds all DeliveryCompletion enum values.
    /// </summary>
    static readonly IEnumerable<BO.DeliveryCompletion> s_enums =
        (Enum.GetValues(typeof(BO.DeliveryCompletion)) as IEnumerable<BO.DeliveryCompletion>)!;

    /// <summary>
    /// Returns an enumerator for the DeliveryCompletion values.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Provides a collection of OrderInListFilterBy enum values,
/// including a null option for "no filter".
/// </summary>
public class OrderInListFilterByCollection : IEnumerable
{
    /// <summary>
    /// Holds all OrderInListFilterBy enum values.
    /// </summary>
    static readonly IEnumerable<BO.OrderInListFilterBy> s_values =
        (Enum.GetValues(typeof(BO.OrderInListFilterBy)) as IEnumerable<BO.OrderInListFilterBy>)!;

    /// <summary>
    /// Returns an enumerator that starts with null,
    /// followed by all enum values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        // Null represents no filtering
        yield return null;

        foreach (var value in s_values)
            yield return value;
    }
}

/// <summary>
/// Provides a collection of OrderInListSortBy enum values.
/// </summary>
public class OrderInListSortByCollection : IEnumerable
{
    /// <summary>
    /// Holds all OrderInListSortBy enum values.
    /// </summary>
    static readonly IEnumerable<BO.OrderInListSortBy> s_values =
        (Enum.GetValues(typeof(BO.OrderInListSortBy)) as IEnumerable<BO.OrderInListSortBy>)!;

    /// <summary>
    /// Returns an enumerator for the sorting values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        foreach (var value in s_values)
            yield return value;
    }
}

/// <summary>
/// Provides a collection of OrderType enum values.
/// </summary>
public class OrderTypeCollection : IEnumerable
{
    /// <summary>
    /// Holds all OrderType enum values.
    /// </summary>
    static readonly IEnumerable<BO.OrderType> s_enums =
        Enum.GetValues(typeof(BO.OrderType)).Cast<BO.OrderType>();

    /// <summary>
    /// Returns an enumerator for the OrderType values.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Provides a collection of OrderType enum values
/// without a null option.
/// </summary>
public class OrderTypeWithNullCollection : IEnumerable
{
    /// <summary>
    /// Holds all OrderType enum values.
    /// </summary>
    static readonly IEnumerable<BO.OrderType> s_values =
        (Enum.GetValues(typeof(BO.OrderType)) as IEnumerable<BO.OrderType>)!;

    /// <summary>
    /// Returns an enumerator for the OrderType values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        foreach (var value in s_values)
            yield return value;
    }
}

/// <summary>
/// Provides a collection of CourierInListFilterBy enum values.
/// </summary>
public class CourierInListFilterByCollection : IEnumerable
{
    /// <summary>
    /// Holds all CourierInListFilterBy enum values.
    /// </summary>
    static readonly IEnumerable<BO.CourierInListFilterBy> s_values =
        (Enum.GetValues(typeof(BO.CourierInListFilterBy)) as IEnumerable<BO.CourierInListFilterBy>)!;

    /// <summary>
    /// Returns an enumerator for the filter values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        foreach (var value in s_values)
            yield return value;
    }
}

/// <summary>
/// Provides a collection of CourierInListSortBy enum values.
/// </summary>
public class CourierInListSortByCollection : IEnumerable
{
    /// <summary>
    /// Holds all CourierInListSortBy enum values.
    /// </summary>
    static readonly IEnumerable<BO.CourierInListSortBy> s_values =
        (Enum.GetValues(typeof(BO.CourierInListSortBy)) as IEnumerable<BO.CourierInListSortBy>)!;

    /// <summary>
    /// Returns an enumerator for the sorting values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        foreach (var value in s_values)
            yield return value;
    }
}

/// <summary>
/// Provides a collection of ClosedDeliverySortBy enum values.
/// </summary>
public class ClosedDeliverySortByCollection : IEnumerable
{
    /// <summary>
    /// Holds all ClosedDeliverySortBy enum values.
    /// </summary>
    static readonly IEnumerable<BO.ClosedDeliverySortBy> s_values =
        (Enum.GetValues(typeof(BO.ClosedDeliverySortBy)) as IEnumerable<BO.ClosedDeliverySortBy>)!;

    /// <summary>
    /// Returns an enumerator for the sorting values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        foreach (var value in s_values)
            yield return value;
    }
}

/// <summary>
/// Provides a collection of OpenOrderSortBy enum values.
/// </summary>
public class OpenOrderSortByCollection : IEnumerable
{
    /// <summary>
    /// Holds all OpenOrderSortBy enum values.
    /// </summary>
    static readonly IEnumerable<BO.OpenOrderSortBy> s_values =
        (Enum.GetValues(typeof(BO.OpenOrderSortBy)) as IEnumerable<BO.OpenOrderSortBy>)!;

    /// <summary>
    /// Returns an enumerator for the sorting values.
    /// </summary>
    public IEnumerator GetEnumerator()
    {
        foreach (var value in s_values)
            yield return value;
    }
}
