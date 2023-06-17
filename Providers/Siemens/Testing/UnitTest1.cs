using System.Security.Cryptography.X509Certificates;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using MgSoftDev.IndustrialController.Siemens.S7_PlcCore;
using MgSoftDev.IndustrialController.Simulator;

namespace Testing;

public class Tests
{
    [ SetUp ]
    public void Setup() { }

    [ Test ]
    public void Test1()
    {

        Controller plc = new S7Controller(CpuType.S71500, "192.168.0.35",0,1);
        Controller plc2 = new S7Controller(new S7ControllerConnection(CpuType.S71500, "192.168.0.35",0,1));
        var p = new TagParameters("cxv", "xcv", new Dictionary<string, object>()
        {
            {"DataType",DataType.DataBlock},
            {"Db",8},
            {"VarType",VarType.String},
            {"StartByteAdr",32},
            {"VarCount",10},
            {"BitAdr",(byte)0},
        });
        plc.Connect();
        
        
        
        var Tag = plc.CreateTag<string>(p);
        Tag.Value.Write("123456789");
        
        // DI
        ControllerFactory factory = new SimulatorControllerFactory();
        
        // consumir DI
        Controller plc3 = factory.New(new S7ControllerConnection(CpuType.S71500, "127.0.0.1",0,1));
        
        
        
        

        Assert.Pass();
    }
    [ Test ]
    public void Test2()
    {

        Controller plc  = new S7Controller(CpuType.S71500, "127.0.0.1",0,1);
        Controller plc2 = new S7Controller(new S7ControllerConnection(CpuType.S71500, "127.0.0.1",0,1));
        
        
        // DI
        IMyFactoryBase factory = new MyFactory();
        
        // consumir DI
        Controller plc3 = factory.New(CpuType.S71500, "127.0.0.1",0,1);
        
        
        
        

        Assert.Pass();
    }
}


public interface IMyFactoryBase
{
    Controller New(CpuType cpu, string ip, short rack, short slot, int port = 102);
}

public class MyFactory : IMyFactoryBase
{
    public Controller New(CpuType cpu, string ip, short rack, short slot, int port = 102)
    {
        
       // return new Controller(cpu, ip, rack, slot, port);
       return new SimulatorController( ip,port);
    }
}