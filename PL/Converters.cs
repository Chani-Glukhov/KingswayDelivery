using BO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace PL;

/// <summary>
/// Converts a status string to a boolean value
/// that determines whether a control should be read-only.
/// </summary>
/// <remarks>
/// Used mainly in Update mode to lock fields from editing.
/// </remarks>
public class StatusToReadOnlyConverter : IValueConverter
{
    /// <summary>
    /// Converts the status value to a read-only flag.
    /// </summary>
    //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    //{
    //    // Cast the incoming value to string
    //    string mode = (string)value;

    //    // Return true only when in Update mode
    //    return mode == "Update";
    //}

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is string text && text != "Add Courier";
    }




    /// <summary>
    /// ConvertBack is not supported for one-way binding.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts a status string to a Visibility value.
/// Elements are visible only in Update mode.
/// </summary>
public class StatusToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Handle string-based mode
        if (value is string mode)
            return mode == "Update" ? Visibility.Visible : Visibility.Collapsed;

        // Fallback handling for OrderStatus enum
        if (value is BO.OrderStatus)
            return Visibility.Visible;

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts an integer count value to a Brush.
/// </summary>
public class CountToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Return LightGray when count is zero
        if (value is int count && count == 0)
            return Brushes.LightGray;

        // Return Black for non-zero values
        return Brushes.Black;
    }

    /// <summary>
    /// ConvertBack is not supported for one-way binding.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts an integer count to a boolean enabled flag.
/// </summary>
public class CountToEnabledConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Enable only when count is greater than zero
        if (value is int count)
            return count > 0;

        return false;
    }

    /// <summary>
    /// ConvertBack is not supported for one-way binding.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts OrderStatus to a background Brush.
/// </summary>
public class OrderStatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is BO.OrderStatus status)
        {
            return status switch
            {
                BO.OrderStatus.Open => Brushes.LightGreen,        // Open order
                BO.OrderStatus.InProgress => Brushes.LightYellow, // In progress
                BO.OrderStatus.Delivered => Brushes.LightBlue,    // Delivered
                BO.OrderStatus.Cancelled => Brushes.LightPink,    // Cancelled
                BO.OrderStatus.CostumerRefused => Brushes.MintCream, // Customer refused
                _ => Brushes.White
            };
        }
        return Brushes.White;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts schedule status to a text color.
/// </summary>
public class ScheduleToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is BO.ScheduleStatus status)
        {
            return status switch
            {
                BO.ScheduleStatus.OnTime => Brushes.Green,   // On time
                BO.ScheduleStatus.InRisk => Brushes.Orange,  // At risk
                BO.ScheduleStatus.Late => Brushes.Red,       // Late
                _ => Brushes.Black
            };
        }
        return Brushes.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Returns true when value is not null.
/// </summary>
public class NullToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // True when a value is selected
        return value != null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Controls Cancel button visibility based on OrderStatus.
/// </summary>
public class CanCancelToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Show Cancel button only for Open orders
        if (value is BO.OrderStatus status)
            return status == BO.OrderStatus.Open ? Visibility.Visible : Visibility.Collapsed;

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts enum values to string.
/// </summary>
public class EnumToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() ?? string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts camel case strings to spaced text.
/// </summary>
public class CamelCaseConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return string.Empty;

        string text = value.ToString();

        if (text == "TypeOfShipping")
            return "Delivery Type";

        return Regex.Replace(text, "([a-z])([A-Z])", "$1 $2");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Shows element only if collection has at least one item.
/// </summary>
public class CollectionHasItemsToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IEnumerable enumerable)
        {
            foreach (var _ in enumerable)
                return Visibility.Visible;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Inverts a boolean value.
/// </summary>
public class InverseBooleanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b ? !b : Binding.DoNothing;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b ? !b : Binding.DoNothing;
}

/// <summary>
/// Converts null to Collapsed and non-null to Visible.
/// </summary>
public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value == null ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Inverts boolean value to Visibility.
/// </summary>
public class InverseBooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is bool b ? (b ? Visibility.Collapsed : Visibility.Visible) : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Returns true when value is null.
/// </summary>
public class IsNullToBooleanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value == null;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Returns true only if all boolean values are true.
/// </summary>
public class BooleanAndMultiConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        foreach (var value in values)
        {
            if (value is not bool b || !b)
                return false;
        }
        return true;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Shows element only when count is zero.
/// </summary>
public class ZeroToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int count)
            return count == 0 ? Visibility.Visible : Visibility.Collapsed;

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>
/// Converts zero to empty string.
/// </summary>
public class ZeroToEmptyStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int i && i == 0) return "";
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(value as string)) return 0;
        if (int.TryParse(value as string, out int i)) return i;
        return 0;
    }
}

/// <summary>
/// Controls courier delete button visibility based on business rules.
/// </summary>
public class CourierDeletableVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values == null || values.Length == 0)
            return Visibility.Collapsed;

        object itemToCheck = null;
        bool isUpdateMode = true;

        // Case 1: Courier from list view
        if (values[0] is BO.CourierInList courierList)
        {
            itemToCheck = courierList;
        }
        // Case 2: Full courier object from details view
        else if (values.Length > 1 && values[1] is BO.Courier courierFull)
        {
            itemToCheck = courierFull;

            // Check update mode from button text
            if (values[0] is string btnText && btnText != "Update")
                isUpdateMode = false;
        }

        // Hide if invalid state
        if (!isUpdateMode || itemToCheck == null)
            return Visibility.Collapsed;

        // Business logic checks
        bool hasActiveOrder = false;
        int totalHistory = 0;

        if (itemToCheck is BO.Courier c)
        {
            hasActiveOrder = c.OrderHandledByCourier != null;
            totalHistory = c.TotalOrdersDeliveredOnTime + c.TotalOrdersDeliveredNotInTime;
        }
        else if (itemToCheck is BO.CourierInList cl)
        {
            hasActiveOrder = cl.ActiveOrderId != null;
            totalHistory = cl.TotalOrdersDeliveredOnTime + cl.TotalOrdersDeliveredLate;
        }

        // Hide if courier has activity or history
        if (hasActiveOrder || totalHistory > 0)
            return Visibility.Collapsed;

        return Visibility.Visible;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}


/// <summary>
/// Converts simulation active status to appropriate button text.
/// </summary>
public class SimulationStatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (value is bool isRunning && isRunning) ? "Stop Simulator" : "Start Simulator";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}