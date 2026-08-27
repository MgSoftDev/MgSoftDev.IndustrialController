# Providers

Six providers, one API. Everything after `Connect()` is identical across all of them — what differs
is the connection parameters and how you address a tag.

| Provider | Factory | Package to install | Port | Target framework | License |
|---|---|---|---|---|---|
| [Siemens S7](siemens-s7.md) | `S7ControllerFactory` | `…Siemens.S7_PlcCore` | 102 | net7.0, netstandard2.0 | free |
| [Allen Bradley / Omron](allen-bradley-libplctag.md) | `LibPlcControllerFactory` | `…AllenBradley.LibPlcTagNetCore` | 44818 | net7.0, netstandard2.0 | free |
| [AB Ingear Logix](allen-bradley-ingear-logix.md) | `LogixControllerFactory` | `…AllenBradley.Ingear.LogixCore` | — | **net4.8 only** | INGEAR |
| [AB Ingear ABLink](allen-bradley-ingear-ablink.md) | `ABLinkControllerFactory` | `…AllenBradley.Ingear.ABLinkCore` | — | **net4.8 only** | INGEAR |
| [Emerson SRTP](emerson-srtp.md) | `SrtpControllerFactory` | `…Emerson.ASComm.SRTPCore` | — | net7.0, netstandard2.0 | ASComm IoT |
| [Simulator](simulator.md) | `SimulatorControllerFactory` | `…Simulator` | 1588 | net7.0, netstandard2.0 | free |

All package IDs are prefixed with `MgSoftDev.IndustrialController.`

## Which one should I use?

- **Siemens S7-300/400/1200/1500, LOGO!** → [Siemens S7](siemens-s7.md). Only option, and a good one.
- **Allen Bradley ControlLogix / CompactLogix / Micro800, or Omron NJ/NX** →
  [LibPlcTag](allen-bradley-libplctag.md). It is the recommended provider on .NET 7+: cross-platform,
  no commercial license, and the only one that covers Omron.
- **Allen Bradley on .NET Framework, with an INGEAR license you already own** →
  [Ingear Logix](allen-bradley-ingear-logix.md).
- **Legacy PLC-5, SLC 500, MicroLogix** → [Ingear ABLink](allen-bradley-ingear-ablink.md), or
  LibPlcTag with `PlcType.Plc5` / `Slc500` / `MicroLogix` if you would rather avoid the license.
- **Emerson PAC Systems / Series 90** → [Emerson SRTP](emerson-srtp.md).
- **No hardware, or automated tests** → [Simulator](simulator.md).

## The two-package layout

Every provider ships as two packages:

- **Base** (`S7_Plc`, `Logix`, `ABLink`, `LibPlcTagNet`, `SRTP`) — just the connection and tag
  parameter classes plus enums. No vendor driver, no native dependency.
- **Core** (`S7_PlcCore`, `LogixCore`, …) — the actual controller and tag implementation, which
  references the vendor driver.

**Install the `*Core` package.** It pulls in its base package automatically. The base package exists
on its own so a configuration UI, or a service that only builds and stores connection JSON, can
reference the parameter types without dragging in the driver — useful when that code has to run on a
platform the driver does not support.

## Reading a provider page

Each page documents:

- the constructors of `XxxControllerConnection` and `XxxTagParameters` with their real signatures;
- the **`Parameters` dictionary keys**, which is what you must get right when configuring from JSON;
- every enum and its values;
- a C# example and the equivalent JSON.

Two conventions hold everywhere:

- Enum values serialize **by name** (`"S71500"`, `"DataBlock"`, `"ab_eip"`).
- Dictionary keys are exactly the provider's property names and are **case-sensitive**. A typo
  surfaces as `TagParameters must contain a parameter with key X`.

See [JSON configuration](../json-configuration.md) for the storage side of this.
