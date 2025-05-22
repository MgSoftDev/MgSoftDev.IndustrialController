using System;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using S7.Net;
using CpuType = MgSoftDev.IndustrialController.Siemens.S7_Plc.CpuType;
using DataType = MgSoftDev.IndustrialController.Siemens.S7_Plc.DataType;
using VarType = MgSoftDev.IndustrialController.Siemens.S7_Plc.VarType;

namespace MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

public class S7Controller : Controller
{
    public S7Controller(CpuType cpu, string ip, short rack, short slot, int port = 102, ControllerConfig config = null) : this(new S7ControllerConnection(cpu, ip, rack, slot, port), config) { }

    public S7Controller(S7ControllerConnection s7ControllerConnection, ControllerConfig config = null) : base(s7ControllerConnection, config)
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

        if (parameters is S7TagParameters tagParameters) return new S7Tag<T>(this, tagParameters);

        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.DisplayTagName))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.DisplayTagName)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.DisplayTagType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.DisplayTagType)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.DataType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.DataType)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.Db))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.Db)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.VarType))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.VarType)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.StartByteAdr))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.StartByteAdr)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.BitAdr))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.BitAdr)}");
        if (!parameters.Parameters.ContainsKey(nameof(S7TagParameters.VarCount))) throw new Exception($"TagParameters must contain a parameter with key {nameof(S7TagParameters.VarCount)}");

        var displayTagName = parameters.Parameters[nameof(S7TagParameters.DisplayTagName)].ToString();
        var displayTagType = parameters.Parameters[nameof(S7TagParameters.DisplayTagType)].ToString();
        var dataType     = ( DataType ) Enum.Parse( typeof(DataType ),parameters.Parameters[ nameof(S7TagParameters.DataType) ].ToString());
        var db           = (int)Convert.ChangeType( parameters.Parameters[ nameof(S7TagParameters.Db) ],typeof(int));
        var varType      =  ( VarType ) Enum.Parse( typeof(VarType ),parameters.Parameters[ nameof(S7TagParameters.VarType) ].ToString());
        var startByteAdr = (int)Convert.ChangeType( parameters.Parameters[ nameof(S7TagParameters.StartByteAdr) ],typeof(int));
        var bitAdr       = (byte)Convert.ChangeType( parameters.Parameters[ nameof(S7TagParameters.BitAdr) ], typeof(byte));
        var varCount     = (int)Convert.ChangeType( parameters.Parameters[ nameof(S7TagParameters.VarCount) ],typeof(int));

        
        return new S7Tag<T>(this, new S7TagParameters(displayTagName,displayTagType, dataType, db, varType, startByteAdr, bitAdr, varCount));
    }


    protected override void InternalConnect() { _ControllerNative.Open(); }

    protected override void InternalDisconnect() { _ControllerNative.Close(); }

    protected override bool InternalIsConnected()
    {
        try
        {
            // do implement this because the library does not provide a way to check if the controller is connected
            _ControllerNative.Read("DB1.DBX0.0"); //TODO: Find a better way to check if the controller is connected
        }
        catch ( Exception e )
        {
        }

        return _ControllerNative.IsConnected;
    }

    protected override bool InternalIsTagExist< T >(TagParameters parameters = null)
    {
         var tag = InternalCreateTag<T>(parameters);

        var res = tag.UpdateStatus();

        return res.Ok && tag.Exists;
    }

    #endregion
}
