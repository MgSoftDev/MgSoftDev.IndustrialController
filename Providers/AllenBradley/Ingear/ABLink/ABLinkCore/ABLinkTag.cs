using System;
using ABLink;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore.Helpers.Extensions;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers.Extensions;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore;

public class ABLinkTag< T > : Tag<T> 
{
    public ABLinkTag(ABLinkController controller, ABLinkTagParameters parameters) : base(controller, parameters)
    {
        _Controller = controller;
        _Parameters = parameters;
        _TagNative  = new Tag( _Parameters.TagName,_Parameters.Length);
        
    }

    #region Field

    readonly Tag                 _TagNative;
    readonly ABLinkController    _Controller;
    readonly ABLinkTagParameters _Parameters;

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
        Exists           = _TagNative.QualityCode == ResultCode.QUAL_GOOD;

        return ( T ) Convert.ChangeType(_TagNative.Value, typeof( T ));
    }

    protected override void InternalWrite(T value)
    {
        _TagNative.Value = value.ConvertTo(_Parameters.TagType);
        _Controller._ControllerNative.WriteTag(_TagNative);
        ErrorCode        = _TagNative.ErrorCode.ToString();
        ErrorDescription = _TagNative.ErrorString;
        Exists           = _TagNative.QualityCode == ResultCode.QUAL_GOOD;
    }

    protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
    {
        InternalRead();
        
        // for AbLink the TagType is not known until the tag is read
        _Parameters.TagType                                        = _TagNative.DataType.ConvertByName<TagType>();
        Parameters.Parameters[nameof(ABLinkTagParameters.TagType)] = _Parameters.TagType;
        
        return ( _TagNative.ErrorCode.ToString(), ErrorDescription, _TagNative.QualityCode == ResultCode.QUAL_GOOD );
    }

    #endregion
}
