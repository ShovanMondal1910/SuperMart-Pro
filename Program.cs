using SuperMart_Pro.View.Admin;
using SuperMart_Pro.View.Manager;
using SuperMart_Pro.View.Cashier;
using SuperMart_Pro.View.Branch;
using SuperMart_Pro.View.Role;
using SuperMart_Pro.View.Product;

namespace SuperMart_Pro
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.SetDefaultFont(new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular));
            Application.Run(new CategoryBrandManagerGUI());
        }
    }
}
