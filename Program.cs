using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace CortinesGym
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Formato de moneda y fechas de México ($1,000.00 / dd/MM/yyyy)
            var cultura = new CultureInfo("es-MX");
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;
            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;

            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}
