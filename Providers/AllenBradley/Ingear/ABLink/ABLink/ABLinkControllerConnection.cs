using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;

public class ABLinkControllerConnection : ControllerConnection
{
    public ABLinkControllerConnection(string displayName, string ipAddress, CpuType cpu, DriverType driverType, int timeout=3000 ) : this(displayName,ipAddress, cpu,driverType ,timeout,"0")
    {
    }
    
    
    public ABLinkControllerConnection(string displayName, string ipAddress, CpuType cpu, DriverType driverType, string path) : this(displayName,ipAddress, cpu,driverType,3000 ,path)
    {
    }
    public ABLinkControllerConnection(string displayName, string ipAddress, CpuType cpu, DriverType driverType, int timeout, string path) 
        : base(displayName,ipAddress, 0, new Dictionary<string, object>()
        {
            {nameof(Cpu), cpu},
            {nameof(Driver), driverType},
            {nameof(Timeout),timeout },
            {nameof(Path),path },
        })
    {
        Cpu     = cpu;
        Driver     = driverType;
        Timeout = timeout;
        Path    = path;
    }
    [JsonIgnore]
    public CpuType Cpu     { get; }
    [JsonIgnore]
    public DriverType Driver     { get; }
    [JsonIgnore]
    public int     Timeout { get;} = 3000;
    [JsonIgnore]
    public string  Path    { get;  } = "0";
}
