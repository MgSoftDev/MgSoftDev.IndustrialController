using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorControllerFactory<T> : ControllerFactory<T> where T : ControllerConnection
{
   
    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    public override Controller New(T s7PlcConnection)
    {
        return new SimulatorController("127.0.0.0",0);
    }

    #endregion
}
