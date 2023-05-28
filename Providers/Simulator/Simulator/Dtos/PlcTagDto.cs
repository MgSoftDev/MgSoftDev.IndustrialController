using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers;

namespace MgSoftDev.IndustrialController.Simulator.Dtos;

public class PlcTagDto : BindableBase
{
    public PlcTagDto(ControllerConnection controllerConnection, TagParameters tagParameters, Type valueType, object value)
    {
        ControllerConnection = controllerConnection;
        TagParameters        = tagParameters;
        ValueType              = valueType;
        Value                = value;
    }

  

    #region Observable Property

    private Type _ValueType;

    public Type ValueType
    {
        get=>_ValueType;
        set=>SetProperty(ref _ValueType, value);
    }

    

    private object _Value;

    public object Value
    {
        get=>_Value;
        set
        {
            try
            {
                var v = Convert.ChangeType(value, ValueType);
                SetProperty(ref _Value, value);
            }
            catch ( Exception e )
            {
               
            }
           
        }
    }

    private ControllerConnection _ControllerConnection;

    public ControllerConnection ControllerConnection
    {
        get=>_ControllerConnection;
        set=>SetProperty(ref _ControllerConnection, value);
    }

    private TagParameters _TagParameters;

    public TagParameters TagParameters
    {
        get=>_TagParameters;
        set=>SetProperty(ref _TagParameters, value);
    }

    private bool _Exist=true;

    public bool Exist
    {
        get=>_Exist;
        set=>SetProperty(ref _Exist, value);
    }

    private string _ErrorCode= string.Empty;

    public string ErrorCode
    {
        get=>_ErrorCode;
        set=>SetProperty(ref _ErrorCode, value);
    }

    private string _ErrorCodeText="Success";

    public string ErrorCodeText
    {
        get=>_ErrorCodeText;
        set=>SetProperty(ref _ErrorCodeText, value);
    }

    #endregion

   
}
