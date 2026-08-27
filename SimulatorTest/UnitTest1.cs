using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator;

namespace SimulatorTest;

/// <summary>
/// Tests that need real hardware (or the Simulator server running). Marked [Explicit] so they never
/// run on CI: run them from the IDE, or with `dotnet test --filter TestCategory=Hardware`.
/// </summary>
[ Explicit ]
public class HardwareTests
{
    [ Test ]
    public void SimulatorWriteAndReadArrayTag()
    {
        var controller = new SimulatorController("PLC1", "192.168.0.1", 123);
        controller.Connect();

        var tag = controller.CreateTag<int[]>(new TagParameters("Test Array", "Array[Int]", null)).Value;

        tag.Write(new[] { 1, 2, 3 });
        tag.Read();

        Assert.That(tag.Value, Is.EqualTo(new[] { 1, 2, 3 }));
    }
}
