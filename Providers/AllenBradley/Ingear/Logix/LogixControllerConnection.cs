using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;

public class LogixControllerConnection : ControllerConnection
{
  
  


    public LogixControllerConnection(string displayName, string ipAddress, CpuType cpu = CpuType.LOGIX) : this(displayName,ipAddress, cpu,3000,"0")
    {
    }
    
    
    public LogixControllerConnection(string displayName, string ipAddress, CpuType cpu,int timeout) : this(displayName,ipAddress, cpu,timeout ,"0")
    {
    }
    public LogixControllerConnection(string displayName, string ipAddress, CpuType cpu,int timeout, string path) : base(displayName, ipAddress, 0, new Dictionary<string, object>()
    {
        {nameof(Cpu), cpu},
        {nameof(Timeout),timeout },
        {nameof(Path),path },
    })
    {
        Cpu     = cpu;
        Timeout = timeout;
        Path    = path;
    }
    [JsonIgnore]
    public CpuType Cpu     { get; }
    [JsonIgnore]
    public int     Timeout { get;} = 3000;
    [JsonIgnore]
    public string  Path    { get;  } = "0";
}
