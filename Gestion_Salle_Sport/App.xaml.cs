using System;
using System.IO;
using System.Windows;
using System.Threading.Tasks;

namespace Gestion_Salle_Sport
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
            base.OnStartup(e);

           /* // Crée et affiche MainWindow au démarrage
            var main = new MainWindow
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            var app = Application.Current;
            if (app != null)
                app.MainWindow = main;

            main.Show();
           */
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogGlobal(e.Exception, "DispatcherUnhandledException");
            MessageBox.Show("Erreur d'application : " + e.Exception.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            LogGlobal(e.ExceptionObject as Exception, "CurrentDomain_UnhandledException");
        }

        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            LogGlobal(e.Exception, "UnobservedTaskException");
            e.SetObserved();
        }

        private static void LogGlobal(Exception? ex, string context)
        {
            try
            {
                var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Gestion_Salle_Sport");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var path = Path.Combine(folder, "fatal.log");
                var text = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {context}{Environment.NewLine}{ex}{Environment.NewLine}";
                File.AppendAllText(path, text);
            }
            catch { }
        }
    }
}
