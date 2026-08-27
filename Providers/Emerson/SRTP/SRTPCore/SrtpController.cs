using System;
using AutomatedSolutions.ASCommStd;
using AutomatedSolutions.ASCommStd.GE.SRTP;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Core.Helpers.Extensions;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;
using Channel = AutomatedSolutions.ASCommStd.GE.SRTP.Net.Channel;
using DataType = MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers.DataType;
using Device = AutomatedSolutions.ASCommStd.GE.SRTP.Device;
using Group = AutomatedSolutions.ASCommStd.GE.SRTP.Group;
using Item = AutomatedSolutions.ASCommStd.GE.SRTP.Item;


namespace MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore;

public class SrtpController :Controller
{
    public SrtpController(SrtpControllerConnection controllerConnection, ControllerConfig config = null) : base(controllerConnection, config)
    {
        _ChannelNative            = new Channel();
        _DeviceNative             = new Device($"{controllerConnection.IpAddress},{controllerConnection.Path}",controllerConnection.Cpu.ConvertByName<Model>(),controllerConnection.Timeout,controllerConnection.TimeoutTransaction);
        _ChannelNative.Devices.Add(_DeviceNative);
    }

    public SrtpController(string displayName, string ipAddress, ControllerConfig config = null): this(new SrtpControllerConnection(displayName,ipAddress), config) { }

    public SrtpController(string displayName,  string ipAddress, CpuType cpu, ControllerConfig config = null) : this(new SrtpControllerConnection(displayName,ipAddress, cpu), config)
    {
        
    }

    public SrtpController(string displayName,  string ipAddress, CpuType cpu, int timeout,int timeoutTransaction, ControllerConfig config = null) : this(new SrtpControllerConnection(displayName, ipAddress, cpu, timeout,timeoutTransaction), config)
    {
        
    }

    public SrtpController(string displayName,  string ipAddress, CpuType cpu, int timeout,int timeoutTransaction, string path, ControllerConfig config = null) : this(new SrtpControllerConnection(displayName, ipAddress, cpu, timeout,timeoutTransaction, path), config)
    {
        
    }
    #region Fields

    internal readonly Channel _ChannelNative;
    internal readonly Device  _DeviceNative;
    readonly          Item    AliveTag =  new Item(){ HWTagName  = "%R1"};
    readonly          Result  _Result = new Result();

    #endregion
    
    
    #region Properties

    public SrtpControllerConnection SrtpControllerConnection=>( SrtpControllerConnection ) base.ControllerConnection;

    #endregion
    
    #region Overrides of Controller

    protected override void InternalConnect() {  }

    protected override void InternalDisconnect() {  }

    protected override bool InternalIsConnected()
    {
        try
        {
            _DeviceNative.Read(AliveTag, _Result);

            return AliveTag.Quality == Quality.GOOD;
        }
        //Opcional en caso de que el tag %R1 no exista en todos los PLCs
        // catch ( ChannelException ex )
        // {
        //     return false;
        // }
        catch ( Exception _ )
        {
        }
        return false;
    }

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();

        if (parameters is  SrtpTagParameters tagParameters) return new SrtpTag<T>(this, tagParameters);
        
        if (!parameters.Parameters.ContainsKey(nameof(SrtpTagParameters.TagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(SrtpTagParameters.TagName)}");
        if(!parameters.Parameters.ContainsKey(nameof(SrtpTagParameters.DataType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(SrtpTagParameters.DataType)}");
        if(!parameters.Parameters.ContainsKey(nameof(SrtpTagParameters.Elements))) throw new Exception($"TagParameters must contain a parameter with key {nameof(SrtpTagParameters.Elements)}");
        if(!parameters.Parameters.ContainsKey(nameof(SrtpTagParameters.StringLength))) throw new Exception($"TagParameters must contain a parameter with key {nameof(SrtpTagParameters.StringLength)}");
        
        
        var tagName      = (string)  Convert.ChangeType( parameters.Parameters[ nameof(SrtpTagParameters.TagName) ], typeof(string));
        var tagType      = (DataType ) Enum.Parse( typeof(DataType ),parameters.Parameters[ nameof(SrtpTagParameters.DataType) ].ToString());
        var elements     = (int) Convert.ChangeType(  parameters.Parameters[ nameof(SrtpTagParameters.Elements) ], typeof(int));
        var stringLength = (int) Convert.ChangeType(  parameters.Parameters[ nameof(SrtpTagParameters.StringLength) ], typeof(int));


        return new SrtpTag<T>(this, new SrtpTagParameters(parameters.DisplayTagName,parameters.DisplayTagType,tagName, tagType, elements, stringLength));
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        var tag = InternalCreateTag<T>(parameters);
        var res =tag.UpdateStatus();

        return res.Ok && tag.Exists;
    }

    #endregion
}
