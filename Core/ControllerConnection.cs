using System.Collections.Generic;
using System.Linq;

namespace MgSoftDev.IndustrialController.Core;

public abstract class ControllerConnection
{
    protected ControllerConnection(string ipAddress, int port, Dictionary<string, object> parameters = null)
    {
        IpAddress  = ipAddress;
        Port       = port;
        Parameters = parameters ?? new Dictionary<string, object>();
    }
    public string IpAddress { get; private set; }
    public int    Port      { get; private set; }

    public Dictionary<string, object> Parameters { get; protected set; }

    #region Overrides of Object

    public override string ToString()
    {
        return $"IpAddress:{IpAddress}|Port:{Port}|{string.Join("|", Parameters.Select(x=>x.Key + ":" + x.Value))}";
        
    }

    #endregion
}
