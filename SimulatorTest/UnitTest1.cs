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
        var controller = new SimulatorController("192.168.0.1",123);
        controller.Connect();
        var tag  = controller.CreateTag<int[]>(new TagParameters("Test Array", "Array[Int]",null)).Value;
        var vals =new int[] {1,2,3};
        tag.Write(vals);
        Assert.Pass();
    }
    
    [ Test ]
    public void ReadArrayTag()
    {
        var controller = new SimulatorController("192.168.0.1",123);
        controller.Connect();
        var tag  = controller.CreateTag<int[]>(new TagParameters("Test Array", "Array[Int]",null)).Value;
        
        tag.Read();
        Assert.Pass(tag.Value[0].ToString());
    }
}

