# Simulator

| | |
|---|---|
| **Package** | `MgSoftDev.IndustrialController.Simulator` |
| **Factory** | `SimulatorControllerFactory` |
| **Namespace** | `MgSoftDev.IndustrialController.Simulator` |
| **Transport** | IPC over TCP (JKang.IpcServiceFramework) |
| **Server** | `SimulatorServerApp`, listening on `127.0.0.1:1588` |
| **Targets** | net7.0, netstandard2.0 |

A virtual PLC for development and automated tests. Tags are created on first use, so you write the
same application code and get working reads and writes with no hardware and no configuration.

## Architecture

The package is a **client**. The virtual PLC lives in `SimulatorServerApp` — a WPF application in
this repository that holds the tag values and shows them in a grid you can edit by hand, which is
what makes it useful for testing PLC-driven flows.

```
your app ──(IPC/TCP 127.0.0.1:1588)──> SimulatorServerApp ──> in-memory tag list
```

Start the server before connecting:

```bash
dotnet run --project Providers/Simulator/SimulatorServerApp
```

## Connection

```csharp
public SimulatorControllerConnection(string displayName, string ipAddress, int port)
```

No `Parameters` dictionary — just the three base fields.

> **The IP and port are an identity, not an address.** The client always talks to
> `ServerIpAddress`/`ServerPort` (`127.0.0.1:1588`), regardless of what you pass here. The values you
> supply become part of `ConnectionString`, which is how the server keeps one PLC's tags separate
> from another's. Use them to simulate several distinct PLCs — mirroring the real IPs you will use in
> production is a good habit, so the switch to real hardware only changes the factory.

The controller exposes the actual server endpoint:

```csharp
public IPAddress ServerIpAddress { get; set; } = IPAddress.Parse("127.0.0.1");
public int       ServerPort      { get; set; } = 1588;
```

These are read in the constructor, so assigning them after the controller exists has no effect. To
point at a server on another host, subclass or construct accordingly.

Direct constructors:

```csharp
public SimulatorController(string displayName, string iPAddress, int port,
                           Dictionary<string, object> parameters = null,
                           ControllerConfig config = null)
public SimulatorController(ControllerConnection controllerConnection, ControllerConfig config = null)
```

## Tag parameters

There is no `SimulatorTagParameters`. Use the base `TagParameters` directly:

```csharp
new TagParameters(displayTagName, displayTagType, parameters)
```

The simulator resolves a tag by its `DisplayTagName` and the `T` you asked for. `parameters` can be
`null`.

This means you can **reuse the real provider's parameters unchanged**. A `S7TagParameters` is a
`TagParameters`, so the same configuration that addresses `DB17.DBW2` on a real S7 works against the
simulator — it just keys off the display name instead of the address.

## Example

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Simulator;

var factory = new SimulatorControllerFactory(new ControllerConfig { TagCacheEnable = true });

Controller plc = factory.New(new SimulatorControllerConnection("Sim1", "127.0.0.1", 1588)).Throw();
plc.Connect(persist: true);

Tag<int> counter = plc.CreateTag<int>(new TagParameters("Counter", "Int", null)).Throw();
counter.Write(42);
counter.Read();

// arrays work too
Tag<int[]> batch = plc.CreateTag<int[]>(new TagParameters("Batch", "Array[Int]", null)).Throw();
batch.Write(new[] { 1, 2, 3 });
batch.Read();
```

## JSON

```json
{ "DisplayName": "Sim1", "IpAddress": "127.0.0.1", "Port": 1588, "Parameters": {} }
```

```json
{ "DisplayTagName": "Counter", "DisplayTagType": "Int", "Parameters": {} }
```

## Quirks

- **Types are enforced, not converted.** The server remembers the .NET type used when a tag was
  first created. Reading it back as a different `T` fails with
  `Wrong type the expected type is X but the given type is Y for tag …`. That is deliberate: it
  catches the `CreateTag<T>` mismatches that would otherwise only show up against real hardware.
- **Values are in memory only.** Restarting `SimulatorServerApp` clears every tag.
- **Arrays are supported** — values are serialized as JSON and deserialized back to the declared
  type, so `int[]`, `bool[]` and friends round-trip correctly.
