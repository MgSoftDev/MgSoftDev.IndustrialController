# Core concepts

Six types carry the whole library. Learn these and every provider works the same way.

| Type | Role |
|---|---|
| `ControllerFactory` | Creates and caches controllers. Abstract — you use a provider's implementation. |
| `ControllerConnection` | Where the PLC is and how to reach it. Serializable. |
| `Controller` | One PLC. Connects, creates tags, exposes state and events. |
| `TagParameters` | Which value inside the PLC. Serializable. |
| `Tag<T>` / `ITag` | One typed value. Reads, writes, tracks history. |
| `ControllerConfig` | Factory options: caching and log queue sizes. |

The rule that keeps applications portable: **write your code against these base types**. The
provider-specific classes (`S7ControllerConnection`, `S7TagParameters`, …) exist only to *build*
configuration. Once built, everything downstream sees the base types.

## ControllerFactory

```csharp
public ControllerFactory(ControllerConfig config = null)

public ControllerConfig          ControllerConfig { get; }
public Returning<Controller>     New(ControllerConnection connectionParameters)
public IReadOnlyList<Controller> GetControllers()
```

`New` caches by `connectionParameters.ConnectionString`, so two calls with the same connection
return the *same* `Controller` instance. This is deliberate: one PLC should have one connection and
one reconnect loop, no matter how many parts of the application ask for it.

`GetControllers()` returns everything currently cached — the natural source for a "list of PLCs"
screen.

### Dependency injection

Register **one** implementation, inject the **base** type. This is the line — the only line — that
changes when you switch PLC brands:

```csharp
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Siemens.S7_PlcCore;

services.AddSingleton<ControllerFactory>(_ =>
    new S7ControllerFactory(new ControllerConfig
    {
        CacheEnable    = true,
        TagCacheEnable = true,
    }));
```

Every provider has its own factory: `S7ControllerFactory`, `LibPlcControllerFactory`,
`LogixControllerFactory`, `ABLinkControllerFactory`, `SrtpControllerFactory`,
`SimulatorControllerFactory`.

## ControllerConnection

```csharp
public ControllerConnection(string displayName, string ipAddress, int port,
                            Dictionary<string, object> parameters = null)

public string                     DisplayName { get; }
public string                     IpAddress   { get; }
public int                        Port        { get; }
public Dictionary<string, object> Parameters  { get; }

[JsonIgnore] public string ConnectionString { get; }   // "IpAddress:...|Port:...|Key:Value|..."
```

Three fixed fields plus a `Parameters` dictionary holding whatever the vendor needs — CPU family,
rack, slot, timeouts, CIP path. Each provider's connection class fills that dictionary in its
constructor and exposes the values as typed properties.

`ConnectionString` is the cache key and the PLC's identity. It is built from the fixed fields plus
the parameters sorted alphabetically, so it stays stable regardless of insertion order.

## Controller

### Connecting

```csharp
public Returning Connect(bool persist = true,
                         int connectionPersistScanTimeInSeconds = 5,
                         bool forceConnect = false)
public Task<Returning> ConnectAsync(bool persist = true)
public Returning       Disconnect()
public Task<Returning> DisconnectAsync()
```

`persist: true` starts a long-running background task that checks the link every
`connectionPersistScanTimeInSeconds` and reconnects when it drops. **Use it in production.** Without
it, one network blip leaves you disconnected forever.

`Connect` returning `Returning.Unfinished` is not a failure:

| Code | Meaning |
|---|---|
| `"001"` | Already connected — nothing to do |
| `"002"` | Not connected, but persistence is active and retrying |

### State

All of these raise `PropertyChanged`, so they bind directly in WPF:

| Property | Meaning |
|---|---|
| `IsConnected` | Live link to the PLC. **Check this before operating in a loop.** |
| `ControllerConnection` | The connection this controller was built from |
| `IsConnectionPersisted` | The reconnect loop is running |
| `ConnectionDate` / `DisconnectDate` | Timestamps of the last state change |
| `EventLogs` | `List<EventLogDto>` — rolling log of what happened |
| `MaxEventLogQueue` | How many entries to keep (default 100) |

Plus the events `ConnectEvent` and `DisconnectEvent`.

### Creating tags

```csharp
public Returning<Tag<T>>   CreateTag<T>(TagParameters parameters = null)
public Returning<bool>     IsTagExist<T>(TagParameters parameters = null)
public IReadOnlyList<ITag> GetTags()
```

> **`GetTags()` returns only *cached* tags.** With `ControllerConfig.TagCacheEnable = false` — the
> default — every `CreateTag` hands back a fresh instance and `GetTags()` comes back empty. If you
> are building a monitoring screen, turn tag caching on.

