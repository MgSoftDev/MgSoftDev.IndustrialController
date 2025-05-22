using System;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;
using InGear = Logix;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore;

public class LogixController :Controller
{
    public LogixController(LogixControllerConnection controllerConnection, ControllerConfig config = null) : base(controllerConnection, config)
    {
        _ControllerNative = new InGear.Controller((InGear.Controller.CPU) controllerConnection.Cpu, controllerConnection.IpAddress);
        _ControllerNative.Timeout = controllerConnection.Timeout;
        _ControllerNative.Path = controllerConnection.Path;
    }

    public LogixController(string ipAddress, ControllerConfig config = null): this(new LogixControllerConnection(ipAddress), config) { }

    public LogixController( string ipAddress, CpuType cpu, ControllerConfig config = null) : this(new LogixControllerConnection(ipAddress, cpu), config)
    {
        
    }

    public LogixController( string ipAddress, CpuType cpu, int timeout, ControllerConfig config = null) : this(new LogixControllerConnection( ipAddress, cpu, timeout), config)
    {
        
    }

    public LogixController( string ipAddress, CpuType cpu, int timeout, string path, ControllerConfig config = null) : this(new LogixControllerConnection( ipAddress, cpu, timeout, path), config)
    {
        
    }
    #region Fields

    internal readonly InGear.Controller _ControllerNative;
    readonly          InGear.Tag        AliveTag = new InGear.Tag("A_L_I_V_E");

    #endregion
    
    
    #region Properties

    public LogixControllerConnection LogixControllerConnection=>( LogixControllerConnection ) base.ControllerConnection;

    #endregion
    
    #region Overrides of Controller

    protected override void InternalConnect() { _ControllerNative.Connect(); }

    protected override void InternalDisconnect() { _ControllerNative.Disconnect(); }

    protected override bool InternalIsConnected()
    {
        try
        {
            _ControllerNative.ReadTag(AliveTag);
        }
        catch ( Exception _ )
        {
        }
        return _ControllerNative.IsConnected;
    }

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        if (parameters is  LogixTagParameters tagParameters) new LogixTag<T>(this, tagParameters);
        
        if (!parameters.Parameters.ContainsKey(nameof(LogixTagParameters.DisplayTagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LogixTagParameters.DisplayTagName)}");
        if (!parameters.Parameters.ContainsKey(nameof(LogixTagParameters.DisplayTagType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LogixTagParameters.DisplayTagType)}");
        if (!parameters.Parameters.ContainsKey(nameof(LogixTagParameters.TagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LogixTagParameters.TagName)}");
        if(!parameters.Parameters.ContainsKey(nameof(LogixTagParameters.TagType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LogixTagParameters.TagType)}");
        if(!parameters.Parameters.ContainsKey(nameof(LogixTagParameters.Length))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LogixTagParameters.Length)}");
        if(!parameters.Parameters.ContainsKey(nameof(LogixTagParameters.AlignArray))) throw new Exception($"TagParameters must contain a parameter with key {nameof(LogixTagParameters.AlignArray)}");
        
        var displayTagName = parameters.Parameters[nameof(LogixTagParameters.DisplayTagName)].ToString();
        var displayTagType = parameters.Parameters[nameof(LogixTagParameters.DisplayTagType)].ToString();
        var tagName        = (string)  Convert.ChangeType( parameters.Parameters[ nameof(LogixTagParameters.TagName) ], typeof(string));
        var tagType        = (TagType ) Enum.Parse( typeof(TagType ),parameters.Parameters[ nameof(LogixTagParameters.TagType) ].ToString());
        var length         = (int) Convert.ChangeType(  parameters.Parameters[ nameof(LogixTagParameters.Length) ], typeof(int));
        var alignArray     = (bool) Convert.ChangeType(  parameters.Parameters[ nameof(LogixTagParameters.AlignArray) ], typeof(bool));


        return new LogixTag<T>(this, new LogixTagParameters(displayTagName,displayTagType,tagName, tagType, length, alignArray));
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        var tag = InternalCreateTag<T>(parameters);
        var res =tag.UpdateStatus();

        return res.Ok && tag.Exists;
    }

    #endregion
}
