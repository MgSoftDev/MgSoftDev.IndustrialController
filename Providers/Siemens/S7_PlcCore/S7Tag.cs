using System;
using System.Linq;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers.Extensions;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using MgSoftDev.IndustrialController.Siemens.S7_PlcCore.Helpers.Extensions;
using S7.Net;
using DataType = S7.Net.DataType;
using VarType = S7.Net.VarType;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7Tag< T > : Tag<T> 
{
    public S7Tag(S7Controller controller, S7TagParameters parameters) : base(controller, parameters)
    {
        _Controller  = controller;
        _Parameters  = parameters;
         _EmptyString = Enumerable.Range(0, _Parameters.VarCount <3?1:_Parameters.VarCount -2).Select(e => ((char)0).ToString()).Aggregate((x, y) => x + y) ;
    }


    #region Field

    readonly string _EmptyString;
    readonly S7Controller    _Controller;
    readonly S7TagParameters _Parameters;

    #endregion


    #region Property

    #endregion

    #region Method

    #region Overrides of Tag<T>

    protected override T InternalRead()
    {
        var readValue = _Controller._ControllerNative.Read(_Parameters.DataType.ConvertByName<DataType>(), _Parameters.Db, _Parameters.StartByteAdr, _Parameters.VarType.ConvertByName<VarType>(), _Parameters.VarCount,
                                                           _Parameters.BitAdr);
        var res    = default(T);

        try
        {
           res = ( T ) Convert.ChangeType(readValue, typeof( T ));
        }
        catch ( InvalidCastException e)
        {
            throw new Exception($"Invalid Cast Exception the correct cast is {readValue.GetType().FullName}",e);
        }
        catch ( Exception e )
        {
           
            throw;
        }
        
        if(res!= null &&( _Parameters.VarType == S7_Plc.VarType.String || _Parameters.VarType == S7_Plc.VarType.S7String || _Parameters.VarType == S7_Plc.VarType.S7WString ))
        {
            var str = res.ToString();
            if (_Parameters.VarType == S7_Plc.VarType.String)
            {
                var length     = Convert.ToUInt16(_Controller._ControllerNative.Read( _Parameters.DataType.ConvertByName<DataType>(), _Parameters.Db, _Parameters.StartByteAdr+1, VarType.Byte,1));
                
                str = str.Substring(2, length<=(_Parameters.VarCount-2)?length:(_Parameters.VarCount-2));
                str =str.Replace(Convert.ToChar(0).ToString(), "");
            }
            res = ( T ) (object)str;
        }
        ErrorCode        = "";
        ErrorDescription = "";
        Exists           = true;

        return res;
    }

    protected override void InternalWrite(T value)
    {
        var nativeValue                 = value.ConvertTo(_Parameters.VarType);
        if( _Parameters.VarType == S7_Plc.VarType.String || _Parameters.VarType == S7_Plc.VarType.S7String || _Parameters.VarType == S7_Plc.VarType.S7WString )
        {
            var str = nativeValue?.ToString() ??"";
            var len = str.Length >_Parameters.VarCount - 2?_Parameters.VarCount - 2:str.Length;
            // Take maximum _Parameters.VarCount-2 characters
            str = str + _EmptyString;
            str = len >= _Parameters.VarCount - 2 ? str.Substring(0, _Parameters.VarCount - 2) : str;
            str = $"?{( char ) (len)}{str}";
            
            _Controller._ControllerNative.Write(_Parameters.DataType.ConvertByName<DataType>(), _Parameters.Db, _Parameters.StartByteAdr, str,-1);
        }
        else if (_Parameters.VarType == S7_Plc.VarType.Bit)
        {
            _Controller._ControllerNative.Write( _Parameters.DataType.ConvertByName<DataType>(), _Parameters.Db, _Parameters.StartByteAdr, nativeValue,_Parameters.BitAdr);
        }
        else
        {
            _Controller._ControllerNative.Write(_Parameters.DataType.ConvertByName<DataType>(), _Parameters.Db, _Parameters.StartByteAdr, nativeValue,-1);
        }
        ErrorCode        = "";
        ErrorDescription = "";
        Exists           = true;
    }

    protected override (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus()
    {
        InternalRead();

        return ( string.Empty, string.Empty, true );
    }

    #endregion

    #endregion
}
