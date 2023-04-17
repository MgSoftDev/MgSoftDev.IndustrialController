using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorControllerConnection : ControllerConnection
{
    public SimulatorControllerConnection(string ipAddress, int port):base(ipAddress,port)
    {
        IpAddress = ipAddress;
        Port = port;
    }
    
    public string IpAddress { get; }
    public int    Port      { get; }
}
