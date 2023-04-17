using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Siemens.S7_Plc;

public class S7ControllerConnection : ControllerConnection
{
    public S7ControllerConnection(CpuType cpu, string ip, short rack, short slot, int port = 102):base(ip,port,new (){{nameof(Cpu),cpu},{nameof(Rack),rack},{nameof(Slot),slot}})
    {
        Cpu       = cpu;
        Rack      = rack;
        Slot      = slot;
    }
    
    public CpuType Cpu  { get; }
    public short   Rack { get; }
    public short   Slot { get; }
}
