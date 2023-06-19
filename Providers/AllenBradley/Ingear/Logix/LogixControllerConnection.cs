using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;

public class LogixControllerConnection : ControllerConnection
{
  
  


    public LogixControllerConnection( string ipAddress, CpuType cpu = CpuType.LOGIX) : this(ipAddress, cpu,3000,"0")
    {
    }
    
    
    public LogixControllerConnection( string ipAddress, CpuType cpu,int timeout) : this(ipAddress, cpu,timeout ,"0")
    {
    }
    public LogixControllerConnection( string ipAddress, CpuType cpu,int timeout, string path) : base(ipAddress, 0, new Dictionary<string, object>()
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

    public CpuType Cpu     { get; }
    public int     Timeout { get;} = 3000;
    public string  Path    { get;  } = "0";
}
