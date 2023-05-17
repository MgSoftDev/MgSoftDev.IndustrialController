using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7Tag< T > : Tag<T> where T : IEquatable<T>
{
public S7Tag(S7Controller controller, S7TagParameters parameters)  {
    _Controller = controller;
    Parameters  = parameters;
}



#region Field{

readonly S7Controller _Controller; 

#endregion     





#region Property
public S7TagParameters Parameters { get; protected set; }

#endregion

#region Method

#region Overrides of Tag<T>

protected override T InternalRead()
{
  return  ( T ) _Controller._ControllerNative.Read(Parameters.DataType, Parameters.Db, Parameters.StartByteAdr, Parameters.VarType, Parameters.VarCount,Parameters.BitAdr );
}

protected override void InternalWrite(T value)
{
    _Controller._ControllerNative.Write(Parameters.DataType, Parameters.Db, Parameters.StartByteAdr, value);
}

#endregion

#endregion

}
