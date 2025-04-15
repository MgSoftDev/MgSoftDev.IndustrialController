using System;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using MgSoftDev.ReturningCore;

namespace IndustrialController.AllenBradley.LibPlcTagNetCore.Helpers.Extensions;

public static class CommonExtension
{
    public static T ConvertTo< T >(this object obj) { return ( T ) Convert.ChangeType(obj, typeof( T )); }

    public static object ConvertTo(this object obj, TagType type)
    {
        return type switch
               {
                   TagType.BOOL  =>obj.ConvertTo<bool>(),
                   TagType.SINT  =>obj.ConvertTo<sbyte>(),
                   TagType.INT   =>obj.ConvertTo<short>(),
                   TagType.DINT  =>obj.ConvertTo<int>(),
                   TagType.LINT  =>obj.ConvertTo<long>(),
                   TagType.REAL  =>obj.ConvertTo<float>(),
                   TagType.LREAL =>obj.ConvertTo<float>(),
                   TagType.STRING=>obj.ConvertTo<string>(),
                   _             =>Returning.Error("ValueTypes is not defined")
               };
    }
}
