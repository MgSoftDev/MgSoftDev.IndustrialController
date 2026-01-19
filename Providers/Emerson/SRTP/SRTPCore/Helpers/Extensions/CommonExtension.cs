using System;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;

namespace MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore.Helpers.Extensions;

public static class CommonExtension
{
    public static T ConvertTo< T >(this object obj) { return ( T ) Convert.ChangeType(obj, typeof( T )); }

    public static object ConvertTo(this object obj, DataType type)
    {
        return type switch
               {
                   DataType.Int16  =>obj.ConvertTo<short>(),
                   DataType.UInt16 =>obj.ConvertTo<ushort>(),
                   DataType.BCD16  =>obj.ConvertTo<short>(),
                   DataType.Int32  =>obj.ConvertTo<int>(),
                   DataType.BCD32  =>obj.ConvertTo<int>(),
                   DataType.UInt32 =>obj.ConvertTo<uint>(),
                   DataType.Single =>obj.ConvertTo<float>(),
                   DataType.String =>obj.ConvertTo<string>(),
                   DataType.Bool =>obj.ConvertTo<bool>(),
                   _               =>obj
               };
    }
}