## Tag&lt;T&gt; and ITag

```csharp
public Returning        Read()
public Task<Returning>  ReadAsync(CancellationToken token = default)
public Returning        Write(T value)
public Returning        Write(object value)         // Convert.ChangeType to T
public Task<Returning>  WriteAsync(T value, CancellationToken token = default)
public Returning<bool>  ReadTo(Func<T, bool> expectedCondition, TimeSpan timeout)
public Returning        UpdateStatus()              // refreshes Exists / ErrorCode / ErrorDescription
```

`ReadTo` is the polling primitive: it keeps reading until the predicate holds or the timeout expires.
Useful for handshakes — "wait until the PLC sets the ready bit".

```csharp
var ready = tag.ReadTo(v => v == 1, TimeSpan.FromSeconds(10));
if (!ready.Value) { /* timed out */ }
```

### Observable properties

| Property | Type | Meaning |
|---|---|---|
| `Value` | `T` | Last value read or written |
| `ValueObject` | `object` | Same, untyped — for generic grids |
| `Exists` | `bool` | The tag exists in the PLC (refreshed by `UpdateStatus`) |
| `ErrorCode` / `ErrorDescription` | `string` | Detail of the last failure |
| `TagHistoryChanges` | `List<TagHistoryChangeDto>` | Value changes with timestamp and Read/Write |
| `EventLogs` | `List<EventLogDto>` | Per-tag event log |
| `Parameters` | `TagParameters` | What it was created with |

Event `ValueChangeEvent` fires on change, carrying `ValueChangeType.Read` or `.Write`.

> **Known quirk:** the change check is `!oldValue?.Equals(Value) == true`, which evaluates to `false`
> when the previous value was `null`. The *first* read of a reference-typed tag therefore does not
> raise `ValueChangeEvent` and is not recorded in the history. Subsequent changes behave normally.

### Tag&lt;T&gt; versus ITag

Prefer **`Tag<T>`** whenever the type is known — typed `Value`, type-safe `Write`.

Reach for **`ITag`** when you need a collection of tags of *different* types. `ITag` is the untyped
face of the same object: `ValueObject` to read, `Write(object)` to write.

```csharp
List<ITag> all = new() { tagBool, tagInt, tagString };

foreach (ITag t in all)
{
    t.Read();
    Console.WriteLine($"{t.Parameters.DisplayTagName} = {t.ValueObject}");
}
```

## TagParameters

```csharp
public TagParameters(string displayTagName, string displayTagType,
                     Dictionary<string, object> parameters)

public string                     DisplayTagName { get; set; }
public string                     DisplayTagType { get; set; }
public Dictionary<string, object> Parameters     { get; }

[JsonIgnore] public virtual string ParameterString { get; }   // the tag cache key
```

Same shape as `ControllerConnection`: labels for your UI plus a dictionary of vendor-specific
addressing. The keys are exactly the property names of the provider's parameter class — see each
[provider page](providers/README.md) for the list.

## ControllerConfig

```csharp
new ControllerConfig
{
    CacheEnable                = true,   // reuse Controller per ConnectionString
    TagCacheEnable             = false,  // reuse Tag per ParameterString
    ControllerMaxEventLogQueue = 100,
    TagMaxEventLogQueue        = 100,
    TagMaxHistoryChangesQueue  = 100,
}
```

Fluent setters are also available (`SetCacheEnable`, `SetTagCacheEnable`, …).

The one worth thinking about is **`TagCacheEnable`**, which is `false` by default. Turn it on when
you want `GetTags()` to be useful, or when the same tag is created repeatedly from different parts
of the application and you would rather share one instance — and one value — between them.

> **Requires 1.2.1 or later.** In earlier versions the factory silently dropped the
> `ControllerConfig` whenever you passed it a *provider-specific* connection
> (`S7ControllerConnection`, `LibPlcControllerConnection`, …), so every controller ran with the
> defaults and `GetTags()` always came back empty. Configuration deserialized from JSON to the base
> `ControllerConnection` was unaffected.

## Error handling

The library uses [MgSoftDev.Returning](https://www.nuget.org/packages/MgSoftDev.Returning/):
operations return a result value instead of throwing.

```csharp
var result = factory.New(connection);

if (result.Ok)
{
    Controller plc = result.Value;
}
else
{
    logger.Error(result.Message);
}

// or, to let failures propagate as exceptions:
Controller plc = factory.New(connection).Throw();
```

This matters for PLC code specifically: a controller going offline is an expected, recoverable
condition on a plant floor, not an exceptional one. Making it a value keeps polling loops from being
written as try/catch pyramids.
