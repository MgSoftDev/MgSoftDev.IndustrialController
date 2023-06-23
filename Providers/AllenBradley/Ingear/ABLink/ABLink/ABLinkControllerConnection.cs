using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;

public class ABLinkControllerConnection : ControllerConnection
{
    public ABLinkControllerConnection( string ipAddress, CpuType cpu, DriverType driverType, int timeout=3000 ) : this(ipAddress, cpu,driverType ,timeout,"0")
    {
    }
    
    
    public ABLinkControllerConnection( string ipAddress, CpuType cpu, DriverType driverType, string path) : this(ipAddress, cpu,driverType,3000 ,path)
    {
    }
    public ABLinkControllerConnection( string ipAddress, CpuType cpu, DriverType driverType, int timeout, string path) 
        : base(ipAddress, 0, new Dictionary<string, object>()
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

    public CpuType Cpu     { get; }
    public DriverType Driver     { get; }
    public int     Timeout { get;} = 3000;
    public string  Path    { get;  } = "0";
}
