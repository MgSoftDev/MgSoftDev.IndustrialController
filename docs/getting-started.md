# Getting started

This walkthrough gets you from an empty project to reading and writing a tag. It uses the
**simulator**, so no PLC is needed — the last section shows the two lines that change when you point
at real hardware.

## 1. Install

Always the core, plus one provider:

```bash
dotnet add package MgSoftDev.IndustrialController.Core
dotnet add package MgSoftDev.IndustrialController.Simulator
```

The provider package pulls in the core, so a single `dotnet add package` for the provider is enough
in practice. Listing both is clearer about the intent.

## 2. Start the simulator server

The `Simulator` package is a **client**. The virtual PLC itself lives in `SimulatorServerApp`, a WPF
app in this repository — build and run it before connecting:

```bash
dotnet run --project Providers/Simulator/SimulatorServerApp
```

It listens on `127.0.0.1:1588` and creates tags the first time you read or write them, remembering
the .NET type you used. Reading a tag back as a different type is an error, not a silent conversion.

## 3. Connect

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator;

var factory = new SimulatorControllerFactory();

var connection = new SimulatorControllerConnection("Sim1", "127.0.0.1", 1588);
Controller plc        = factory.New(connection).Throw();

plc.Connect(persist: true);
```

Three things are happening:

- **`factory.New(...)`** returns `Returning<Controller>`, not a `Controller`. `.Throw()` unwraps it
  and rethrows any failure; if you would rather branch, check `.Ok` and read `.Message` instead.
- The factory **caches** by `connection.ConnectionString`, so calling `New` twice with the same
  connection hands you the same controller. That is what makes it safe to resolve a PLC on demand
  from anywhere in the application.
- **`persist: true`** starts a background task that watches the link and reconnects on its own. In
  production this is what you want; the scan interval defaults to 5 seconds and is configurable:
  `Connect(persist: true, connectionPersistScanTimeInSeconds: 10)`.

`Connect` can come back as `Returning.Unfinished` — code `"001"` means already connected, `"002"`
means not connected yet but persistence is active and will keep trying. Neither is an error.

## 4. Create a tag and use it

```csharp
Tag<int> tag = plc.CreateTag<int>(new TagParameters("Counter", "Int", null)).Throw();

tag.Write(42);
tag.Read();                       // refreshes tag.Value

Console.WriteLine(tag.Value);     // 42
```

`T` in `CreateTag<T>` is the **real .NET type of the value** and must match what the PLC holds:

| PLC value | `T` |
|---|---|
| Bit / Bool | `bool` |
| 16/32-bit integer | `int` (or `short`, `long`) |
| Real / Float | `float` (or `double`) |
| String | `string` |
| Array | `int[]`, `bool[]`, ... |

`DisplayTagType` — the second constructor argument — is only a label for your UI. It has no effect
on how the value is read.

Getting `T` wrong surfaces as a cast error at read time, not at compile time.

## 5. Handle failures

Nothing throws by default. Every operation returns `Returning`:

```csharp
var read = tag.Read();

if (!read.Ok)
{
    Console.WriteLine($"read failed: {read.Message}");
    Console.WriteLine($"tag error:   {tag.ErrorCode} / {tag.ErrorDescription}");
}
```

Tags check `Controller.IsConnected` before touching the wire, so a disconnected PLC gives you a
failed `Returning` rather than a driver exception. In a polling loop you should still check
`IsConnected` yourself to avoid doing useless work:

```csharp
Task.Factory.StartNew(() =>
{
    while (true)
    {
        if (plc.IsConnected)
            tag.Read();

        Thread.Sleep(1000);
    }
}, TaskCreationOptions.LongRunning);
```

Because `Tag<T>` implements `INotifyPropertyChanged`, a loop like this is all a WPF screen needs -
bind straight to `tag.Value` and the UI follows. See [Monitoring UI](monitoring-ui.md).

## 6. Point at a real PLC

Only the factory and the two configuration objects change. Everything after `Connect` is identical:

```csharp
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

var factory = new S7ControllerFactory();

Controller plc = factory.New(
    new S7ControllerConnection("Plc1", CpuType.S71500, "192.168.0.10", rack: 0, slot: 1)).Throw();

plc.Connect(persist: true);

Tag<int> tag = plc.CreateTag<int>(
    new S7TagParameters("Counter", "Int", DataType.DataBlock, db: 17, VarType.Int, startByteAdr: 2)).Throw();
```

In a real application you don't even write the factory name twice - register it once in DI and
inject the base `ControllerFactory` everywhere:

```csharp
services.AddSingleton<ControllerFactory, S7ControllerFactory>();
```

Swapping vendors is then a one-line change. See [Core concepts](core-concepts.md#dependency-injection).

## Where to next

- [Core concepts](core-concepts.md) - caching, `ControllerConfig`, `ITag`, diagnostics
- [Providers](providers/README.md) - the addressing rules for your specific PLC
- [JSON configuration](json-configuration.md) - keeping the tag map in a database
