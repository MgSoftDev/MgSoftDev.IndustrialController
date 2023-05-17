using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator.Dtos;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorTag< T > : Tag<T> where T : IEquatable<T>
{
    public SimulatorTag(SimulatorController controller, TagParameters parameters)  {
        _Controller = controller;
        Parameters  = parameters;
        _Tag        = new PlcTagDto(_Controller.ControllerConnection, parameters, typeof( T ), default( T ));
        ValueObject = Value;
    }
    #region Field
    readonly SimulatorController _Controller;
    readonly PlcTagDto           _Tag;
    #endregion
    
    #region Property
    public TagParameters Parameters { get; protected set; }
    #endregion


    #region Method
    #region Overrides of Tag<T>

    protected override T InternalRead()
    {
        return (T)Convert.ChangeType(_Controller._Controller.InvokeAsync(_ => _.ReadTag(_Tag)).Result, typeof(T));
    }

    protected override void InternalWrite(T value)
    {
        _Tag.Value = value;
        _Controller._Controller.InvokeAsync(_ => _.WriteTag(_Tag)).Wait();
        
    }

    #endregion
    #endregion

}
