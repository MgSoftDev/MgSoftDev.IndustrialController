# Monitoring UI

`Controller` and `Tag<T>` both implement `INotifyPropertyChanged`. That single fact removes most of
the code a PLC diagnostics screen would normally need: you bind straight to the domain objects, a
background loop calls `Read()`, and the UI follows.

No ViewModel property mirroring. No manual `RaisePropertyChanged`. No timer in the view.

## Binding a value directly

```xml
<TextBox Text="{Binding PlcService.TagCounter.Value, Mode=OneWay, FallbackValue=----}"
         IsReadOnly="True" IsHitTestVisible="False" />
```

```csharp
private Task Loop() => Task.Factory.StartNew(() =>
{
    while (true)
    {
        if (MainPlc?.IsConnected == true)
            TagCounter?.Read();

        Thread.Sleep(1000);
    }
}, TaskCreationOptions.LongRunning);
```

That is the whole mechanism. `Read()` updates `Value`, `Value` raises `PropertyChanged`, WPF
marshals to the UI thread, the TextBox updates. Triggers and behaviours that depend on `Value` or
`Exists` fire the same way.

Use `Mode=OneWay` for values coming from the PLC. Do **not** use two-way binding to write — call
`Tag.Write(...)` explicitly, so the write is an action with a result you can check, not a side effect
of focus loss.

`FallbackValue` matters more than usual here: before the first successful read, `Value` is `default`,
and a tag on a disconnected PLC never updates at all.

## A full diagnostics page

The shape that works well in practice, top to bottom:

1. **The PLC list** — `factory.GetControllers()`, one tile per controller, coloured by `IsConnected`.
2. **The selected PLC** — name, IP, connection state, and its `EventLogs` in a grid.
3. **The tag grid** — `Controller.GetTags()`, with `EventLogs` and `TagHistoryChanges` for whichever
   tag is selected.

```csharp
public class PlcInfoViewModel : BindableBase
{
    private readonly ControllerFactory _controllerFactory;

    public PlcInfoViewModel(ControllerFactory controllerFactory)
        => _controllerFactory = controllerFactory;

    public List<Controller> PlcsList { get; set; } = new();
    public List<ITag>       TagsList { get; set; } = new();

    private Controller? _mainPlc;
    public Controller? MainPlc
    {
        get => _mainPlc;
        set => SetProperty(ref _mainPlc, value, () =>
            TagsList = MainPlc?.GetTags()
                              .OrderBy(t => t.Parameters.DisplayTagName)
                              .ToList() ?? new());
    }

    public void Load()
    {
        PlcsList = _controllerFactory.GetControllers()
                                     .OrderBy(c => c.ControllerConnection.IpAddress)
                                     .ToList();
        MainPlc  = PlcsList.FirstOrDefault();
    }
}
```

There is no refresh timer in this ViewModel. It builds the lists once; the values inside keep
updating because the objects in them are observable and some other service is already polling them.

> **`GetTags()` returns an empty list unless `ControllerConfig.TagCacheEnable = true`.** With tag
> caching off, every `CreateTag` produces a new instance and the controller keeps none of them. This
> is the single most common reason a monitoring screen comes up blank.
>
> ```csharp
> services.AddSingleton<ControllerFactory>(_ =>
>     new S7ControllerFactory(new ControllerConfig { TagCacheEnable = true }));
> ```
>
> This needs **1.2.1 or later**: before that the factory dropped the `ControllerConfig` whenever the
> connection was a provider-specific type, so the setting above had no effect and the grid stayed
> empty no matter what you configured.

## Connection state as colour

```xml
<Border Width="150" Padding="10" Background="Green">
    <b:Interaction.Triggers>
        <b:DataTrigger Binding="{Binding IsConnected, FallbackValue=False}" Value="True">
            <b:ChangePropertyAction PropertyName="Background" Value="Green" />
        </b:DataTrigger>
        <b:DataTrigger Binding="{Binding IsConnected, FallbackValue=False}" Value="False">
            <b:ChangePropertyAction PropertyName="Background" Value="DarkRed" />
        </b:DataTrigger>
    </b:Interaction.Triggers>
    <StackPanel>
        <TextBlock Text="{Binding ControllerConnection.DisplayName, Mode=OneWay, FallbackValue=----}"
                   Foreground="White" HorizontalAlignment="Center" />
        <TextBlock Text="{Binding ControllerConnection.IpAddress, Mode=OneWay, FallbackValue=---}"
                   Foreground="White" HorizontalAlignment="Center" Margin="0,5,0,0" />
    </StackPanel>
</Border>
```

