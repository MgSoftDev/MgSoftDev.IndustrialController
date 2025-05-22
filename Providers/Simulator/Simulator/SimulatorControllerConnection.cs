using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorControllerConnection : ControllerConnection
{
    public SimulatorControllerConnection(string displayName,string ipAddress, int port):base(  displayName,ipAddress,port)
    {
        IpAddress = ipAddress;
        Port = port;
    }
    
    public string IpAddress { get; }
    public int    Port      { get; }
}
