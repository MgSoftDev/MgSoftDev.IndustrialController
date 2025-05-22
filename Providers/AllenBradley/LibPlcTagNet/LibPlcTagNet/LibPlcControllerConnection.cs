using System.IO;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;

public class LibPlcControllerConnection : ControllerConnection
{
    public LibPlcControllerConnection(string displayName,string ip, PlcType plcType, Protocol protocol, string path = "1,0", int port = 44818):base(displayName, ip,port,new (){{nameof(PlcType),plcType},{nameof(Protocol),protocol},{nameof(Path),path}})
    {
        PlcType  = plcType;
        Protocol = protocol;
        Path     = path;
    }
    public LibPlcControllerConnection(string displayName,string ip, PlcType plcType = PlcType.ControlLogix)
        :this( displayName, ip,plcType, Protocol.ab_eip,"1,0")
    {
      
    }
[JsonIgnore]
    public string   Path    { get; }
    [JsonIgnore]
    public PlcType  PlcType { get; }
    
    [JsonIgnore]
    public Protocol Protocol { get; }
}
