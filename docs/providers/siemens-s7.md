# Siemens S7

| | |
|---|---|
| **Package** | `MgSoftDev.IndustrialController.Siemens.S7_PlcCore` |
| **Factory** | `S7ControllerFactory` |
| **Namespace** (controller, factory, tag) | `MgSoftDev.IndustrialController.Siemens.S7_PlcCore` |
| **Namespace** (connection, parameters, enums) | `MgSoftDev.IndustrialController.Siemens.S7_Plc` |
| **Driver** | [S7.Net Plus](https://github.com/S7NetPlus/s7netplus) |
| **Protocol / port** | ISO-on-TCP / 102 |
| **Targets** | net7.0, netstandard2.0 |

Covers S7-200, S7-300, S7-400, S7-1200, S7-1500 and LOGO! 0BA8.

## Connection

```csharp
public S7ControllerConnection(string displayName, CpuType cpu, string ip,
                              short rack, short slot, int port = 102)
```

`Parameters` keys:

| Key | Type | Notes |
|---|---|---|
| `Cpu` | `CpuType` | CPU family |
| `Rack` | `short` | Usually 0 |
| `Slot` | `short` | S7-300/400 typically 2; S7-1200/1500 typically 1 |

**`CpuType`**: `S7200`, `Logo0BA8`, `S7300`, `S7400`, `S71200`, `S71500`

Getting rack/slot wrong is the most common cause of a connection that times out with no useful
error. If you are unsure, check the hardware configuration in TIA Portal / Step 7.

The controller also has direct constructors if you are not going through a factory:

```csharp
public S7Controller(string displayName, CpuType cpu, string ip, short rack, short slot,
                    int port = 102, ControllerConfig config = null)
public S7Controller(S7ControllerConnection s7ControllerConnection, ControllerConfig config = null)
```

## Tag parameters

```csharp
public S7TagParameters(string displayTagName, string displayTagType, DataType dataType,
                       int db, VarType varType, int startByteAdr,
                       byte bitAdr = 0, int varCount = 1)

// or let it parse a classic S7 address: "DB17.DBW2", "MW10", "I0.1", "T5", "C2"
public S7TagParameters(string displayTagName, string displayTagType, string address)
```

`Parameters` keys:

| Key | Type | Notes |
|---|---|---|
| `DataType` | `DataType` | Memory area |
| `Db` | `int` | Data block number; 0 when the area is not `DataBlock` |
| `StartByteAdr` | `int` | Start byte |
| `VarType` | `VarType` | S7 variable type |
| `VarCount` | `int` | Element count. **For strings, see below** |
| `BitAdr` | `byte` | Bit 0–7, only meaningful for `VarType.Bit` |

**`DataType`**: `Input`, `Output`, `Memory`, `DataBlock`, `Timer`, `Counter`

**`VarType`**: `Bit`, `Byte`, `Word`, `DWord`, `Int`, `DInt`, `Real`, `LReal`, `String`, `S7String`,
`S7WString`, `Timer`, `Counter`, `DateTime`, `DateTimeLong`

Note that `S7TagParameters` rewrites `DisplayTagName` as
`"{name}  [{DataType} {Db}.{StartByteAdr}.{BitAdr}]"`, so the label you see in a grid carries the
address.

## Choosing T

| `VarType` | `CreateTag<T>` |
|---|---|
| `Bit` | `bool` |
| `Byte` | `byte` |
| `Word` | `ushort` |
| `DWord` | `uint` |
| `Int` | `short` |
| `DInt` | `int` |
| `Real` | `float` |
| `LReal` | `double` |
| `String`, `S7String`, `S7WString` | `string` |

## Strings

S7 has three incompatible string representations, and picking the wrong one gives you garbage rather
than an error. Match what the tag is declared as in the PLC:

| `VarType` | PLC declaration |
|---|---|
| `String` | C-style char array |
| `S7String` | Siemens `STRING` |
| `S7WString` | Siemens `WSTRING` (Unicode) |

**`VarCount` must be the declared string length plus 2.** A Siemens `STRING[80]` occupies 82 bytes:
two header bytes (maximum length, current length) followed by the characters. The provider reads the
length byte at `StartByteAdr + 1` and slices the payload accordingly, so a `VarCount` that is off by
two produces truncated or padded reads.

```csharp
// PLC: DB20.DBB0 declared as STRING[80]
var tag = new S7TagParameters("Message", "String", DataType.DataBlock, db: 20,
                              VarType.S7String, startByteAdr: 0, bitAdr: 0, varCount: 82);
```

## Example

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

var factory = new S7ControllerFactory();

Controller plc = factory.New(
    new S7ControllerConnection("Plc1", CpuType.S71500, "192.168.0.10", rack: 0, slot: 1)).Throw();

plc.Connect(persist: true);

Tag<short> counter = plc.CreateTag<short>(
    new S7TagParameters("Counter", "Int", DataType.DataBlock, db: 17, VarType.Int, startByteAdr: 2)).Throw();

counter.Read();

// a bit in the same data block
Tag<bool> ready = plc.CreateTag<bool>(
    new S7TagParameters("Ready", "Bit", DataType.DataBlock, db: 17,
                        VarType.Bit, startByteAdr: 0, bitAdr: 3)).Throw();

// or address it the classic way
Tag<bool> alsoReady = plc.CreateTag<bool>(new S7TagParameters("Ready", "Bit", "DB17.DBX0.3")).Throw();
```

## JSON

```json
{
  "DisplayName": "Plc1",
  "IpAddress": "192.168.0.10",
  "Port": 102,
  "Parameters": { "Cpu": "S71500", "Rack": 0, "Slot": 1 }
}
```

```json
{
  "DisplayTagName": "Counter",
  "DisplayTagType": "Int",
  "Parameters": {
    "DataType": "DataBlock",
    "Db": 17,
    "StartByteAdr": 2,
    "VarType": "Int",
    "VarCount": 1,
    "BitAdr": 0
  }
}
```

## Quirks

- **Connection check.** S7.Net Plus offers no way to ask whether the link is alive, so
  `InternalIsConnected()` probes by reading `DB1.DBX0.0` inside a try/catch. If your PLC has no DB1,
  the check still works — the read fails and is swallowed — but it does put a read on the wire on
  every persistence scan.
- **Optimized block access.** S7-1200/1500 data blocks default to *optimized* access, which has no
  fixed byte addresses. To address by `Db`/`StartByteAdr` you must uncheck "Optimized block access"
  on the DB in TIA Portal.
- **PUT/GET.** S7-1200/1500 also block external access by default. Enable "Permit access with
  PUT/GET communication" in the CPU protection settings.
