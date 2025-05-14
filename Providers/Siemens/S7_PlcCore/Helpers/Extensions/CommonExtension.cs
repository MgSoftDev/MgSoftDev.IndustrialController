using System;
using MgSoftDev.ReturningCore;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore.Helpers.Extensions;

public static class CommonExtension
{
    public static T ConvertTo< T >(this object obj) { return ( T ) Convert.ChangeType(obj, typeof( T )); }

    public static object ConvertTo(this object obj, S7_Plc.VarType type)
    {
        return type switch
               {
                   S7_Plc.VarType.Bit  =>obj.ConvertTo<bool>(),
                   S7_Plc.VarType.Byte =>obj.ConvertTo<byte>(),
                   S7_Plc.VarType.Word =>obj.ConvertTo<ushort>(),
                   S7_Plc.VarType.DWord=>obj.ConvertTo<uint>(),
                   S7_Plc.VarType.Int      =>obj.ConvertTo<short>(),
                   S7_Plc.VarType.DInt     =>obj.ConvertTo<int>(),
                   S7_Plc.VarType.Real     =>obj.ConvertTo<float>(),
                   S7_Plc.VarType.LReal    =>obj.ConvertTo<double>(),
                   S7_Plc.VarType.String   =>obj.ConvertTo<string>(),
                   S7_Plc.VarType.S7String =>obj.ConvertTo<string>(),
                   S7_Plc.VarType.S7WString=>obj.ConvertTo<string>(),
                   _                       =>obj
               };
    }
}
