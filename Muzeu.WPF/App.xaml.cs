using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

namespace Muzeu.WPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Date și sume afișate în format românesc, indiferent de limba Windows-ului
            var romana = CultureInfo.GetCultureInfo("ro-RO");
            Thread.CurrentThread.CurrentCulture = romana;
            Thread.CurrentThread.CurrentUICulture = romana;
            CultureInfo.DefaultThreadCurrentCulture = romana;
            CultureInfo.DefaultThreadCurrentUICulture = romana;

            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(romana.IetfLanguageTag)));

            base.OnStartup(e);
        }
    }
}
