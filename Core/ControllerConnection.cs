using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.Core;

public  class ControllerConnection
{
    public ControllerConnection(string displayName, string ipAddress, int port, Dictionary<string, object> parameters = null)
    {
        DisplayName = displayName;
        IpAddress  = ipAddress;
        Port       = port;
        Parameters = parameters ?? new Dictionary<string, object>();
    }
    public string DisplayName { get; protected set; }
    public string IpAddress      { get; protected set; }
    public int    Port           { get; protected set; }

    public Dictionary<string, object> Parameters { get; protected set; }
    [ JsonIgnore ]
    public string ConnectionString=>$"IpAddress:{IpAddress}|Port:{Port}|{string.Join("|", Parameters.Select(x=>x.Key + ":" + x.Value).OrderBy(o=>o) )}";
    
    
  
}
