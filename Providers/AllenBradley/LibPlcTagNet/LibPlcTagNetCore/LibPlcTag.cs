using System;
using IndustrialController.AllenBradley.LibPlcTagNetCore.Helpers.Extensions;
using IndustrialController.AllenBradley.LibPlcTagNetCore.Mappers;
using libplctag;
using libplctag.DataTypes;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers.Extensions;
using ITag = libplctag.ITag;
using PlcType = libplctag.PlcType;
using Protocol = libplctag.Protocol;
using Status = libplctag.Status;

namespace IndustrialController.AllenBradley.LibPlcTagNetCore;

public class LibPlcTag< T > : Tag<T> 
{
    public LibPlcTag(LibPlcController controller, LibPlcTagParameters parameters) : base(controller, parameters)
    {
        _Controller = controller;
        _Parameters = parameters;
        _TagNative  = GetTagNative();
    }

    #region Field

    readonly ITag                _TagNative;
    readonly LibPlcController    _Controller;
    readonly LibPlcTagParameters _Parameters;

    #endregion

    #region Overrides of Tag<T>

    protected override T InternalRead()
    {
        _TagNative.Read();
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
        
        
        var status = _TagNative.GetStatus();
        if (_TagNative.Value == null) throw new Exception("Tag value is null");
        ErrorCode        = status.ToString();
        ErrorDescription = status.ToString();
        Exists           = status == Status.Ok;


        return ( T ) Convert.ChangeType(_TagNative.Value, typeof( T ));
    }

    protected override void InternalWrite(T value)
    {
        if (_Parameters.ArrayDimensions == null) _TagNative.Value = value.ConvertTo(_Parameters.TagType);
        else _TagNative.Value                                     = value;
        _TagNative.Write();
        var status = _TagNative.GetStatus();
        ErrorCode        = status.ToString();
        ErrorDescription = status.ToString();
        Exists           = status == Status.Ok;
    }

    protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
    {
        InternalRead();
        var status = _TagNative.GetStatus();

        return ( status.ToString(), status.ToString(), status == Status.Ok );
    }

    #endregion

    private ITag GetTagNative()
    {
        ITag tag = null;

        if (_Parameters.ArrayDimensions == null)
        {
            tag = _Parameters.TagType switch
                  {
                      TagType.BOOL  =>new Tag<BoolPlcMapper, bool>(),
                      TagType.SINT  =>new Tag<SintPlcMapper, sbyte>(),
                      TagType.INT   =>new Tag<IntPlcMapper, short>(),
                      TagType.DINT  =>new Tag<DintPlcMapper, int>(),
                      TagType.LINT  =>new Tag<LintPlcMapper, long>(),
                      TagType.REAL  =>new Tag<RealPlcMapper, float>(),
                      TagType.LREAL =>new Tag<RealPlcMapper, float>(),
                      TagType.STRING=>_Controller.LibPlcControllerConnection.PlcType == MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.PlcType.Omron ? new Tag<OmronStringPlcMapper, string>()
                : new Tag<CommonStringPlcMapper, string>(),
            TagType.Timer =>new Tag<TimerPlcMapper, AbTimer>(),
            TagType.Udt =>new Tag<UdtInfoPlcMapper, UdtInfo>(),
            _=>throw new ArgumentOutOfRangeException(nameof(_Parameters.TagType), _Parameters.TagType, null)
            };
        }
        else if (_Parameters.ArrayDimensions.Rank == 1)
        {
            tag = _Parameters.TagType switch
                  {
                      TagType.BOOL  =>new Tag<BoolPlcMapper, bool[]>(),
                      TagType.SINT  =>new Tag<SintPlcMapper, sbyte[]>(),
                      TagType.INT   =>new Tag<IntPlcMapper, short[]>(),
                      TagType.DINT  =>new Tag<DintPlcMapper, int[]>(),
                      TagType.LINT  =>new Tag<LintPlcMapper, long[]>(),
                      TagType.REAL  =>new Tag<RealPlcMapper, float[]>(),
                      TagType.LREAL =>new Tag<RealPlcMapper, float[]>(),
                      TagType.STRING=>new Tag<CommonStringPlcMapper, string[]>(),
                      TagType.Timer =>new Tag<TimerPlcMapper, AbTimer[]>(),
                      TagType.Udt   =>new Tag<UdtInfoPlcMapper, UdtInfo>(),
                      _             =>throw new ArgumentOutOfRangeException(nameof(_Parameters.TagType), _Parameters.TagType, null)
                  };
        }
        else
        {
            tag = _Parameters.TagType switch
                  {
                      TagType.BOOL  =>new Tag<BoolPlcMapper, bool[ , ]>(),
                      TagType.SINT  =>new Tag<SintPlcMapper, sbyte[ , ]>(),
                      TagType.INT   =>new Tag<IntPlcMapper, short[ , ]>(),
                      TagType.DINT  =>new Tag<DintPlcMapper, int[ , ]>(),
                      TagType.LINT  =>new Tag<LintPlcMapper, long[ , ]>(),
                      TagType.REAL  =>new Tag<RealPlcMapper, float[ , ]>(),
                      TagType.LREAL =>new Tag<RealPlcMapper, float[ , ]>(),
                      TagType.STRING=>new Tag<CommonStringPlcMapper, string[ , ]>(),
                      TagType.Timer =>new Tag<TimerPlcMapper, AbTimer[ , ]>(),
                      TagType.Udt   =>new Tag<UdtInfoPlcMapper, UdtInfo>(),
                      _             =>throw new ArgumentOutOfRangeException(nameof(_Parameters.TagType), _Parameters.TagType, null)
                  };
        }

        tag.Gateway               = _Controller.LibPlcControllerConnection.IpAddress;
        tag.Path                  = _Controller.LibPlcControllerConnection.Path;
        tag.PlcType               =  _Controller.LibPlcControllerConnection.PlcType.ConvertByName<PlcType>();
        tag.Protocol              =  _Controller.LibPlcControllerConnection.Protocol.ConvertByName<Protocol>();
        tag.ArrayDimensions       = _Parameters.ArrayDimensions;
        tag.AllowPacking          = _Parameters.AllowPacking;
        tag.UseConnectedMessaging = _Parameters.UseConnectedMessaging;
        tag.Name                  = _Parameters.TagName;

        return tag;
    }
}
