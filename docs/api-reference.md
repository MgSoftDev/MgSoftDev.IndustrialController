# API reference

The complete public surface of `MgSoftDev.IndustrialController.Core`. For the provider-specific
types, see the [provider pages](providers/README.md).

Namespace: `MgSoftDev.IndustrialController.Core`
DTOs: `MgSoftDev.IndustrialController.Core.Dtos`

Every operation returns [`Returning`](https://www.nuget.org/packages/MgSoftDev.Returning/) rather
than throwing. All observable types derive from `BindableBase` and implement
`INotifyPropertyChanged`.

---

## ControllerFactory

```csharp
public abstract class ControllerFactory
{
    public ControllerFactory(ControllerConfig config = null);

    public ControllerConfig          ControllerConfig { get; }

    public IReadOnlyList<Controller> GetControllers();
    public virtual Returning<Controller> New(ControllerConnection connectionParameters);

    protected abstract Controller NewInternal(ControllerConnection connectionParameters);
}
```

Controllers are cached in a `ConcurrentDictionary<string, Controller>` keyed by
`connectionParameters.ConnectionString`, enabled by `ControllerConfig.CacheEnable` (default `true`).

Implementations: `S7ControllerFactory`, `LibPlcControllerFactory`, `LogixControllerFactory`,
`ABLinkControllerFactory`, `SrtpControllerFactory`, `SimulatorControllerFactory`.

---

## ControllerConnection

```csharp
public class ControllerConnection
{
    public ControllerConnection(string displayName, string ipAddress, int port,
                                Dictionary<string, object> parameters = null);

    public string                     DisplayName { get; protected set; }
    public string                     IpAddress   { get; protected set; }
    public int                        Port        { get; protected set; }
    public Dictionary<string, object> Parameters  { get; protected set; }

    [JsonIgnore] public string ConnectionString { get; }
}
```

`ConnectionString` is `"IpAddress:{ip}|Port:{port}|{key}:{value}|…"` with the parameters sorted
alphabetically.

---

## Controller

```csharp
public abstract class Controller : BindableBase
{
    protected Controller(ControllerConnection controllerConnection, ControllerConfig config = null);

    // Identity
    public virtual string       Id                   { get; }   // => ControllerConnection?.ConnectionString
    public ControllerConnection ControllerConnection { get; private set; }
    public bool                 TagCacheEnable       { get; }

    // Observable state
    public bool             IsConnected               { get; protected set; }
    public bool             IsConnectionPersisted     { get; private set; }
    public DateTime?        ConnectionDate            { get; set; }
    public DateTime?        DisconnectDate            { get; set; }
    public TimeSpan         ConnectionPersistScanTime { get; set; }   // default 1s, overwritten by Connect
    public int              MaxEventLogQueue          { get; set; }   // default 100
    public List<EventLogDto> EventLogs                { get; protected set; }

    // Events
    public event EventHandler<Controller> ConnectEvent;
    public event EventHandler<Controller> DisconnectEvent;

    // Connection
    public virtual Returning       Connect(bool persist = true,
                                           int connectionPersistScanTimeInSeconds = 5,
                                           bool forceConnect = false);
    public virtual Task<Returning> ConnectAsync(bool persist = true);
    public virtual Returning       Disconnect();
    public virtual Task<Returning> DisconnectAsync();

    // Tags
    public virtual Returning<Tag<T>>   CreateTag<T>(TagParameters parameters = null);
    public virtual Returning<bool>     IsTagExist<T>(TagParameters parameters = null);
    public virtual IReadOnlyList<ITag> GetTags();

    // Provider contract
    protected abstract void   InternalConnect();
    protected abstract void   InternalDisconnect();
    protected abstract bool   InternalIsConnected();
    protected abstract Tag<T> InternalCreateTag<T>(TagParameters parameters = null);
    protected abstract bool   InternalIsTagExist<T>(TagParameters parameters = null);

    protected virtual Task PersistConnectAsync(CancellationToken token);
    protected virtual bool CheckIsConnected();
    protected virtual void AddEventLog(string eventName, bool hasError, string description);
    protected void OnConnectEvent(Controller e);
    protected void OnDisconnectEvent(Controller e);
}
```

### Connect result codes

| Result | Code | Meaning |
|---|---|---|
| `Unfinished` | `"001"` | Already connected |
| `Unfinished` | `"002"` | Not connected, persistence active and retrying |

Tags are cached in a `ConcurrentDictionary<string, ITag>` keyed by `parameters.ParameterString`,
enabled by `ControllerConfig.TagCacheEnable` (default **`false`**). `GetTags()` returns that cache,
so it is empty unless tag caching is on.

---

## TagParameters

```csharp
public class TagParameters
{
    public TagParameters(string displayTagName, string displayTagType,
                         Dictionary<string, object> parameters);

    public string                     DisplayTagName { get; set; }
    public string                     DisplayTagType { get; set; }
    public Dictionary<string, object> Parameters     { get; protected set; }

    [JsonIgnore] public virtual string ParameterString { get; }
}
```

`ParameterString` is `"{key}:{value}|{key}:{value}"` with keys sorted alphabetically. It is the tag
cache key.

---

## Tag&lt;T&gt;

```csharp
public abstract class Tag<T> : BindableBase, ITag
{
    public Tag(Controller controller, TagParameters parameters);

    public Controller    Controller { get; protected set; }
    public TagParameters Parameters { get; protected set; }

    public T      Value       { get; protected set; }
    public object ValueObject { get; protected set; }

    public string ErrorCode        { get; protected set; }
    public string ErrorDescription { get; protected set; }
    public bool   Exists           { get; protected set; }

    public int                       MaxHistoryChangesQueue { get; set; }   // default 100
    public List<TagHistoryChangeDto> TagHistoryChanges      { get; protected set; }
    public int                       MaxEventLogQueue       { get; set; }   // default 100
    public List<EventLogDto>         EventLogs              { get; protected set; }

    public event EventHandler<ITag.ValueChangeType> ValueChangeEvent;

    public virtual Returning             Read();
    public virtual Task<Returning>       ReadAsync(CancellationToken token = default);
    public virtual Returning<bool>       ReadTo(Func<T, bool> expectedCondition, TimeSpan timeout);
    public virtual Task<Returning<bool>> ReadToAsync(Func<T, bool> expectedCondition, TimeSpan timeout,
                                                     CancellationToken token = default);
    public virtual Returning             Write(T value);
    public virtual Task<Returning>       WriteAsync(T value, CancellationToken token = default);
    public virtual Returning             Write(object value);
    public virtual Task<Returning>       WriteAsync(object value, CancellationToken token = default);
    public virtual Returning             UpdateStatus();

    // Provider contract
    protected abstract T    InternalRead();
    protected abstract void InternalWrite(T value);
    protected abstract (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus();

    protected virtual void OnValueChangeEvent(ITag.ValueChangeType e);
    protected virtual void AddTagHistoryChange(object value, ITag.ValueChangeType valueChangeType);
    protected virtual void AddEventLog(string eventName, bool hasError, string description);
}
```

The constructor subscribes to the controller's `ConnectEvent` and `DisconnectEvent`.

`Write(object)` converts with `Convert.ChangeType` to `T`, so `tag.Write("20")` on a `Tag<int>`
works.

---

## ITag

The untyped face of `Tag<T>`, for heterogeneous collections.

```csharp
public interface ITag
{
    Controller    Controller  { get; }
    TagParameters Parameters  { get; }
    object        ValueObject { get; }

    string ErrorCode        { get; }
    string ErrorDescription { get; }
    bool   Exists           { get; }

    int                       MaxHistoryChangesQueue { get; }
    List<TagHistoryChangeDto> TagHistoryChanges      { get; }
    int                       MaxEventLogQueue       { get; }
    List<EventLogDto>         EventLogs              { get; }

    event EventHandler<ValueChangeType> ValueChangeEvent;

    Returning       Read();
    Task<Returning> ReadAsync(CancellationToken token = default);
    Returning       Write(object value);
    Task<Returning> WriteAsync(object value, CancellationToken token = default);

    public enum ValueChangeType { Read, Write }
}
```

---

## ControllerConfig

```csharp
public class ControllerConfig
{
    public bool CacheEnable                { get; set; } = true;
    public int  ControllerMaxEventLogQueue { get; set; } = 100;
    public bool TagCacheEnable             { get; set; }          // false
    public int  TagMaxHistoryChangesQueue  { get; set; } = 100;
    public int  TagMaxEventLogQueue        { get; set; } = 100;

    public ControllerConfig SetCacheEnable(bool value = true);
    public ControllerConfig SetControllerMaxEventLogQueue(int value);
    public ControllerConfig SetTagCacheEnable(bool value = true);
    public ControllerConfig SetTagMaxHistoryChangesQueue(int value);
    public ControllerConfig SetTagMaxEventLogQueue(int value);
}
```

---

## DTOs

```csharp
public record TagHistoryChangeDto(DateTime Date, object Value, ITag.ValueChangeType ValueChangeType);

public record EventLogDto(DateTime Date, string EventName, bool HasError, string Description);
```

---

## Provider type map

Every provider follows the same shape. Substitute the prefix:

| Provider | Connection | Parameters | Factory | Controller | Tag |
|---|---|---|---|---|---|
| Siemens S7 | `S7ControllerConnection` | `S7TagParameters` | `S7ControllerFactory` | `S7Controller` | `S7Tag<T>` |
| LibPlcTag | `LibPlcControllerConnection` | `LibPlcTagParameters` | `LibPlcControllerFactory` | `LibPlcController` | `LibPlcTag<T>` |
| Ingear Logix | `LogixControllerConnection` | `LogixTagParameters` | `LogixControllerFactory` | `LogixController` | `LogixTag<T>` |
| Ingear ABLink | `ABLinkControllerConnection` | `ABLinkTagParameters` | `ABLinkControllerFactory` | `ABLinkController` | `ABLinkTag<T>` |
| Emerson SRTP | `SrtpControllerConnection` | `SrtpTagParameters` | `SrtpControllerFactory` | `SrtpController` | `SrtpTag<T>` |
| Simulator | `SimulatorControllerConnection` | *(base `TagParameters`)* | `SimulatorControllerFactory` | `SimulatorController` | `SimulatorTag<T>` |
