using System;
using libplctag;
using libplctag.DataTypes;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using MgSoftDev.IndustrialController.Core;
using PlcType = MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.PlcType;
using Protocol = MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.Protocol;

namespace IndustrialController.AllenBradley.LibPlcTagNetCore;

public class LibPlcController :Controller
{
    public LibPlcController(LibPlcControllerConnection controllerConnection, ControllerConfig config = null) : base(controllerConnection, config)
    {
        _Tag= new Tag<BoolPlcMapper, bool>()
        {
            Gateway  = controllerConnection.IpAddress,
            Path     = controllerConnection.Path,
            PlcType  = ( libplctag.PlcType ) Enum.Parse(typeof( libplctag.PlcType ), controllerConnection.PlcType.ToString()),
            Protocol = ( libplctag.Protocol ) Enum.Parse(typeof( libplctag.Protocol ), controllerConnection.Protocol.ToString()),
            Name     = "T_E_S_T_A_G", 
        };
    }

    public LibPlcController(string ip, PlcType plcType, Protocol protocol, string path = "1,0", int port = 44818)
    :this(new LibPlcControllerConnection(ip,plcType,protocol,path,port))
    {
    }
    public LibPlcController(string ip, PlcType plcType = PlcType.ControlLogix)
        :this(new LibPlcControllerConnection(ip,plcType, Protocol.ab_eip,"1,0",44818))
    {
      
    }
    #region Fields

    Tag<BoolPlcMapper, bool> _Tag;
   
    #endregion
    
    
    #region Properties

    public LibPlcControllerConnection LibPlcControllerConnection=>( LibPlcControllerConnection ) base.ControllerConnection;

    #endregion
    
    #region Overrides of Controller

    protected override void InternalConnect()
    {
        try
        {
            _Tag.Read();
        }
        catch ( LibPlcTagException ex )
        {
            if(ex.Message == libplctag.Status.ErrorTimeout.ToString())
                throw new Exception("Error to connect",ex);
            
        }
        catch ( Exception e )
        {
            throw e;
        }
    }

    protected override void InternalDisconnect()
    {
        
    }

    protected override bool InternalIsConnected()
    {
        try
        {
            _Tag.Read();
        }
        catch ( LibPlcTagException ex )
        {
            if (ex.Message == libplctag.Status.ErrorTimeout.ToString()) return false;

        }
        catch ( Exception e )
        {
            return false;
        }
        return true;
    }
    
    

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        if (parameters is  LibPlcTagParameters tagParameters) new LibPlcTag<T>(this, tagParameters);
        
        if (!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.DisplayTagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.DisplayTagName)}");
        if (!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.DisplayTagType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.DisplayTagType)}");
        if (!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.TagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.TagName)}");
        if(!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.TagType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.TagType)}");
        if(!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.ArrayDimensions))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.ArrayDimensions)}");
        if(!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.Timeout))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.Timeout)}");
        if(!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.AllowPacking))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.AllowPacking)}");
        if(!parameters.Parameters.ContainsKey(nameof(LibPlcTagParameters.UseConnectedMessaging))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LibPlcTagParameters.UseConnectedMessaging)}");
        
        var displayTagName = parameters.Parameters[nameof(LibPlcTagParameters.DisplayTagName)].ToString();
        var displayTagType = parameters.Parameters[nameof(LibPlcTagParameters.DisplayTagType)].ToString();
        var tagName               = (string)  Convert.ChangeType( parameters.Parameters[ nameof(LibPlcTagParameters.TagName) ], typeof(string));
        var tagType               = (TagType) Enum.Parse(typeof(TagType) ,parameters.Parameters[ nameof(LibPlcTagParameters.TagType) ].ToString());
        var arrayDimensions       = (int[]) Convert.ChangeType(  parameters.Parameters[ nameof(LibPlcTagParameters.ArrayDimensions) ], typeof(int[]));
        var timeout               = TimeSpan.Parse( parameters.Parameters[ nameof(LibPlcTagParameters.Timeout) ].ToString());
        var allowPacking          = (bool?)(parameters.Parameters[ nameof(LibPlcTagParameters.AllowPacking) ]==null?null: Convert.ChangeType(  parameters.Parameters[ nameof(LibPlcTagParameters.AllowPacking) ], typeof(bool?)));
        var useConnectedMessaging = (bool?)(parameters.Parameters[ nameof(LibPlcTagParameters.UseConnectedMessaging) ]==null?null: Convert.ChangeType(  parameters.Parameters[ nameof(LibPlcTagParameters.UseConnectedMessaging) ], typeof(bool?)));


        return new LibPlcTag<T>(this, new LibPlcTagParameters(displayTagName,displayTagType,tagName, tagType, arrayDimensions, timeout, allowPacking, useConnectedMessaging));
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        var tag = InternalCreateTag<T>(parameters);
        var res =tag.UpdateStatus();

        return res.Ok && tag.Exists;
    }

    #endregion
}
