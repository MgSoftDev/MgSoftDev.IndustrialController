using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.Core;
using InGear = ABLink;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore;

public class ABLinkController : Controller
{
    public ABLinkController(ABLinkControllerConnection controllerConnection, ControllerConfig config = null) : base(controllerConnection, config)
    {
        _ControllerNative = new InGear.Controller(controllerConnection.IpAddress, ( InGear.Controller.CPU ) controllerConnection.Cpu, ( InGear.Controller.Driver ) controllerConnection.Driver,
                                                  controllerConnection.Path, controllerConnection.Timeout);
        _ControllerNative.Timeout = controllerConnection.Timeout;
        _ControllerNative.Path    = controllerConnection.Path;
    }

    public ABLinkController(string ipAddress, CpuType cpu, DriverType driverType, int timeout = 3000, ControllerConfig config = null) : this(
        new ABLinkControllerConnection(ipAddress, cpu, driverType, timeout), config)
    {
    }

    public ABLinkController(string ipAddress, CpuType cpu, DriverType driverType, string path, ControllerConfig config = null) : this(
        new ABLinkControllerConnection(ipAddress, cpu, driverType, path), config)
    {
    }

    public ABLinkController(string ipAddress, CpuType cpu, DriverType driverType, int timeout, string path, ControllerConfig config = null) : this(
        new ABLinkControllerConnection(ipAddress, cpu, driverType, timeout, path), config)
    {
    }


    #region Fields

    internal readonly InGear.Controller _ControllerNative;
    readonly          InGear.Tag        AliveTag = new InGear.Tag("N7:0");

    #endregion


    #region Properties

    public ABLinkControllerConnection ABLinkControllerConnection=>( ABLinkControllerConnection ) base.ControllerConnection;

    #endregion

    #region Overrides of Controller

    protected override void InternalConnect() { _ControllerNative.Connect(); }

    protected override void InternalDisconnect() { _ControllerNative.Disconnect(); }

    protected override bool InternalIsConnected()
    {
        try
        {
            _ControllerNative.ReadTag(AliveTag);
        }
        catch ( Exception _ )
        {
        }

        return _ControllerNative.IsConnected;
    }

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        if (parameters is ABLinkTagParameters tagParameters) new ABLinkTag<T>(this, tagParameters);

        if (!parameters.Parameters.ContainsKey(nameof(ABLinkTagParameters.DisplayTagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(ABLinkTagParameters.DisplayTagName)}");
        if (!parameters.Parameters.ContainsKey(nameof(ABLinkTagParameters.DisplayTagType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(ABLinkTagParameters.DisplayTagType)}");
        if (!parameters.Parameters.ContainsKey(nameof(ABLinkTagParameters.TagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(ABLinkTagParameters.TagName)}");
        if (!parameters.Parameters.ContainsKey(nameof(ABLinkTagParameters.Length))) throw new Exception($"TagParameters must contain a parameter with key {nameof(ABLinkTagParameters.Length)}");

        var displayTagName = parameters.Parameters[nameof(ABLinkTagParameters.DisplayTagName)].ToString();
        var displayTagType = parameters.Parameters[nameof(ABLinkTagParameters.DisplayTagType)].ToString();
        var tagName        = ( string ) Convert.ChangeType(parameters.Parameters[ nameof(ABLinkTagParameters.TagName) ], typeof( string ));
        var length         = ( int ) Convert.ChangeType(parameters.Parameters[ nameof(ABLinkTagParameters.Length) ], typeof( int ));

        return new ABLinkTag<T>(this, new ABLinkTagParameters(displayTagName,displayTagType,tagName, length));
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        var tag = InternalCreateTag<T>(parameters);
        var res = tag.UpdateStatus();

        return res.Ok && tag.Exists;
    }

    #endregion
}
