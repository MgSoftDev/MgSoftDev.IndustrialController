# Allen Bradley and Omron — libplctag

| | |
|---|---|
| **Package** | `MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNetCore` |
| **Factory** | `LibPlcControllerFactory` |
| **Namespace** (controller, factory, tag) | `IndustrialController.AllenBradley.LibPlcTagNetCore` |
| **Namespace** (connection, parameters) | `MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet` |
| **Namespace** (enums) | `MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums` |
| **Driver** | [libplctag](https://github.com/libplctag/libplctag.NET) |
| **Protocol / port** | EtherNet/IP / 44818 |
| **Targets** | net7.0, netstandard2.0 |

**This is the recommended provider for Allen Bradley on .NET 7+**, and the only one that speaks to
Omron. No commercial license, and the native library ships inside the NuGet package.

> ⚠️ The runtime namespace of this package is `IndustrialController.AllenBradley.LibPlcTagNetCore` —
> **without** the `MgSoftDev.` prefix, unlike every other provider. The package ID does have the
> prefix. This is a historical inconsistency; watch out when writing `using` directives.

## Supported PLCs

`ControlLogix`, `CompactLogix`, `PLC-5`, `SLC 500`, `Micro800`, `MicroLogix`, and **Omron NJ/NX**.

## Connection

```csharp
public LibPlcControllerConnection(string displayName, string ip, PlcType plcType,
                                  Protocol protocol, string path = "1,0", int port = 44818)

// shortcut: ControlLogix over ab_eip, path "1,0", port 44818
public LibPlcControllerConnection(string displayName, string ip,
                                  PlcType plcType = PlcType.ControlLogix)
```

`Parameters` keys:

| Key | Type | Notes |
|---|---|---|
| `PlcType` | `PlcType` | PLC family |
| `Protocol` | `Protocol` | Transport |
| `Path` | `string` | CIP route to the CPU |

**`PlcType`**: `ControlLogix`, `Plc5`, `Slc500`, `LogixPccc`, `Micro800`, `MicroLogix`, `Omron`

**`Protocol`**: `ab_eip`, `modbus_tcp`

### About `Path`

The CIP path tells the driver how to reach the CPU once it is talking to the Ethernet module.

| Setup | Typical path |
|---|---|
| ControlLogix, CPU in slot 0 | `"1,0"` |
| ControlLogix, CPU in slot 2 | `"1,2"` |
| CompactLogix (built-in Ethernet) | `"1,0"` |
| Micro800, MicroLogix, Omron NJ/NX | `"1,0"` or empty, depending on topology |

The `1` is the backplane port; the second number is the slot holding the CPU. A wrong path shows up
as a connection timeout, not as a routing error.

## Tag parameters

```csharp
public LibPlcTagParameters(string displayTagName, string displayTagType,
                           string tagName, TagType tagType)

public LibPlcTagParameters(string displayTagName, string displayTagType,
                           string tagName, TagType tagType, int[] arrayDimensions)

public LibPlcTagParameters(string displayTagName, string displayTagType,
                           string tagName, TagType tagType, int[] arrayDimensions,
                           TimeSpan timeout, bool? allowPacking = null,
                           bool? useConnectedMessaging = null)
```

`Parameters` keys:

| Key | Type | Default | Notes |
|---|---|---|---|
| `TagName` | `string` | — | Symbolic name in the PLC. Dotted paths work: `St30_Parttracking.Rework` |
| `TagType` | `TagType` | — | Data type |
| `ArrayDimensions` | `int[]` / `null` | `null` | Dimensions when the tag is an array; `null` for scalars |
| `Timeout` | `TimeSpan` | 10 s | Per-operation timeout |
| `AllowPacking` | `bool?` | `null` | Request packing; `null` uses the driver default |
| `UseConnectedMessaging` | `bool?` | `null` | CIP connected messaging; `null` uses the driver default |

**`TagType`**: `BOOL`, `SINT`, `INT`, `DINT`, `LINT`, `REAL`, `LREAL`, `STRING`, `Timer`, `Udt`

## Choosing T

| `TagType` | `CreateTag<T>` |
|---|---|
| `BOOL` | `bool` |
| `SINT` | `sbyte` |
| `INT` | `short` |
| `DINT` | `int` |
| `LINT` | `long` |
| `REAL` | `float` |
| `LREAL` | `float` — see below |
| `STRING` | `string` |

> `LREAL` is mapped internally to libplctag's `RealPlcMapper`, which is 32-bit. Despite the name,
> use `float`, not `double`.

Arrays use the array type: `CreateTag<int[]>` with `ArrayDimensions = new[] { 10 }`.

## Example

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using IndustrialController.AllenBradley.LibPlcTagNetCore;   // note: no MgSoftDev prefix

var factory = new LibPlcControllerFactory();

// Allen Bradley ControlLogix
Controller ab = factory.New(new LibPlcControllerConnection(
    "AB1", "192.168.1.10", PlcType.ControlLogix, Protocol.ab_eip, path: "1,0")).Throw();

ab.Connect(persist: true);

Tag<bool> rework = ab.CreateTag<bool>(new LibPlcTagParameters(
    "Rework", "BOOL", "St30_Parttracking.Rework", TagType.BOOL)).Throw();

// Omron NJ/NX
Controller omron = factory.New(new LibPlcControllerConnection(
    "Omron1", "192.168.250.1", PlcType.Omron, Protocol.ab_eip, path: "1,0")).Throw();

omron.Connect(persist: true);

Tag<string> rfid = omron.CreateTag<string>(new LibPlcTagParameters(
    "Rfid_Input", "STRING", "Rfid_Input", TagType.STRING)).Throw();
```

## JSON

ControlLogix:

```json
{
  "DisplayName": "AB1",
  "IpAddress": "192.168.1.10",
  "Port": 44818,
  "Parameters": { "PlcType": "ControlLogix", "Protocol": "ab_eip", "Path": "1,0" }
}
```

```json
{
  "DisplayTagName": "Rework",
  "DisplayTagType": "BOOL",
  "Parameters": {
    "TagName": "St30_Parttracking.Rework",
    "TagType": "BOOL",
    "ArrayDimensions": null,
    "Timeout": "00:00:10",
    "AllowPacking": null,
    "UseConnectedMessaging": null
  }
}
```

Omron differs only in `PlcType` and the address:

```json
{
  "DisplayName": "Omron1",
  "IpAddress": "192.168.250.1",
  "Port": 44818,
  "Parameters": { "PlcType": "Omron", "Protocol": "ab_eip", "Path": "1,0" }
}
```

## Quirks

- **Strings are sized per PLC family.** The provider picks the right layout automatically:
  ControlLogix uses 88-byte elements with a 4-byte length prefix; PLC-5, SLC 500, LogixPccc and
  MicroLogix use 84 bytes with a 2-byte prefix; Micro800 uses 256. Omron gets its own mapper
  (255-byte elements, 2-byte header, even padding). You do not configure this — but it explains why
  a string read against the wrong `PlcType` comes back mangled instead of failing.
- **Connect is a probe, not a session.** `InternalConnect()` reads a dummy tag named `T_E_S_T_A_G`
  to decide whether the PLC is reachable; a timeout is reported as `"Error to connect"`.
  `InternalDisconnect()` does nothing, because libplctag holds no persistent session.
- **Arrays configured from JSON currently fail.** When `TagParameters` is deserialized to the base
  type (the [JSON configuration](../json-configuration.md) path), the provider rebuilds
  `ArrayDimensions` with `Convert.ChangeType(value, typeof(int[]))`, which throws
  `InvalidCastException` for any non-null value. Build `LibPlcTagParameters` directly in code when
  you need arrays.
