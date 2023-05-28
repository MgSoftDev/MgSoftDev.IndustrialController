using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7ControllerFactory : ControllerFactory
{
    
    public S7ControllerFactory(bool cacheEnable, bool tagCacheEnable) : base(cacheEnable,tagCacheEnable)
    {
    }
    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    protected override Controller NewInternal(ControllerConnection controllerConnection)
    {
        if (controllerConnection == null) throw new Exception("ControllerConnection must not be null");

        if(controllerConnection.Parameters.ContainsKey("nameof(S7ControllerConnection.Cpu)")) throw new Exception($"ControllerConnection must contain a parameter with key {nameof(S7ControllerConnection.Cpu)}");
        if(controllerConnection.Parameters.ContainsKey("nameof(S7ControllerConnection.Rack)")) throw new Exception($"ControllerConnection must contain a parameter with key {nameof(S7ControllerConnection.Rack)}");
        if(controllerConnection.Parameters.ContainsKey("nameof(S7ControllerConnection.Slot)")) throw new Exception($"ControllerConnection must contain a parameter with key {nameof(S7ControllerConnection.Slot)}");
        
        
        var cpuType = ( CpuType ) controllerConnection.Parameters[ nameof(S7ControllerConnection.Cpu) ];
        var ip      = ( string ) controllerConnection.Parameters[ nameof(S7ControllerConnection.IpAddress) ];
        var rack    = ( short ) controllerConnection.Parameters[ nameof(S7ControllerConnection.Rack) ];
        var slot    = ( short ) controllerConnection.Parameters[ nameof(S7ControllerConnection.Slot) ];
        var port    = ( int ) controllerConnection.Parameters[ nameof(S7ControllerConnection.Port) ];

        return new S7Controller(new S7ControllerConnection(cpuType, ip, rack, slot, port), TagCacheEnable);
    }

    #endregion

}
