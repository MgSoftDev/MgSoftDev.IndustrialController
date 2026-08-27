# Allen Bradley — Ingear ABLink (PLC-5 / SLC / MicroLogix)

| | |
|---|---|
| **Package** | `MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore` |
| **Factory** | `ABLinkControllerFactory` |
| **Namespace** (controller, factory, tag) | `MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore` |
| **Namespace** (connection, parameters) | `MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink` |
| **Namespace** (enums) | `MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers` |
| **Driver** | INGEAR ABLink (`MGSoftABLinkV4`) |
| **Targets** | **net4.8 only** |

For the classic Allen Bradley families that predate symbolic tags: **PLC-5, SLC 500 and MicroLogix**,
addressed with file notation (`N7:0`, `B3:0/1`, `F8:2`).

> Needs an INGEAR runtime license, same as [Ingear Logix](allen-bradley-ingear-logix.md). If you
> would rather avoid that, [LibPlcTag](allen-bradley-libplctag.md) also reaches these PLCs via
> `PlcType.Plc5`, `Slc500` and `MicroLogix`.

## Connection

```csharp
public ABLinkControllerConnection(string displayName, string ipAddress, CpuType cpu,
                                  DriverType driverType, int timeout = 3000)
public ABLinkControllerConnection(string displayName, string ipAddress, CpuType cpu,
                                  DriverType driverType, string path)
public ABLinkControllerConnection(string displayName, string ipAddress, CpuType cpu,
                                  DriverType driverType, int timeout, string path)
```

`Port` is fixed at 0.

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `Cpu` | `CpuType` | — | CPU family |
| `Driver` | `DriverType` | — | Communication driver |
| `Timeout` | `int` | `3000` | Milliseconds |
| `Path` | `string` | `"0"` | Route |

**`CpuType`**: `PLC`, `PLCCNET`, `SLC`, `MLC`, `ML1100`

**`DriverType`**: `ENET`, `ENETIP`, `NETENI`

| Hardware | Typical `Cpu` / `Driver` |
|---|---|
| PLC-5 with Ethernet side card | `PLC` / `ENET` |
| SLC 5/05 | `SLC` / `ENETIP` |
| MicroLogix 1100/1400 | `ML1100` / `ENETIP` |
| Any of the above behind a 1761-NET-ENI | matching CPU / `NETENI` |

Direct controller constructors:

```csharp
public ABLinkController(ABLinkControllerConnection controllerConnection, ControllerConfig config = null)
public ABLinkController(string displayName, string ipAddress, CpuType cpu, DriverType driverType, int timeout = 3000, ControllerConfig config = null)
public ABLinkController(string displayName, string ipAddress, CpuType cpu, DriverType driverType, string path, ControllerConfig config = null)
public ABLinkController(string displayName, string ipAddress, CpuType cpu, DriverType driverType, int timeout, string path, ControllerConfig config = null)
```

## Tag parameters

```csharp
public ABLinkTagParameters(string displayTagName, string displayTagType,
                           string tagName, int length = 1)
```

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `TagName` | `string` | — | File address: `N7:0`, `B3:0/1`, `F8:2`, `T4:0.ACC` |
| `TagType` | `TagType` | `UNKNOWN` | **Resolved automatically** — see below |
| `Length` | `int` | `1` | Element count |

**`TagType`**: `BOOLEAN`, `INTEGER`, `LONG`, `FLOAT`, `STRING`, `ASCII`, `BCD`, `TMRBLOCK`,
`CTRBLOCK`, `CTLBLOCK`, `MSGBLOCK`, `PIDBLOCK`, `SFCBLOCK`, `XFRBLOCK`, `CLOCK`, `SINT`, `LINT`,
`OBJECT`, `UNKNOWN`

Unlike every other provider, **you do not specify the tag type**. The constructor forces
`TagType.UNKNOWN` and the driver discovers the real type on the first read, at which point
`UpdateStatus()` writes it back into the parameters. Until then, `Parameters.TagType` reads as
`UNKNOWN` — which is expected, not a failure.

You still pick `T` in `CreateTag<T>` yourself, and it still has to match:

| Address prefix | Meaning | `CreateTag<T>` |
|---|---|---|
| `B3:0/1` | Bit | `bool` |
| `N7:0` | Integer | `short` |
| `F8:0` | Float | `float` |
| `ST10:0` | String | `string` |

## Example

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLinkCore;

var factory = new ABLinkControllerFactory();

Controller plc = factory.New(new ABLinkControllerConnection(
    "SLC1", "192.168.1.20", CpuType.SLC, DriverType.ENETIP, timeout: 3000)).Throw();

plc.Connect(persist: true);

Tag<short> counter = plc.CreateTag<short>(new ABLinkTagParameters("Counter", "N7:0", "N7:0")).Throw();
counter.Read();

Tag<bool> running = plc.CreateTag<bool>(new ABLinkTagParameters("Running", "B3:0/1", "B3:0/1")).Throw();
running.Read();
```

## JSON

```json
{
  "DisplayName": "SLC1",
  "IpAddress": "192.168.1.20",
  "Port": 0,
  "Parameters": { "Cpu": "SLC", "Driver": "ENETIP", "Timeout": 3000, "Path": "0" }
}
```

```json
{
  "DisplayTagName": "Counter",
  "DisplayTagType": "N7:0",
  "Parameters": { "TagName": "N7:0", "TagType": "UNKNOWN", "Length": 1 }
}
```

## Quirks

- **Connection check.** `InternalIsConnected()` probes `N7:0`. That address exists on essentially
  every SLC/PLC-5 program, but if yours does not have an N7 file the check will report the PLC as
  disconnected even when it is reachable.
- **Type discovery mutates the parameters.** `InternalUpdateStatus()` writes the discovered type into
  `Parameters.TagType` and into the parameter dictionary, so the same `ABLinkTagParameters` instance
  changes after the first read.
