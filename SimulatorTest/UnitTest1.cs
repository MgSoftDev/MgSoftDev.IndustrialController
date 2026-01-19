
using System.ComponentModel.DataAnnotations;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore;
using MgSoftDev.IndustrialController.Simulator;
using DataType = MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers.DataType;

namespace SimulatorTest;

public class Tests
{
    [ SetUp ]
    public void Setup() { }

    [ Test ]
    public void WriteArrayTag()
    {
        var controller = new SrtpController("PLC1","192.168.0.1",CpuType.PAC_SYSTEMS);
        controller.Connect();
        var tag = controller.CreateTag<bool>(new SrtpTagParameters("TagBool1", "TagBool1", "TagBool1", DataType.Bool));
        tag.Value.Write(true);
        tag.Value.Read();
        
        Assert.Pass();
    }
}

