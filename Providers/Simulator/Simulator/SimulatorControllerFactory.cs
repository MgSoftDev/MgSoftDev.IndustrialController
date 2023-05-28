using System;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorControllerFactory : ControllerFactory
{
    
    public SimulatorControllerFactory(bool cacheEnable, bool tagCacheEnable) : base(cacheEnable,tagCacheEnable)
    {
    }
    #region Overrides of ControllerFactory

    protected override Controller NewInternal(ControllerConnection connectionParameters)
    {
        if(connectionParameters == null) throw new ArgumentNullException(nameof(connectionParameters));

        return new SimulatorController(connectionParameters,TagCacheEnable);
    }

    #endregion

}
