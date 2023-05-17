using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MgSoftDev.IndustrialController.SimulatorServerApp.Views;
using MgSoftDev.Returning.Logger;
using MgSoftDev.Returning.Serilog;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using SimulatorServerApp.ViewModels;

namespace SimulatorServerApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjA4ODk1MUAzMjMxMmUzMjJlMzVpQkJoNHpYUU0xTE1VSXdFRm51S1A3L1pSbitSRzJoc3BtbFZydEJSbmRrPQ==");

            // check if the app is already running and if so, exit
            var pross = Process.GetProcessesByName(Process.GetCurrentProcess()
                                                          .ProcessName)
                               .ToList();
            if (pross.Count > 1)
                Process.GetCurrentProcess()
                       .Kill();

            // create instance of host builder
            _Host = Host.CreateDefaultBuilder()
                        .ConfigureServices((context, services)=>ConfigureServices(services))
                        .Build();


            IniLogger();
        }

        public new static App   Current=>( App ) System.Windows.Application.Current;
        private static    IHost _Host;


        public IServiceProvider Services { get; private set; }

        #region Overrides of Application

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _Host.StartAsync();
            Services = _Host.Services;

           
            RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.Default;


            var main = Services.GetService<MainView>();

            main.Show();
            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _Host?.StopAsync();
            base.OnExit(e);
        }

        #endregion


        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<MainViewModel>();
             services.AddSingleton<MainView>();
          
        }


        private void IniLogger()
        {
            Log.Logger = new LoggerConfiguration().MinimumLevel.Debug()
                                                  .WriteTo.File($"{Directory.GetCurrentDirectory()}\\Logs\\log-.txt", rollingInterval: RollingInterval.Day)
                                                  .CreateLogger();

            ReturningLogger.LoggerService = new SerilogReturningLoggerService();
        }
    }
}
