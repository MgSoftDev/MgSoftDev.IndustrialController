using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7ControllerFactory : ControllerFactory<S7ControllerConnection>
{
   
    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    public override Controller New(S7ControllerConnection s7ControllerConnection)
    {
        return new S7Controller(s7ControllerConnection);
    }

    #endregion
}
