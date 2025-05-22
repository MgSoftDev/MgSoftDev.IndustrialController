using IndustrialController.AllenBradley.LibPlcTagNetCore;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator;

namespace SimulatorTest;

public class Tests
{
    [ SetUp ]
    public void Setup() { }

    [ Test ]
    public void WriteArrayTag()
    {
        var controller = new SimulatorController("PLC1","192.168.0.1",123);
        controller.Connect();
        var tag  = controller.CreateTag<int[]>(new TagParameters("Test Array", "Array[Int]",null)).Value;
        var vals =new int[] {1,2,3};
        tag.Write(vals);
        Assert.Pass();
    }
    
    [ Test ]
    public void ReadArrayTag()
    {
        var controller = new SimulatorController("PLC1","192.168.0.1",123);
        controller.Connect();
        var tag  = controller.CreateTag<int[]>(new TagParameters("Test Array", "Array[Int]",null)).Value;
        
        tag.Read();
        Assert.Pass(tag.Value[0].ToString());
    }

    [ Test ]
    public void WriteInt16FromInt32()
    {
        var controller = new LibPlcController("Plc 1" ,"192.168.1.60");
        controller.Connect();
        var tag  = controller.CreateTag<int>(new LibPlcTagParameters("Sta10_PlcRequest","INT","Sta10_PlcRequest", TagType.INT)).Value;
        tag.Read();
        string number = "20";
        var res    =tag.Write(number);
        tag.Read();
        Assert.Pass(tag.Value.ToString());
    }
}

