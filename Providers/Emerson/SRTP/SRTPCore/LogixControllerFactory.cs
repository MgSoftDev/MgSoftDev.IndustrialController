using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;

namespace MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore;

public class SrtpControllerFactory : ControllerFactory
{
    public SrtpControllerFactory(ControllerConfig config = null) : base(config) { }

    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    protected override Controller NewInternal(ControllerConnection controllerConnection)
    {
        if (controllerConnection == null) throw new Exception("ControllerConnection must not be null");

        if (controllerConnection is SrtpControllerConnection conn) return new SrtpController(conn, ControllerConfig);

        if (!controllerConnection.Parameters.ContainsKey(nameof(SrtpControllerConnection.Cpu)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(SrtpControllerConnection.Cpu)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(SrtpControllerConnection.Timeout)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(SrtpControllerConnection.Timeout)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(SrtpControllerConnection.TimeoutTransaction)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(SrtpControllerConnection.TimeoutTransaction)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(SrtpControllerConnection.Path)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(SrtpControllerConnection.Path)}");


        var cpuType            =  ( CpuType ) Enum.Parse(typeof( CpuType ), controllerConnection.Parameters[ nameof(SrtpControllerConnection.Cpu) ].ToString());
        var ip                 = controllerConnection.IpAddress;
        var timeout            = ( int ) Convert.ChangeType(controllerConnection.Parameters[ nameof(SrtpControllerConnection.Timeout) ], typeof( int ));
        var timeoutTransaction = ( int ) Convert.ChangeType(controllerConnection.Parameters[ nameof(SrtpControllerConnection.TimeoutTransaction) ], typeof( int ));
        var path               = ( string ) Convert.ChangeType(controllerConnection.Parameters[ nameof(SrtpControllerConnection.Path) ], typeof( string ));
        var port               = controllerConnection.Port;

        return new SrtpController(new SrtpControllerConnection(controllerConnection.DisplayName,ip, cpuType, timeout, timeoutTransaction,path), ControllerConfig);
    }

    #endregion
}
