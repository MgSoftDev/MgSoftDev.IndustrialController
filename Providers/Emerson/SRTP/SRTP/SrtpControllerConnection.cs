using System.Collections.Generic;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;

public class SrtpControllerConnection : ControllerConnection
{
    public SrtpControllerConnection(string displayName, string ipAddress, CpuType cpu = CpuType.PAC_SYSTEMS) : this(displayName,ipAddress, cpu,3000,250,"0")
    {
    }
    
    
    public SrtpControllerConnection(string displayName, string ipAddress, CpuType cpu,int timeout, int timeoutTransaction) : this(displayName,ipAddress, cpu,timeout,timeoutTransaction ,"0")
    {
    }
    public SrtpControllerConnection(string displayName, string ipAddress, CpuType cpu,int timeout, int timeoutTransaction, string path) : base(displayName, ipAddress, 0, new Dictionary<string, object>()
    {
        {nameof(Cpu), cpu},
        {nameof(Timeout),timeout },
        {nameof(TimeoutTransaction),timeoutTransaction },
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
    public int     TimeoutTransaction { get;} = 250;
    [JsonIgnore]
    public string  Path    { get;  } = "0";
}
