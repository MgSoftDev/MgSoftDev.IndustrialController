using System;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorControllerFactory<T> : ControllerFactory
{
    #region Overrides of ControllerFactory

    public override Controller New(ControllerConnection connectionParameters)
    {
        if(connectionParameters == null) throw new ArgumentNullException(nameof(connectionParameters));

        return new SimulatorController(connectionParameters);
    }

    #endregion
}
