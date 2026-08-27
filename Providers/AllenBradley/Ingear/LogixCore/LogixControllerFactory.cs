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

        if (controllerConnection is LogixControllerConnection conn) return new LogixController(conn, ControllerConfig);

        if (!controllerConnection.Parameters.ContainsKey(nameof(LogixControllerConnection.Cpu)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LogixControllerConnection.Cpu)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(LogixControllerConnection.Timeout)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LogixControllerConnection.Timeout)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(LogixControllerConnection.Path)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LogixControllerConnection.Path)}");


        var cpuType = ( CpuType ) Enum.Parse(typeof( CpuType ), controllerConnection.Parameters[ nameof(LogixControllerConnection.Cpu) ].ToString());
        var ip      = controllerConnection.IpAddress;
        var timeout = ( int ) Convert.ChangeType(controllerConnection.Parameters[ nameof(LogixControllerConnection.Timeout) ], typeof( int ));
        var path    = ( string ) Convert.ChangeType(controllerConnection.Parameters[ nameof(LogixControllerConnection.Path) ], typeof( string ));
        var port    = controllerConnection.Port;

        return new LogixController(new LogixControllerConnection(controllerConnection.DisplayName,ip, cpuType, timeout, path), ControllerConfig);
    }

    #endregion
}
