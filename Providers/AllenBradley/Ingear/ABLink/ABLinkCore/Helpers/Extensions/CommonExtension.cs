using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore.Helpers.Extensions;

public static class CommonExtension
{
    public static T ConvertTo< T >(this object obj) { return ( T ) Convert.ChangeType(obj, typeof( T )); }

    public static object ConvertTo(this object obj, TagType type)
    {
        return type switch
               {
                   TagType.BOOLEAN=>obj.ConvertTo<bool>(),
                   TagType.SINT   =>obj.ConvertTo<sbyte>(),
                   TagType.INTEGER=>obj.ConvertTo<short>(),
                   TagType.LONG   =>obj.ConvertTo<int>(),
                   TagType.LINT   =>obj.ConvertTo<long>(),
                   TagType.FLOAT  =>obj.ConvertTo<float>(),
                   TagType.STRING =>obj.ConvertTo<string>(),
                   _              =>obj
               };
    }
}
