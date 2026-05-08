using System;
using System.Windows;

namespace PDFInterleavedMerge
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            try 
            {
                Console.WriteLine("Application Starting...");
                base.OnStartup(e);
                var mainWindow = new MainWindow();
                Console.WriteLine("MainWindow Created.");
                mainWindow.Show();
                Console.WriteLine("MainWindow Shown.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FATAL ERROR: {ex}");
                MessageBox.Show(ex.ToString(), "Fatal Error");
                Environment.Exit(1);
            }
        }
    }
}
