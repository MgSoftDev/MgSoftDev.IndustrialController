using System;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;
using MgSoftDev.IndustrialController.Core;

namespace IndustrialController.AllenBradley.LibPlcTagNetCore;

public class LibPlcControllerFactory : ControllerFactory
{
    public LibPlcControllerFactory(ControllerConfig config = null) : base(config) { }

    #region Overrides of ControllerFactoryBase<ConnectionParameters>

    protected override Controller NewInternal(ControllerConnection controllerConnection)
    {
        if (controllerConnection == null) throw new Exception("ControllerConnection must not be null");

        if (controllerConnection is LibPlcControllerConnection conn) return new LibPlcController(conn, ControllerConfig);

        if (!controllerConnection.Parameters.ContainsKey(nameof(LibPlcControllerConnection.Path)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LibPlcControllerConnection.Path)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(LibPlcControllerConnection.PlcType)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LibPlcControllerConnection.PlcType)}");
        if (!controllerConnection.Parameters.ContainsKey(nameof(LibPlcControllerConnection.Protocol)))
            throw new Exception($"ControllerConnection must contain a parameter with key {nameof(LibPlcControllerConnection.Protocol)}");

        var ip   = controllerConnection.IpAddress;
        var port = controllerConnection.Port;
        var path = ( string ) Convert.ChangeType(controllerConnection.Parameters[ nameof(LibPlcControllerConnection.Path) ], typeof( string ));
        var plcType = ( MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.PlcType ) Enum.Parse(
            typeof( MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.PlcType ), controllerConnection.Parameters[ nameof(LibPlcControllerConnection.PlcType) ].ToString());
        var protocol = ( MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.Protocol ) Enum.Parse(
            typeof( MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums.Protocol ), controllerConnection.Parameters[ nameof(LibPlcControllerConnection.Protocol) ].ToString());


        return new LibPlcController(new LibPlcControllerConnection(controllerConnection.DisplayName,ip, plcType, protocol, path, port), ControllerConfig);
    }

    #endregion
}
