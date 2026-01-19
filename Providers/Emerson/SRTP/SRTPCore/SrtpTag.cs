using System;
using AutomatedSolutions.ASCommStd;
using AutomatedSolutions.ASCommStd.GE.SRTP;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers.Extensions;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore.Helpers.Extensions;
using Item = AutomatedSolutions.ASCommStd.GE.SRTP.Item;

namespace MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore;

public class SrtpTag< T > : Tag<T>
{
    public SrtpTag(SrtpController controller, SrtpTagParameters parameters) : base(controller, parameters)
    {
        _Controller = controller;
        _Parameters = parameters;
        var dataType = _Parameters.DataType == SRTP.Helpers.DataType.Bool ? SRTP.Helpers.DataType.Int16 : _Parameters.DataType;
        _TagNative  = new Item(_Parameters.TagName,_Parameters.TagName,_Parameters.Elements,dataType.ConvertByName<DataType>(),_Parameters.StringLength);
    }

    #region Field

    readonly Item              _TagNative;
    readonly SrtpController    _Controller;
    readonly SrtpTagParameters _Parameters;
    readonly Result  _Result = new Result();
    #endregion

    #region Overrides of Tag<T>

    protected override T InternalRead()
    {
        object tagValue = null;
        var tagValueConverted = default(T);
        try
        {
            _Controller._DeviceNative.Read(_TagNative,_Result);
            tagValue          = _TagNative.Values[ 0 ];
            tagValueConverted = ( T ) Convert.ChangeType(tagValue, typeof( T ));
        }
        catch ( InvalidCastException e)
        {
            ErrorDescription = $"Invalid Cast Exception the correct cast is {tagValue.GetType().FullName}";
            throw new Exception($"Invalid Cast Exception the correct cast is {tagValue.GetType().FullName}",e);
        }
        catch ( DeviceException e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {e.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }
        catch ( ChannelException e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {e.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }
        catch ( ItemException e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {e.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }
        catch ( Exception e )
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }

        if (tagValue == null)
        {
            ErrorDescription = "Tag value is null";
            throw new Exception("Tag value is null");
        }
        
        ErrorCode        = "";
        ErrorDescription = "";
        Exists           = _TagNative.Quality == Quality.GOOD;

        return  tagValueConverted;
    }

    protected override void InternalWrite(T value)
    {
        try
        {
            _TagNative.Values[ 0 ] = value.ConvertTo(_Parameters.DataType);
            _Controller._DeviceNative.Write(_TagNative, _TagNative.Values[ 0 ], _Result);
        }
        catch ( DeviceException e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {e.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }
        catch ( ChannelException e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {e.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }
        catch ( ItemException e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {e.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw;
        }
        catch ( Exception e)
        {
            ErrorDescription = $"{_Result?.EvArgs?.ErrorCode} {_Result?.EvArgs?.Message} {e.Message}";
            throw; 
        }
        ErrorCode        = "";
        ErrorDescription = "";
        Exists           = _TagNative.Quality == Quality.GOOD;
    }

    protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
    {
        InternalRead();

        return ( ErrorCode, ErrorDescription, _TagNative.Quality == Quality.GOOD );
    }

    #endregion
}
