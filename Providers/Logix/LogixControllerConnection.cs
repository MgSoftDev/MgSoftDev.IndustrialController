using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;

public class LogixControllerConnection : ControllerConnection
{
  
    public LogixControllerConnection(string ipAddress) : base(ipAddress, 0, new Dictionary<string, object>()
    {
        {nameof(Cpu), CpuType.LOGIX},
        {nameof(Timeout),3000 },
        {nameof(Path),"0" },
    })
    {
        
    }


    public LogixControllerConnection(CpuType cpu, string ipAddress) : base(ipAddress, 0, new Dictionary<string, object>()
    {
        {nameof(Cpu), cpu},
        {nameof(Timeout),3000 },
        {nameof(Path),"0" },
    })
    {
        Cpu = cpu;
    }
    
    
    public LogixControllerConnection(CpuType cpu, string ipAddress,int timeout) : base(ipAddress, 0, new Dictionary<string, object>()
    {
        {nameof(Cpu), cpu},
        {nameof(Timeout),timeout },
        {nameof(Path),"0" },
    })
    {
        Cpu = cpu;
        Timeout = timeout;
    }
    public LogixControllerConnection(CpuType cpu, string ipAddress,int timeout, string path) : base(ipAddress, 0, new Dictionary<string, object>()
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
