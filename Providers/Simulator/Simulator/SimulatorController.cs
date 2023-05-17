using System;
using System.Collections.Generic;
using System.Net;
using JKang.IpcServiceFramework.Client;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorController : Controller
{
    public SimulatorController(string iPAddress, int port, Dictionary<string, object> parameters = null) :base (new ControllerConnection(iPAddress, port, parameters))
    {
        Ini();
    }

    public SimulatorController(ControllerConnection controllerConnection) : base(controllerConnection)
    {
        Ini();
    }

    #region Fields

    internal IIpcClient<IPlc> _Controller;

    #endregion

    #region Properties

    public IPAddress ServerIpAddress { get; set; } = IPAddress.Parse("127.0.0.1");
    public int       ServerPort      { get; set; } = 1588;

    #endregion


    #region Overrides of Controller

    public override Returning.Returning<Tag<T>> CreateTag< T >(TagParameters parameters = null)
    {
        return Returning.Returning<Tag<T>>.Try(()=>
        {
            if (parameters == null) return Returning.Returning.Error("TagParameters must be of type TagParameters");

            return  new SimulatorTag<T>(this, parameters);
        });
    }

    protected override void InternalConnect()
    {
       
    }

    protected override void InternalDisconnect() { }

    protected override bool InternalIsConnected()
    {
        try
        {
           return _Controller?.InvokeAsync(_=>_.Alive())
                       .Result ??
                false;
        }
        catch ( Exception e )
        {
            return false;
        }
    }

    #endregion

    void Ini()
    {
        var serviceProvider = new ServiceCollection().AddTcpIpcClient<IPlc>($"{ServerIpAddress}:{ServerPort}", ServerIpAddress, ServerPort)
                                                     .BuildServiceProvider();

        // resolve IPC client factory
        var clientFactory = serviceProvider.GetRequiredService<IIpcClientFactory<IPlc>>();

        // create client
        _Controller = clientFactory.CreateClient($"{ServerIpAddress}:{ServerPort}");
        serviceProvider.Dispose();
    }
}
