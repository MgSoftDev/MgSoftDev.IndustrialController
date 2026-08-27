# CLAUDE.md - MgSoftDev.IndustrialController

## Project Overview

**MgSoftDev.IndustrialController** es un framework .NET que proporciona una abstraccion unificada para comunicarse con diferentes PLCs industriales (Siemens S7, Allen Bradley, Emerson PAC Systems) y un simulador para testing.

## Tech Stack

- **.NET SDK**: 10.0 (rollForward: latestMajor)
- **Language**: C# 11
- **Target Frameworks**: net7.0, netstandard2.0, net4.8 (AllenBradley)
- **Key Dependencies**:
  - `MgSoftDev.Returning` (1.2.0) - Result/Error handling pattern
  - `Newtonsoft.Json` (13.0.3+) - JSON serialization
  - `S7netplus` (0.20.0) - Siemens S7 communication
  - `JKang.IpcServiceFramework` (3.2.0) - IPC for Simulator
  - `NUnit` (4.2.2) - Testing framework

## Project Structure

```
MgSoftDev.IndustrialController/
├── Core/                           # Framework core (Controller, Tag, Factory base classes)
│   ├── Controller.cs               # Abstract base controller
│   ├── ControllerFactory.cs        # Factory pattern with caching
│   ├── Tag.cs                      # Generic tag base class
│   ├── TagParameters.cs            # Tag configuration
│   └── Helpers/                    # BindableBase, Extensions
├── Providers/
│   ├── Siemens/S7_Plc[Core]/       # Siemens S7 provider
│   ├── AllenBradley/               # AB providers (Ingear, LibPlcTag)
│   ├── Emerson/SRTP[Core]/         # Emerson PAC Systems via ASComm
│   └── Simulator/                  # Virtual PLC for testing
└── SimulatorTest/                  # NUnit tests
```

### Provider Two-Layer Pattern

Each provider has two projects:
1. **Base** (e.g., `S7_Plc`): DTOs, enums, connection/tag parameters (no Core dependency)
2. **Core** (e.g., `S7_PlcCore`): Controller and Tag implementations (depends on Core)

## Architecture Patterns

### Template Method (Primary)
- `Controller` defines abstract methods: `InternalConnect()`, `InternalDisconnect()`, `InternalCreateTag<T>()`
- Concrete controllers (S7Controller, SimulatorController) implement specifics

### Factory with Caching
- `ControllerFactory.New(ControllerConnection)` creates/caches controllers
- Cache key: `ConnectionString`

### Returning Pattern (Error Handling)
```csharp
var result = Returning.Try(() => /* code */);
if (result.Ok) { /* success */ }
else { /* error: result.Message */ }
```

## Code Conventions

### Naming
- **Classes/Methods/Properties**: PascalCase
- **Private fields**: `_camelCase` with underscore prefix
- **Abstract methods**: `Internal` prefix (e.g., `InternalConnect()`)
- **Enums**: PascalCase values

### Provider File Structure
```
ProviderXXX/
├── XXXController.cs
├── XXXControllerFactory.cs
├── XXXControllerConnection.cs
├── XXXTagParameters.cs
├── XXXTag.cs
└── Helpers/
    ├── CpuType.cs
    └── DataType.cs
```

### Thread Safety
- Use `lock (_Lock)` for critical sections
- Avoid async in native operations (use `.Wait()`)

## Build Commands

```bash
# Build solution (Windows only: net4.8 providers + WPF simulator server)
dotnet build MgSoftDev.IndustrialController.sln

# Run tests (hardware-dependent tests are [Explicit] and skipped)
dotnet test SimulatorTest/SimulatorTest.csproj

# Pack a package locally (packing is explicit, not a side effect of build)
dotnet pack Core/Core.csproj -c Release -p:Version=1.2.1 -o packages
```

`SRTPCore` needs ASComm IoT installed locally; override its location with
`-p:ASCommDir="C:\path\to\ASComm IoT"`. It is the one project CI cannot build.

## Key Classes

| Class | Purpose |
|-------|---------|
| `Controller` | Abstract base for all PLC controllers |
| `ControllerFactory<T>` | Creates/caches controller instances |
| `Tag<T>` | Generic tag for reading/writing PLC values |
| `ControllerConnection` | Connection configuration base |
| `TagParameters` | Tag addressing/configuration |

## Connection Flow

1. `ControllerFactory.New(connection)` - Create controller
2. `controller.Connect(persist: true)` - Connect with auto-reconnect
3. `controller.CreateTag<T>(parameters)` - Create tag
4. `tag.Read()` / `tag.Write(value)` - Read/Write operations

## Supported Providers

| Provider | Protocol | Port | Library |
|----------|----------|------|---------|
| S7_PlcCore | ISO/TCP | 102 | S7.Net Plus |
| LogixCore | EtherNet/IP | 44818 | MGSoftLogixV7 |
| SRTPCore | SRTP | - | ASComm (GAC) |
| Simulator | TCP/IPC | 1588 | JKang.IpcServiceFramework |

## Testing

- **Framework**: NUnit 4.2.2, targeting net10.0
- **Location**: `SimulatorTest/UnitTest1.cs`
- **Coverage**: Coverlet collector integrated
- Tests that need a PLC or the Simulator server are marked `[Explicit]` so CI skips them

## Versioning

- **Single version for all packages**, defined once in `Directory.Build.props`
- The release workflow overrides it with `-p:Version=` derived from the git tag
- `AssemblyVersion` / `FileVersion` are not set — the SDK derives them from `Version`
- Projects reference each other with `ProjectReference`, so a `.nupkg`'s internal dependencies
  carry the same version
- **Format**: Semantic versioning (Major.Minor.Patch); tags are `vX.Y.Z`
- Packing is explicit (`dotnet pack`), not `GeneratePackageOnBuild`

## Release

Pushing a tag `vX.Y.Z` publishes 11 of the 12 packages to nuget.org via Trusted Publishing (OIDC,
no stored API keys). The Emerson `SRTPCore` package is published manually because ASComm IoT is not
available on CI runners. See [RELEASING.md](RELEASING.md).

## Documentation

Public docs live in `README.md` and `docs/` (English). When changing public API or provider
parameters, update the matching page under `docs/providers/`.

## Important Notes

- Always check `Controller.IsConnected` before tag operations
- Use `persist: true` in `Connect()` for auto-reconnection
- Tags support history tracking via `TagHistoryChanges`
- Enum conversion between libraries: `enum.ConvertByName<TTarget>()`
- S7 strings require special handling (S7String vs String types)
