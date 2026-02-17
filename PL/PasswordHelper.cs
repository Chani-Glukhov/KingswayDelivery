using System.Windows;
using System.Windows.Controls;

namespace PL
{
    /// <summary>
    /// Helper class that enables binding a PasswordBox.Password
    /// property, which is not bindable by default in WPF.
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Attached dependency property that stores the password value
        /// as a bindable string.
        /// </summary>
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached(
                "Password",
                typeof(string),
                typeof(PasswordHelper),
                new FrameworkPropertyMetadata(string.Empty, OnPasswordPropertyChanged));

        /// <summary>
        /// Attached dependency property that controls whether
        /// the PasswordBox is connected to the helper logic.
        /// </summary>
        public static readonly DependencyProperty AttachProperty =
            DependencyProperty.RegisterAttached(
                "Attach",
                typeof(bool),
                typeof(PasswordHelper),
                new PropertyMetadata(false, Attach));

        /// <summary>
        /// Internal attached property used to prevent infinite update loops
        /// when synchronizing the PasswordBox and the bound value.
        /// </summary>
        private static readonly DependencyProperty IsUpdatingProperty =
            DependencyProperty.RegisterAttached(
                "IsUpdating",
                typeof(bool),
                typeof(PasswordHelper));

        /// <summary>
        /// Sets the Attach property value.
        /// Enables or disables password synchronization.
        /// </summary>
        public static void SetAttach(DependencyObject dp, bool value) =>
            dp.SetValue(AttachProperty, value);

        /// <summary>
        /// Gets the Attach property value.
        /// </summary>
        public static bool GetAttach(DependencyObject dp) =>
            (bool)dp.GetValue(AttachProperty);

        /// <summary>
        /// Gets the current password value from the attached property.
        /// </summary>
        public static string GetPassword(DependencyObject dp) =>
            (string)dp.GetValue(PasswordProperty);

        /// <summary>
        /// Sets the password value to the attached property.
        /// </summary>
        public static void SetPassword(DependencyObject dp, string value) =>
            dp.SetValue(PasswordProperty, value);

        /// <summary>
        /// Called automatically when the Password attached property changes.
        /// Updates the PasswordBox.Password value accordingly.
        /// </summary>
        private static void OnPasswordPropertyChanged(
            DependencyObject sender,
            DependencyPropertyChangedEventArgs e)
        {
            // Cast the sender to PasswordBox
            PasswordBox passwordBox = sender as PasswordBox;

            // Temporarily unsubscribe to prevent recursive updates
            passwordBox.PasswordChanged -= PasswordChanged;

            // Update the PasswordBox only if the change did not originate from it
            if (!(bool)passwordBox.GetValue(IsUpdatingProperty))
            {
                passwordBox.Password = (string)e.NewValue;
            }

            // Re-subscribe to the PasswordChanged event
            passwordBox.PasswordChanged += PasswordChanged;
        }

        /// <summary>
        /// Called when the Attach property value changes.
        /// Subscribes or unsubscribes to the PasswordChanged event.
        /// </summary>
        private static void Attach(
            DependencyObject sender,
            DependencyPropertyChangedEventArgs e)
        {
            // Cast the sender to PasswordBox
            PasswordBox passwordBox = sender as PasswordBox;

            // If the control is not a PasswordBox, exit safely
            if (passwordBox == null) return;

            // Remove the event handler if previously attached
            if ((bool)e.OldValue)
                passwordBox.PasswordChanged -= PasswordChanged;

            // Add the event handler if attaching is enabled
            if ((bool)e.NewValue)
                passwordBox.PasswordChanged += PasswordChanged;
        }

        /// <summary>
        /// Handles the PasswordChanged event of the PasswordBox.
        /// Synchronizes the PasswordBox.Password value with the attached property.
        /// </summary>
        private static void PasswordChanged(object sender, RoutedEventArgs e)
        {
            // Cast the sender to PasswordBox
            PasswordBox passwordBox = sender as PasswordBox;

            // Mark that the update originates from the PasswordBox
            passwordBox.SetValue(IsUpdatingProperty, true);

            // Update the attached Password property with the current password
            SetPassword(passwordBox, passwordBox.Password);

            // Reset the update flag
            passwordBox.SetValue(IsUpdatingProperty, false);
        }
    }
}
