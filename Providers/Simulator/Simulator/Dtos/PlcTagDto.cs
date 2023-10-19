using System;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MgSoftDev.IndustrialController.Simulator.Dtos;

public class PlcTagDto : BindableBase
{
    public PlcTagDto(ControllerConnection controllerConnection, TagParameters tagParameters, Type valueType, object value)
    {
        ControllerConnection = controllerConnection;
        TagParameters        = tagParameters;
        ValueType            = valueType;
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
            // Asegúrese de que esto sea un array del tipo correcto
            try
            {
                if (value == null)
                {
                    SetProperty(ref _Value, value);  
                    _JsonValue = string.Empty;
                    RaisePropertyChanged(nameof(JsonValue));
                }

                var json = JsonConvert.SerializeObject(value);
                value = JsonConvert.DeserializeObject(json, ValueType);
                SetProperty(ref _Value, value);
                _JsonValue = json;
                RaisePropertyChanged(nameof(JsonValue));
            }
            catch ( JsonException )
            {
                // Value no era de la forma que esperábamos, ignóralo y sigue adelante
            }
        }
    }


    private string _JsonValue;

    [ JsonIgnore ]
    public string JsonValue
    {
        get=>_JsonValue;
        set
        {
            try
            {
                var obj =JsonConvert.DeserializeObject(value, ValueType);
                _Value = obj;
                RaisePropertyChanged(nameof(Value));
                SetProperty(ref _JsonValue, value);
            }
            catch ( Exception e)
            {
               
            }
        }
    }

    private string _Group;

    public string Group
    {
        get=>_Group;
        set=>SetProperty(ref _Group, value);
    }

    private int _IndexOrder=100;

    public int IndexOrder
    {
        get=>_IndexOrder;
        set=>SetProperty(ref _IndexOrder, value);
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

    private bool _Exist = true;

    public bool Exist
    {
        get=>_Exist;
        set=>SetProperty(ref _Exist, value);
    }

    private string _ErrorCode = string.Empty;

    public string ErrorCode
    {
        get=>_ErrorCode;
        set=>SetProperty(ref _ErrorCode, value);
    }

    private string _ErrorCodeText = "Success";

    public string ErrorCodeText
    {
        get=>_ErrorCodeText;
        set=>SetProperty(ref _ErrorCodeText, value);
    }

    #endregion
}
