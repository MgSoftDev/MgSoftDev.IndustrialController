using System;

namespace MgSoftDev.IndustrialController.Core.Helpers.Extensions;

public static class CommonExtension
{
   public static TTarget ConvertByName<TTarget>(this Enum value) where TTarget : struct, Enum
    {
        return (TTarget)Enum.Parse(typeof(TTarget), value.ToString(),true);
    }
}
