using System;
using System.Net;
using System.Threading.Tasks;
using JKang.IpcServiceFramework.Hosting;
using MgSoftDev.IndustrialController.Simulator.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Prism.Mvvm;

namespace SimulatorServerApp.Services;

public class PlcService : BindableBase
{
    private IHost _Host;
    
    public PlcService(string ipAddress = "127.0.0.1", int port = 1588)
    {
        IPAddress.Parse(ipAddress);
        IpAddress = ipAddress;
        Port      = port;
    }

    public  string IpAddress { get; private set; }
    public  int    Port      { get; private set; }
    private IPlc      _PlcServer;

    public IPlc PlcServer
    {
        get=>_PlcServer;
        set=>SetProperty(ref _PlcServer, value);
    }
    
    public void Connect() { CreateHost(); }

    public void Disconnect()
    {
        _Host.StopAsync().Wait();
        _Host.Dispose();
    }
    
    
    private Task CreateHost()
    {
        return Task.Factory.StartNew(() =>
        {
            try
            {
                _Host = Host.CreateDefaultBuilder()
                            .ConfigureServices(s =>
                            {
                                s.AddSingleton<IPlc, PlcServer>();
                            })
                            .ConfigureIpcHost(_ =>
                            {
                                _.AddTcpEndpoint<IPlc>(IPAddress.Parse(IpAddress), Port);
                            })
                            .Build();

                PlcServer = _Host.Services.GetService<IPlc>();

                _Host.Run();

            }
            catch ( Exception e )
            {
                Console.WriteLine(e);

                throw;
            }
        },System.Threading.CancellationToken.None ,TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }
}
