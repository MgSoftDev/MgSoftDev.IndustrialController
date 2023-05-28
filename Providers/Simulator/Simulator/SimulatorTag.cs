using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator.Dtos;

namespace MgSoftDev.IndustrialController.Simulator;

public class SimulatorTag< T > : Tag<T> where T : IEquatable<T>
{
    public SimulatorTag(SimulatorController controller, TagParameters parameters) : base(controller,parameters) {
        _Controller = controller;
        _Parameters  = parameters;
        _Tag        = new PlcTagDto(_Controller.ControllerConnection, parameters, typeof( T ), default( T ));
       
    }
    #region Field
    readonly SimulatorController _Controller;
    readonly TagParameters       _Parameters;
    readonly PlcTagDto           _Tag;
    #endregion
    
    #region Property
    
    #endregion


    #region Method
    #region Overrides of Tag<T>

    protected override T InternalRead()
    {
        var res=(T)Convert.ChangeType(_Controller._ControllerNative.InvokeAsync(_ => _.ReadTag(_Tag)).Result, typeof(T));
        ErrorCode = _Tag.ErrorCode.ToString();
        ErrorDescription = _Tag.ErrorCodeText;
        Exists = _Tag.Exist;
        return res;
    }

    protected override void InternalWrite(T value)
    {
        _Tag.Value       = value;
        _Controller._ControllerNative.InvokeAsync(_ => _.WriteTag(_Tag)).Wait();
        ErrorCode        = _Tag.ErrorCode;
        ErrorDescription = _Tag.ErrorCodeText;
        Exists           = _Tag.Exist;
    }

    protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
    {
        InternalRead();
        return ( _Tag.ErrorCode.ToString(), _Tag.ErrorCodeText, _Tag.Exist );
    }

    #endregion
    #endregion

}
