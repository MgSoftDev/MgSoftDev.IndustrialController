# Allen Bradley — Ingear Logix

| | |
|---|---|
| **Package** | `MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore` |
| **Factory** | `LogixControllerFactory` |
| **Namespace** (controller, factory, tag) | `MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore` |
| **Namespace** (connection, parameters) | `MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix` |
| **Namespace** (enums) | `MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers` |
| **Driver** | INGEAR .NET Logix (`MGSoftLogixV7`) |
| **Protocol** | EtherNet/IP |
| **Targets** | **net4.8 only** |

> **Prefer [LibPlcTag](allen-bradley-libplctag.md) unless you specifically need INGEAR.** This
> provider is .NET Framework only and needs an INGEAR runtime license to talk to real hardware — the
> assemblies compile and the code runs without one, but connections to a PLC will fail. It exists for
> existing deployments that already own the license.

## Connection

```csharp
public LogixControllerConnection(string displayName, string ipAddress, CpuType cpu = CpuType.LOGIX)
public LogixControllerConnection(string displayName, string ipAddress, CpuType cpu, int timeout)
public LogixControllerConnection(string displayName, string ipAddress, CpuType cpu,
                                 int timeout, string path)
```

`Port` is fixed at 0 — the INGEAR driver manages the EtherNet/IP port itself.

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `Cpu` | `CpuType` | `LOGIX` | CPU family |
| `Timeout` | `int` | `3000` | Milliseconds |
| `Path` | `string` | `"0"` | CIP route — the CPU slot |

**`CpuType`**: `LOGIX`, `MICRO`

Direct controller constructors are also available:

```csharp
public LogixController(LogixControllerConnection controllerConnection, ControllerConfig config = null)
public LogixController(string displayName, string ipAddress, ControllerConfig config = null)
public LogixController(string displayName, string ipAddress, CpuType cpu, ControllerConfig config = null)
public LogixController(string displayName, string ipAddress, CpuType cpu, int timeout, ControllerConfig config = null)
public LogixController(string displayName, string ipAddress, CpuType cpu, int timeout, string path, ControllerConfig config = null)
```

## Tag parameters

```csharp
public LogixTagParameters(string displayTagName, string displayTagType,
                          string tagName, TagType tagType)
public LogixTagParameters(string displayTagName, string displayTagType,
                          string tagName, TagType tagType, int length)
public LogixTagParameters(string displayTagName, string displayTagType,
                          string tagName, TagType tagType, int length, bool alignArray)
```

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `TagName` | `string` | — | Symbolic name in the PLC |
| `TagType` | `TagType` | — | Data type |
| `Length` | `int` | `1` | Element count |
| `AlignArray` | `bool` | `false` | Array alignment |

**`TagType`**: `BOOL`, `SINT`, `INT`, `DINT`, `REAL`, `LINT`, `STRING`, `OBJECT`

## Choosing T

| `TagType` | `CreateTag<T>` |
|---|---|
| `BOOL` | `bool` |
| `SINT` | `sbyte` |
| `INT` | `short` |
| `DINT` | `int` |
| `LINT` | `long` |
| `REAL` | `float` |
| `STRING` | `string` |

## Example

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.LogixCore;

var factory = new LogixControllerFactory();

Controller plc = factory.New(new LogixControllerConnection(
    "AB1", "192.168.1.10", CpuType.LOGIX, timeout: 3000, path: "0")).Throw();

plc.Connect(persist: true);

Tag<int> counter = plc.CreateTag<int>(new LogixTagParameters(
    "Counter", "DINT", "Program:MainProgram.Counter", TagType.DINT)).Throw();

counter.Read();
```

## JSON

```json
{
  "DisplayName": "AB1",
  "IpAddress": "192.168.1.10",
  "Port": 0,
  "Parameters": { "Cpu": "LOGIX", "Timeout": 3000, "Path": "0" }
}
```

```json
{
  "DisplayTagName": "Counter",
  "DisplayTagType": "DINT",
  "Parameters": {
    "TagName": "Program:MainProgram.Counter",
    "TagType": "DINT",
    "Length": 1,
    "AlignArray": false
  }
}
```

## Quirks

- **Connection check.** `InternalIsConnected()` probes a dummy tag named `A_L_I_V_E`. It does not
  need to exist in the PLC — what matters is whether the request round-trips.
- **`Exists` comes from the quality code.** A tag reports `Exists = true` when the driver returns
  `ResultCode.QUAL_GOOD`, so `UpdateStatus()` is the way to tell a missing tag from a bad read.
- **Licensing.** The `MGSoftLogixV7` package bundles the INGEAR assemblies but explicitly excludes
  the license. Without a valid INGEAR license installed, builds succeed and connections fail.
