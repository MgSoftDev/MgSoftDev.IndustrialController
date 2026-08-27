# Emerson — SRTP

| | |
|---|---|
| **Package** | `MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore` |
| **Factory** | `SrtpControllerFactory` |
| **Namespace** (controller, factory, tag) | `MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore` |
| **Namespace** (connection, parameters) | `MgSoftDev.IndustrialController.Emerson.ASComm.SRTP` |
| **Namespace** (enums) | `MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers` |
| **Driver** | [ASComm IoT](https://www.automatedsolutions.com/) by Automated Solutions |
| **Protocol** | SRTP |
| **Targets** | net7.0, netstandard2.0 |

For Emerson (formerly GE) **PAC Systems** and **Series 90** controllers.

> **Requires ASComm IoT installed on the machine.** `AutomatedSolutions.ASCommStd.dll` is a
> commercial product and is not redistributed on NuGet, so this is the one provider that cannot be
> restored from a package feed alone. The project resolves it from
> `%ProgramFiles%\Automated Solutions\ASComm IoT 1.5 Developer` by default; override with
> `-p:ASCommDir="..."` if yours is installed elsewhere. For the same reason this package is built
> and published manually rather than by CI — see [RELEASING.md](../../RELEASING.md).

## Connection

```csharp
public SrtpControllerConnection(string displayName, string ipAddress,
                                CpuType cpu = CpuType.PAC_SYSTEMS)
public SrtpControllerConnection(string displayName, string ipAddress, CpuType cpu,
                                int timeout, int timeoutTransaction)
public SrtpControllerConnection(string displayName, string ipAddress, CpuType cpu,
                                int timeout, int timeoutTransaction, string path)
```

`Port` is fixed at 0.

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `Cpu` | `CpuType` | `PAC_SYSTEMS` | CPU family |
| `Timeout` | `int` | `3000` | Device timeout, milliseconds |
| `TimeoutTransaction` | `int` | `250` | Per-transaction timeout, milliseconds |
| `Path` | `string` | `"0"` | Route; combined with the IP as `"{ip},{path}"` |

**`CpuType`**: `PAC_SYSTEMS`, `SERIES_90`

> **Known bug:** the constructor never assigns the `TimeoutTransaction` *property*. The value you
> pass does reach the `Parameters` dictionary, but the property stays at 250 — and the property is
> what `SrtpController` reads when creating the ASComm device. Passing a different transaction
> timeout has no effect today.

Direct controller constructors:

```csharp
public SrtpController(SrtpControllerConnection controllerConnection, ControllerConfig config = null)
public SrtpController(string displayName, string ipAddress, ControllerConfig config = null)
public SrtpController(string displayName, string ipAddress, CpuType cpu, ControllerConfig config = null)
public SrtpController(string displayName, string ipAddress, CpuType cpu, int timeout, int timeoutTransaction, ControllerConfig config = null)
public SrtpController(string displayName, string ipAddress, CpuType cpu, int timeout, int timeoutTransaction, string path, ControllerConfig config = null)
```

## Tag parameters

```csharp
public SrtpTagParameters(string displayTagName, string displayTagType,
                         string tagName, DataType dataType)
public SrtpTagParameters(string displayTagName, string displayTagType,
                         string tagName, DataType dataType, int elements)
public SrtpTagParameters(string displayTagName, string displayTagType,
                         string tagName, DataType dataType, int elements, int stringLength)
```

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `TagName` | `string` | — | Address: `%R100`, `%M0001`, `%AI0001`, `%I0001` |
| `DataType` | `DataType` | — | Data type |
| `Elements` | `int` | `1` | Element count |
| `StringLength` | `int` | `80` | Reserved length for strings |

**`DataType`**: `Bool`, `Int16`, `UInt16`, `BCD16`, `Int32`, `UInt32`, `BCD32`, `Single`, `String`

### Addressing

| Prefix | Memory area |
|---|---|
| `%R` | Register memory (word) |
| `%M` | Internal discrete |
| `%I` | Discrete input |
| `%Q` | Discrete output |
| `%AI` | Analog input |
| `%AQ` | Analog output |

## Choosing T

| `DataType` | `CreateTag<T>` |
|---|---|
| `Bool` | `bool` |
| `Int16` | `short` |
| `UInt16` | `ushort` |
| `Int32` | `int` |
| `UInt32` | `uint` |
| `Single` | `float` |
| `String` | `string` |

## Example

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore;

var factory = new SrtpControllerFactory();

Controller plc = factory.New(new SrtpControllerConnection(
    "Emerson1", "192.168.1.50", CpuType.PAC_SYSTEMS)).Throw();

plc.Connect(persist: true);

Tag<short> counter = plc.CreateTag<short>(
    new SrtpTagParameters("%R100", "Int16", "%R100", DataType.Int16)).Throw();
counter.Read();

Tag<float> temperature = plc.CreateTag<float>(
    new SrtpTagParameters("%R200", "Single", "%R200", DataType.Single)).Throw();

Tag<bool> running = plc.CreateTag<bool>(
    new SrtpTagParameters("%M0001", "Bool", "%M0001", DataType.Bool)).Throw();
```

## JSON

```json
{
  "DisplayName": "Emerson1",
  "IpAddress": "192.168.1.50",
  "Port": 0,
  "Parameters": { "Cpu": "PAC_SYSTEMS", "Timeout": 3000, "TimeoutTransaction": 250, "Path": "0" }
}
```

```json
{
  "DisplayTagName": "%R100",
  "DisplayTagType": "Int16",
  "Parameters": { "TagName": "%R100", "DataType": "Int16", "Elements": 1, "StringLength": 80 }
}
```

## Quirks

- **`Connect()` and `Disconnect()` do nothing.** ASComm opens the link on demand, so there is no
  session to establish. `IsConnected` is determined by reading `%R1` — which means a PLC without an
  `%R1` register reports as disconnected even when it is reachable.
- **Bools travel as Int16.** The provider maps `DataType.Bool` to `Int16` on the underlying ASComm
  item. This is transparent from the outside — `CreateTag<bool>` still gives you a `bool`.
- **Errors come from ASComm.** `DeviceException`, `ChannelException` and `ItemException` are caught
  and surfaced through `ErrorCode` / `ErrorDescription`.
