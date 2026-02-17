using System.Configuration;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Threading;


namespace PL
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        /// <summary>
        /// use AI to generate this method that will
        /// test the culture settings for the application for date and number formats.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 1. Set a unified culture (for example: international English or Israel)
            // My recommendation: use "en-US" (United States) or "en-IL" (if available) or "he-IL"
            // To avoid issues, we define here one fixed format that you are used to.
            // If you want day/month/year (DD/MM/YYYY) – it is better to use he-IL or en-GB
            CultureInfo newCulture = new CultureInfo("en-GB");

            /// Customize date and time formats if needed
            newCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            newCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";

            /// 2. Apply the settings to the C# Threads (logic and calculations)
            Thread.CurrentThread.CurrentCulture = newCulture;
            Thread.CurrentThread.CurrentUICulture = newCulture;

            /// 3. Apply the settings to the WPF (for Binding in XAML)
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(
                    XmlLanguage.GetLanguage(newCulture.IetfLanguageTag)));
        }

    }

}


