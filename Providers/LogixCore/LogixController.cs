using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;
using InGear = Logix;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore;

public class LogixController :Controller
{
    public LogixController(LogixControllerConnection controllerConnection, ControllerConfig config = null) : base(controllerConnection, config)
    {
        _ControllerNative = new InGear.Controller((InGear.Controller.CPU) controllerConnection.Cpu, controllerConnection.IpAddress);
        _ControllerNative.Timeout = controllerConnection.Timeout;
        _ControllerNative.Path = controllerConnection.Path;
    }

    public LogixController(string ipAddress, ControllerConfig config = null): this(new LogixControllerConnection(ipAddress), config) { }

    public LogixController(CpuType cpu, string ipAddress, ControllerConfig config = null) : this(new LogixControllerConnection(cpu,ipAddress), config)
    {
        
    }

    public LogixController(CpuType cpu, string ipAddress, int timeout, ControllerConfig config = null) : this(new LogixControllerConnection(cpu, ipAddress, timeout), config)
    {
        
    }

    public LogixController(CpuType cpu, string ipAddress, int timeout, string path, ControllerConfig config = null) : this(new LogixControllerConnection(cpu, ipAddress, timeout, path), config)
    {
        
    }
    #region Fields

    internal readonly InGear.Controller _ControllerNative;

    #endregion
    
    
    #region Properties

    public LogixControllerConnection LogixControllerConnection=>( LogixControllerConnection ) base.ControllerConnection;

    #endregion
    
    #region Overrides of Controller

    protected override void InternalConnect() { _ControllerNative.Connect(); }

    protected override void InternalDisconnect() { _ControllerNative.Disconnect(); }

    protected override bool InternalIsConnected() {return _ControllerNative.IsConnected; }

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        if (parameters is not LogixTagParameters tagParameters) throw new Exception("TagParameters must be of type LogixTagParameters");

        return new LogixTag<T>(this, tagParameters);
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        if (parameters is not LogixTagParameters tagParameters) throw new Exception("TagParameters must be of type LogixTagParameters");

        var tag = new LogixTag<T >(this, tagParameters);
        var res =tag.UpdateStatus();

        return res.Ok && tag.Exists;
    }

    #endregion
}
