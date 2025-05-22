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
    public SimulatorController(string displayName,string iPAddress, int port, Dictionary<string, object> parameters = null, ControllerConfig config =null) : base(
        new ControllerConnection(displayName,iPAddress, port, parameters), config)
    {
        Ini();
    }

    public SimulatorController(ControllerConnection controllerConnection, ControllerConfig config =null) : base(controllerConnection, config) { Ini(); }

    #region Fields

    internal IIpcClient<IPlc> _ControllerNative;

    #endregion

    #region Properties

    public IPAddress ServerIpAddress { get; set; } = IPAddress.Parse("127.0.0.1");
    public int       ServerPort      { get; set; } = 1588;

    #endregion


    #region Overrides of Controller

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        return new SimulatorTag<T>(this, parameters);
    }

    

    protected override void InternalConnect() { InternalIsConnected(); }

    protected override void InternalDisconnect() { }

    protected override bool InternalIsConnected()
    {
        return _ControllerNative?.InvokeAsync(_=>_.Alive())
                          .Result ??
               false;
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();
        
        var tag =new SimulatorTag<T>(this, parameters);
        
        return tag.Read().Ok;
    }
    #endregion

    void Ini()
    {
        var serviceProvider = new ServiceCollection().AddTcpIpcClient<IPlc>($"{ServerIpAddress}:{ServerPort}", ServerIpAddress, ServerPort)
                                                     .BuildServiceProvider();

        // resolve IPC client factory
        var clientFactory = serviceProvider.GetRequiredService<IIpcClientFactory<IPlc>>();

        // create client
        _ControllerNative = clientFactory.CreateClient($"{ServerIpAddress}:{ServerPort}");
        serviceProvider.Dispose();
    }
}
