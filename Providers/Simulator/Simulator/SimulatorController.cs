using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorController : Controller
{
    public SimulatorController(string iPAddress, int port):base(new SimulatorControllerConnection(iPAddress,port))
    {
        _SimulatorControllerConnection = new SimulatorControllerConnection( iPAddress,port);
       
    }
    public SimulatorController(SimulatorControllerConnection simulatorControllerConnection):base(simulatorControllerConnection)
    {
        _SimulatorControllerConnection = simulatorControllerConnection;
        
    }

    #region Properties

    public  SimulatorControllerConnection _SimulatorControllerConnection ;
    
    

    #endregion


    #region Overrides of Controller

    protected override void InternalConnect()
    {
        
    }

    protected override void InternalDisconnect()
    {
        
    }

    protected override bool InternalIsConnected()
    {
        return true;
    }

    #endregion
}
