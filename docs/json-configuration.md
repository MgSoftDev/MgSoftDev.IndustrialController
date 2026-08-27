# Configuration from JSON

On a real line, the PLC map is not source code. Which controller a station talks to, which register
holds the part counter, how long the timeout is — all of that changes with the plant, and it changes
without a redeploy.

Both `ControllerConnection` and `TagParameters` are designed for this: they serialize to JSON, get
stored in a database, and deserialize back to the **base types**. The provider reads whatever it
needs out of the `Parameters` dictionary, so the application never mentions a vendor class.

## The shape

`ControllerConnection` — three fixed fields plus the vendor dictionary:

```json
{
  "DisplayName": "Plc1",
  "IpAddress": "192.168.0.10",
  "Port": 102,
  "Parameters": { "Cpu": "S71500", "Rack": 0, "Slot": 1 }
}
```

`TagParameters` — two labels plus the vendor dictionary:

```json
{
  "DisplayTagName": "PartCounter",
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

Two rules:

- **Enums are stored by name** — `"S71500"`, `"DataBlock"`, `"ab_eip"` — never by numeric value.
- **Keys are the provider's property names, and they are case-sensitive.** Miss one and the factory
  fails with `TagParameters must contain a parameter with key X`. Each
  [provider page](providers/README.md) lists the exact set.

Note that `ConnectionString` and `ParameterString` are `[JsonIgnore]` — they are derived, not stored.

## Generating the JSON

Build the strongly-typed provider object and serialize it. The vendor properties are `[JsonIgnore]`,
so only the base fields come out — but the constructor has already populated `Parameters`, so
nothing is lost:

```csharp
using MgSoftDev.IndustrialController.Siemens.S7_Plc;
using Newtonsoft.Json;

var conn = new S7ControllerConnection("Plc1", CpuType.S71500, "192.168.0.10", rack: 0, slot: 1);
string json = JsonConvert.SerializeObject(conn);   // the JSON above
```

This is the practical way to build a configuration UI: let an admin fill in a vendor-specific form,
construct the typed object, serialize, store the string.

## Consuming it

Deserialize to the **base** types and hand them to the factory:

```csharp
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

var plcConfig = JsonConvert.DeserializeObject<ControllerConnection>(row.PlcConfig);
var tagConfig = JsonConvert.DeserializeObject<TagParameters>(row.TagConfig);

Controller plc = factory.New(plcConfig).Throw();
plc.Connect(persist: true);

Tag<int> tag = plc.CreateTag<int>(tagConfig).Throw();
```

The factory validates the dictionary and reconstructs the provider's own parameter object
internally. Your code never names `S7ControllerConnection`.

## A service that wires it together

A realistic shape: tags are described in the database, resolved at startup, and refreshed by one
background loop.

```csharp
public class PlcService : BindableBase, IPlcService
{
    private readonly ControllerFactory   _controllerFactory;
    private readonly IMainContextFactory _contextFactory;

    public PlcService(ControllerFactory controllerFactory, IMainContextFactory contextFactory)
    {
        _controllerFactory = controllerFactory;
        _contextFactory    = contextFactory;
    }

    public Controller? MainPlc     { get; private set; }
    public Tag<int>?   TagCounter  { get; private set; }
    public Tag<bool>?  TagAlive    { get; private set; }
    public List<ITag>  TagsList    { get; } = new();

    public Task<Returning> Ini() => Returning.TryTask(() =>
    {
        TagCounter = CreateTag<int>(settings.CounterTagId);
        TagAlive   = CreateTag<bool>(settings.AliveTagId);

        TagsList.AddRange(new ITag[] { TagCounter, TagAlive });

        Loop();
    }, true, "Failed to initialise PLC tags");

    private Tag<T> CreateTag<T>(Guid tagId)
    {
        using var db  = _contextFactory.CreateDbContext();
        var       row = db.Tags.First(x => x.Pk == tagId);

        var plcConfig = JsonConvert.DeserializeObject<ControllerConnection>(row.PlcConfig);
        var tagConfig = JsonConvert.DeserializeObject<TagParameters>(row.TagConfig);

        Controller plc = _controllerFactory.New(plcConfig).Throw();
        plc.Connect(persist: true);

        MainPlc ??= plc;

        return plc.CreateTag<T>(tagConfig).Throw();
    }

    private Task Loop() => Task.Factory.StartNew(() =>
    {
        while (true)
        {
            if (MainPlc?.IsConnected == true)
            {
                TagCounter?.Read();
                TagAlive?.Write(true);      // watchdog the PLC can watch
            }

            Thread.Sleep(1000);
        }
    }, TaskCreationOptions.LongRunning);
}
```

Points worth copying:

- **`ControllerFactory` is injected as the base type.** Swapping vendors is a DI registration change.
- **`plc.Connect(persist: true)` is called per tag and that is fine** — the factory caches by
  `ConnectionString`, so ten tags on the same PLC share one controller and one reconnect loop, and
  `Connect` on an already-connected controller returns `Unfinished("001")`.
- **One loop refreshes everything.** Because `Tag<T>` raises `PropertyChanged`, the UI needs no
  further plumbing — see [Monitoring UI](monitoring-ui.md).
- **`IsConnected` is checked before doing work**, so a dropped PLC costs a comparison rather than a
  round of timeouts.

## Storing it

A minimal schema:

| Column | Type | Holds |
|---|---|---|
| `Pk` | `uniqueidentifier` | Tag id, referenced by the application |
| `Name` | `nvarchar` | Human label |
| `PlcConfig` | `nvarchar(max)` | Serialized `ControllerConnection` |
| `TagConfig` | `nvarchar(max)` | Serialized `TagParameters` |

Keeping `PlcConfig` on every tag row is redundant but keeps reads to a single query; normalizing the
controller into its own table works equally well since the factory deduplicates by
`ConnectionString` either way.

## Caveat: arrays on LibPlcTag

The JSON path currently fails for **array tags on the LibPlcTag provider**. Rebuilding
`ArrayDimensions` from the dictionary goes through `Convert.ChangeType(value, typeof(int[]))`, which
throws `InvalidCastException` for any non-null value. Scalar tags are unaffected; for arrays,
construct `LibPlcTagParameters` in code.