Because `IsConnected` is raised by the reconnect loop, the tile turns red the moment the link drops
and green again when it recovers — without the view knowing anything about reconnection.

## The tag grid

```xml
<DataGrid ItemsSource="{Binding TagsList, Mode=OneWay}" x:Name="TagsGrid"
          AutoGenerateColumns="False" IsReadOnly="True"
          EnableRowVirtualization="True" EnableColumnVirtualization="True"
          VirtualizingPanel.VirtualizationMode="Recycling">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Tag"    Binding="{Binding Parameters.DisplayTagName, Mode=OneWay, FallbackValue=---}" />
        <DataGridTextColumn Header="Value"  Binding="{Binding ValueObject, Mode=OneWay}" />
        <DataGridTextColumn Header="Type"   Binding="{Binding Parameters.DisplayTagType, Mode=OneWay, FallbackValue=----}" />
        <DataGridCheckBoxColumn Header="Exists" Binding="{Binding Exists, Mode=OneWay}" />
        <DataGridTextColumn Header="Error code"  Binding="{Binding ErrorCode, Mode=OneWay}" />
        <DataGridTextColumn Header="Error"       Binding="{Binding ErrorDescription, Mode=OneWay}" />
    </DataGrid.Columns>
</DataGrid>
```

Bind to **`ValueObject`**, not `Value`. The grid holds `ITag`, which has no generic `Value` — that is
exactly what `ValueObject` is for.

Turn virtualization on. A plant with a few hundred tags all raising `PropertyChanged` on every scan
will make an unvirtualized grid visibly stutter.

## Per-tag history

The selected tag's diagnostics need no ViewModel plumbing at all — bind through the grid's
`SelectedItem`:

```xml
<DataGrid ItemsSource="{Binding SelectedItem.EventLogs, ElementName=TagsGrid}"
          AutoGenerateColumns="False" IsReadOnly="True">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Date"        Binding="{Binding Date, StringFormat=dd/MMM/yyyy HH:mm}" />
        <DataGridTextColumn Header="Event"       Binding="{Binding EventName}" />
        <DataGridTextColumn Header="Description" Binding="{Binding Description}" />
        <DataGridCheckBoxColumn Header="Error"   Binding="{Binding HasError}" />
    </DataGrid.Columns>
</DataGrid>

<DataGrid ItemsSource="{Binding SelectedItem.TagHistoryChanges, ElementName=TagsGrid}"
          AutoGenerateColumns="False" IsReadOnly="True">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Date"   Binding="{Binding Date, StringFormat=dd/MMM/yyyy HH:mm}" />
        <DataGridTextColumn Header="Value"  Binding="{Binding Value}" />
        <DataGridTextColumn Header="Change" Binding="{Binding ValueChangeType}" />
    </DataGrid.Columns>
</DataGrid>
```

Both lists are bounded ring buffers — `TagMaxEventLogQueue` and `TagMaxHistoryChangesQueue`, 100
entries each by default. Raise them in `ControllerConfig` if you want a longer trail; they are held
in memory, so raising them across thousands of tags costs real memory.

## Threading

Reads happen on a background thread, and `PropertyChanged` is therefore raised there too. WPF
marshals simple property bindings to the UI thread automatically, so the pattern above works as
written.

What WPF does **not** marshal is mutating a bound collection from a background thread. If you rebuild
`TagsList` or `PlcsList` off the UI thread, dispatch it:

```csharp
Application.Current.Dispatcher.Invoke(() => TagsList = newList);
```

The `EventLogs` and `TagHistoryChanges` lists are replaced wholesale by the library rather than
mutated in place, which is why binding to them directly does not blow up.
