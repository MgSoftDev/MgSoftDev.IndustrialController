using System.Collections.Generic;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorController : Controller
{
    public SimulatorController(string iPAddress, int port, Dictionary<string, object> parameters = null):base(new ControllerConnection(iPAddress,port,parameters))
    {
      
    }
    public SimulatorController(ControllerConnection controllerConnection):base(controllerConnection)
    {
     
    }

    #region Properties

    
    

    #endregion


    #region Overrides of Controller

    public override Tag<T> CreateTag< T >(TagParameters parameters = null)
    {
        return null;
    }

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
