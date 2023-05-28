using System;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using S7.Net;
using CpuType = MgSoftDev.IndustrialController.Siemens.S7_Plc.CpuType;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7Controller : Controller
{
    public S7Controller(CpuType cpu, string ip, short rack, short slot, int port = 102, ControllerConfig config =null) : this(new S7ControllerConnection(cpu, ip, rack, slot, port), config) { }

    public S7Controller(S7ControllerConnection s7ControllerConnection, ControllerConfig config =null) : base(s7ControllerConnection, config)
    {
        _ControllerNative = new Plc(( S7.Net.CpuType ) S7ControllerConnection.Cpu, S7ControllerConnection.IpAddress, S7ControllerConnection.Port, S7ControllerConnection.Rack,
                                    S7ControllerConnection.Slot);
    }

    #region Fields

    internal readonly Plc _ControllerNative;

    #endregion

    #region Properties

    public S7ControllerConnection S7ControllerConnection=>( S7ControllerConnection ) base.ControllerConnection;

    #endregion


    #region Overrides of Controller

    protected override Tag<T> InternalCreateTag< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();
        
        if (parameters is not S7TagParameters tagParameters) throw new Exception("TagParameters must be of type S7TagParameters");

        return new S7Tag<T>(this, tagParameters);
    }

    

    protected override void InternalConnect() { _ControllerNative.Open(); }

    protected override void InternalDisconnect() { _ControllerNative.Close(); }

    protected override bool InternalIsConnected()                                    { return _ControllerNative.IsConnected; }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
        if (parameters == null) throw new NullReferenceException();
        
        if (parameters is not S7TagParameters tagParameters) throw new Exception("TagParameters must be of type S7TagParameters");
        
        var tag =new S7Tag<T>(this, tagParameters);
        return tag.Read().Ok;
    }
    #endregion
}
