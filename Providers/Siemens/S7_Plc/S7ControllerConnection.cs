using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.Siemens.S7_Plc;

public class S7ControllerConnection : ControllerConnection
{
    public S7ControllerConnection(string displayName, CpuType cpu, string ip, short rack, short slot, int port = 102):base( displayName,ip,port,new (){{nameof(Cpu),cpu},{nameof(Rack),rack},{nameof(Slot),slot}})
    {
        Cpu       = cpu;
        Rack      = rack;
        Slot      = slot;
    }
    [JsonIgnore]
    public CpuType Cpu  { get; }
    [JsonIgnore]
    public short   Rack { get; }
    [JsonIgnore]
    public short   Slot { get; }
}
