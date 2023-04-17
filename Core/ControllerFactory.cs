namespace MgSoftDev.IndustrialController.Core;

public abstract class ControllerFactory<T> where T : ControllerConnection
{
    public abstract Controller New(T connectionParameters);
}
