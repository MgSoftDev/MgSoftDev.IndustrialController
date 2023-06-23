using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore;

public class ABLinkControllerFactory : ControllerFactory
{
    public ABLinkControllerFactory(ControllerConfig config = null) : base(config) { }

    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    protected override Controller NewInternal(ControllerConnection controllerConnection)
    {
        if (controllerConnection == null) throw new Exception("ControllerConnection must not be null");

        if (!controllerConnection.Parameters.ContainsKey(nameof(ABLinkControllerConnection.Cpu)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(ABLinkControllerConnection.Cpu)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(ABLinkControllerConnection.Driver)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(ABLinkControllerConnection.Driver)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(ABLinkControllerConnection.Timeout)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(ABLinkControllerConnection.Timeout)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(ABLinkControllerConnection.Path)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(ABLinkControllerConnection.Path)}");


        var cpuType = ( CpuType ) Convert.ChangeType(  controllerConnection.Parameters[ nameof(ABLinkControllerConnection.Cpu) ], typeof(CpuType));
        var driverType = ( DriverType ) Convert.ChangeType(  controllerConnection.Parameters[ nameof(ABLinkControllerConnection.Driver) ], typeof(DriverType));
        var ip      = controllerConnection.IpAddress;
        var timeout = ( int ) Convert.ChangeType( controllerConnection.Parameters[ nameof(ABLinkControllerConnection.Timeout) ], typeof(int));
        var path    = ( string ) Convert.ChangeType(  controllerConnection.Parameters[ nameof(ABLinkControllerConnection.Path) ], typeof(string));
        var port    = controllerConnection.Port;

        return new ABLinkController(new ABLinkControllerConnection( ip,cpuType, driverType, timeout, path), ControllerConfig);
    }

    #endregion
}
