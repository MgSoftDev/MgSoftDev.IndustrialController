namespace MgSoftDev.IndustrialController.Core;

public abstract class ControllerFactory 
{
    public abstract Controller New(ControllerConnection connectionParameters);
}
