using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7ControllerFactory : ControllerFactory
{
    public S7ControllerFactory(ControllerConfig config = null) : base(config) { }

    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    protected override Controller NewInternal(ControllerConnection controllerConnection)
    {
        if (controllerConnection == null) throw new Exception("ControllerConnection must not be null");

        if (controllerConnection is S7ControllerConnection conn) return new S7Controller(conn, ControllerConfig);

        if (!controllerConnection.Parameters.ContainsKey(nameof(S7ControllerConnection.Cpu)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(S7ControllerConnection.Cpu)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(S7ControllerConnection.Rack)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(S7ControllerConnection.Rack)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(S7ControllerConnection.Slot)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(S7ControllerConnection.Slot)}");


        var cpuType = ( CpuType ) Enum.Parse(typeof( CpuType ), controllerConnection.Parameters[ nameof(S7ControllerConnection.Cpu) ].ToString());
        var ip      = controllerConnection.IpAddress;
        var rack    = ( short ) Convert.ChangeType(controllerConnection.Parameters[ nameof(S7ControllerConnection.Rack) ], typeof( short ));
        var slot    = ( short ) Convert.ChangeType(controllerConnection.Parameters[ nameof(S7ControllerConnection.Slot) ], typeof( short ));
        var port    = controllerConnection.Port;

        return new S7Controller(new S7ControllerConnection(controllerConnection.DisplayName,cpuType, ip, rack, slot, port), ControllerConfig);
    }

    #endregion
}
