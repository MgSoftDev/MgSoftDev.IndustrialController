using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore;

public class LogixControllerFactory : ControllerFactory
{
    public LogixControllerFactory(ControllerConfig config = null) : base(config) { }

    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    protected override Controller NewInternal(ControllerConnection controllerConnection)
    {
        if (controllerConnection == null) throw new Exception("ControllerConnection must not be null");

        if (controllerConnection.Parameters.ContainsKey(nameof(LogixControllerConnection.Cpu)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LogixControllerConnection.Cpu)}");
        if (controllerConnection.Parameters.ContainsKey(nameof(LogixControllerConnection.Timeout)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LogixControllerConnection.Timeout)}");
        if (controllerConnection.Parameters.ContainsKey(nameof(LogixControllerConnection.Path)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LogixControllerConnection.Path)}");


        var cpuType = ( CpuType ) controllerConnection.Parameters[ nameof(LogixControllerConnection.Cpu) ];
        var ip      = ( string ) controllerConnection.Parameters[ nameof(LogixControllerConnection.IpAddress) ];
        var timeout = ( int ) controllerConnection.Parameters[ nameof(LogixControllerConnection.Timeout) ];
        var path    = ( string ) controllerConnection.Parameters[ nameof(LogixControllerConnection.Path) ];
        var port    = ( int ) controllerConnection.Parameters[ nameof(LogixControllerConnection.Port) ];

        return new LogixController(new LogixControllerConnection(cpuType, ip, timeout, path), ControllerConfig);
    }

    #endregion
}
