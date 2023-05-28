using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7Tag< T > : Tag<T> where T : IEquatable<T>
{
public S7Tag(S7Controller controller, S7TagParameters parameters) : base(controller,parameters) {
    _Controller = controller;
    Parameters  = parameters;
}



#region Field{

readonly S7Controller    _Controller; 
readonly S7TagParameters _Parameters;

#endregion     





#region Property

#endregion

#region Method

#region Overrides of Tag<T>

protected override T InternalRead()
{
  var res =  ( T ) Convert.ChangeType( _Controller._ControllerNative.Read(_Parameters.DataType, _Parameters.Db, _Parameters.StartByteAdr, _Parameters.VarType, _Parameters.VarCount,_Parameters.BitAdr ),typeof(T));
  ErrorCode        = "";
  ErrorDescription = "";
  Exists           = true;
  return res;
}

protected override void InternalWrite(T value)
{
    _Controller._ControllerNative.Write(_Parameters.DataType, _Parameters.Db, _Parameters.StartByteAdr, value);
    ErrorCode        = "";
    ErrorDescription = "";
    Exists           = true;
    
}

protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
{
    InternalRead();
    return (string.Empty, string.Empty, true);
}

#endregion

#endregion

}
