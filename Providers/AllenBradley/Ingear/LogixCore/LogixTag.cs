using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore.Helpers.Extensions;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers.Extensions;
using InGear = Logix;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore;

public class LogixTag< T > : Tag<T>
{
    public LogixTag(LogixController controller, LogixTagParameters parameters) : base(controller, parameters)
    {
        _Controller = controller;
        _Parameters = parameters;
        _TagNative  = new InGear.Tag(_Parameters.TagName,  _Parameters.TagType.ConvertByName<InGear.Tag.ATOMIC>(), _Parameters.Length, _Parameters.AlignArray);
    }

    #region Field

    readonly InGear.Tag         _TagNative;
    readonly LogixController    _Controller;
    readonly LogixTagParameters _Parameters;

    #endregion

    #region Overrides of Tag<T>

    protected override T InternalRead()
    {
        _Controller._ControllerNative.ReadTag(_TagNative);
        try
        {
            var d =( T ) Convert.ChangeType(_TagNative.Value, typeof( T ));
        }
        catch ( InvalidCastException e)
        {
            throw new Exception($"Invalid Cast Exception the correct cast is {_TagNative.Value.GetType().FullName}",e);
        }
        catch ( Exception e )
        {
           
            throw;
        }
        
        if (_TagNative.Value == null) throw new Exception("Tag value is null");
        
        ErrorCode        = _TagNative.ErrorCode.ToString();
        ErrorDescription = _TagNative.ErrorString;
        Exists           = _TagNative.QualityCode == InGear.ResultCode.QUAL_GOOD;

        return ( T ) Convert.ChangeType(_TagNative.Value, typeof( T ));
    }

    protected override void InternalWrite(T value)
    {
        _TagNative.Value = value.ConvertTo(_Parameters.TagType);
        _Controller._ControllerNative.WriteTag(_TagNative);
        ErrorCode        = _TagNative.ErrorCode.ToString();
        ErrorDescription = _TagNative.ErrorString;
        Exists           = _TagNative.QualityCode == InGear.ResultCode.QUAL_GOOD;
    }

    protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
    {
        InternalRead();

        return ( _TagNative.ErrorCode.ToString(), ErrorDescription, _TagNative.QualityCode == InGear.ResultCode.QUAL_GOOD );
    }

    #endregion
}
