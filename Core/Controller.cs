using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Dtos;
using MgSoftDev.IndustrialController.Core.Helpers;
using MgSoftDev.Returning;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Controller : BindableBase
{
    protected Controller(ControllerConnection controllerConnection, ControllerConfig config =null)
    {
        ControllerConnection = controllerConnection;
        
        _ControllerConfig = config ?? new ControllerConfig();
        TagCacheEnable    = _ControllerConfig.TagCacheEnable;
        MaxEventLogQueue=_ControllerConfig.ControllerMaxEventLogQueue;
    }

    #region Fields

    protected          CancellationTokenSource            _PersistConnectCancellationTokenSource;
    private            object                             _ConnectLock   = 1;
    private            object                             _CreateTagLock = 1;
    protected readonly ConcurrentDictionary<string, ITag> _TagsCache     = new();
    ControllerConfig                                      _ControllerConfig;
    #endregion


    #region Properties

    public virtual string Id=>ControllerConnection?.ConnectionString;


    public ControllerConnection ControllerConnection { get; private set; }
    public bool     TagCacheEnable       { get; }

    #endregion

    #region Obsebable Properties

    private DateTime? _ConnectionDate;

    public DateTime? ConnectionDate
    {
        get=>_ConnectionDate;
        set=>SetProperty(ref _ConnectionDate, value);
    }

    private DateTime? _DisconnectDate;

    public DateTime? DisconnectDate
    {
        get=>_DisconnectDate;
        set=>SetProperty(ref _DisconnectDate, value);
    }

    private bool _IsConnectionPersisted;

    public bool IsConnectionPersisted
    {
        get=>_IsConnectionPersisted;
        private set=>SetProperty(ref _IsConnectionPersisted, value);
    }

    private TimeSpan _ConnectionPersistScanTime = TimeSpan.FromSeconds(1);

    public TimeSpan ConnectionPersistScanTime
    {
        get=>_ConnectionPersistScanTime;
        set=>SetProperty(ref _ConnectionPersistScanTime, value);
    }

    private bool _IsConnected;

    public bool IsConnected
    {
        get=>_IsConnected;
        protected set=>
            SetProperty(ref _IsConnected, value, ()=>
            {
                DisconnectDate = IsConnected ? null : DateTime.Now;
                ConnectionDate = IsConnected ? DateTime.Now : null;
            });
    }
    
    private int _MaxEventLogQueue = 100;
    public int MaxEventLogQueue
    {
        get=>_MaxEventLogQueue;
        set=>SetProperty(ref _MaxEventLogQueue, value);
    }

    private ConcurrentQueue<EventLogDto> _EventLogs = new();

    public ConcurrentQueue<EventLogDto> EventLogs
    {
        get=>_EventLogs;
      protected  set=>SetProperty(ref _EventLogs, value);
    }
    #endregion

    #region Events

    public event EventHandler<Controller> ConnectEvent;
    public event EventHandler<Controller> DisconnectEvent;

    #endregion

    #region Methods

    #region Virtual Methods

    public virtual ReturningAsync ConnectAsync(bool persist = true) { return Returning.Returning.TryTask(()=>Connect(persist)); }

    public virtual Returning.Returning Connect(bool persist = true, int connectionPersistScanTimeInSeconds = 1)
    {
        lock ( _ConnectLock )
        {
            var res = Returning.Returning.Try(()=>
            {
                if (IsConnected) return Returning.Returning.Unfinished("Already connected", UnfinishedInfo.NotifyType.Success, "001");

                InternalConnect();
                IsConnected = CheckIsConnected();

                if (IsConnected) OnConnectEvent(this);

                return Returning.Returning.Success();
            });

            if (res.ResultType != Returning.Returning.TypeResult.Unfinished)
            {
                IsConnectionPersisted     = persist;
                ConnectionPersistScanTime = TimeSpan.FromSeconds(connectionPersistScanTimeInSeconds);

                if (IsConnectionPersisted)
                {
                    _PersistConnectCancellationTokenSource?.Cancel();
                    _PersistConnectCancellationTokenSource = new CancellationTokenSource();
                    PersistConnectAsync(_PersistConnectCancellationTokenSource.Token);
                }
            }
            
            if(res.ResultType == Returning.Returning.TypeResult.Success)
                AddEventLog("Connect", false, "Connect success");
            else if(res.ResultType == Returning.Returning.TypeResult.Error)
                AddEventLog("Connect", true, "Connect error");
            else
                AddEventLog("Connect", false, "Already connected");

            return res;
        }
    }

    public virtual ReturningAsync DisconnectAsync() { return Returning.Returning.TryTask(Disconnect); }

    public virtual Returning.Returning Disconnect()
    {
        var res= Returning.Returning.Try(()=>
        {
            _PersistConnectCancellationTokenSource?.Cancel();
            IsConnectionPersisted = false;
            IsConnected           = false;
            InternalDisconnect();
            OnDisconnectEvent(this);
        });

        if(res.Ok)
            AddEventLog("Disconnect", false, "Disconnect success");
        else
            AddEventLog("Disconnect", true, "Disconnect error");
        
        return res;
    }

    protected virtual Task PersistConnectAsync(CancellationToken token)
    {
        return Task.Factory.StartNew(async ()=>
        {
            bool isDisconnectCallerEvent = false;
            bool isConnectCallerEvent    = false;

            while ( !token.IsCancellationRequested )
            {
                try
                {
                    IsConnected = CheckIsConnected();

                    if (!IsConnected)
                    {
                        isConnectCallerEvent = false;

                        if (!isDisconnectCallerEvent)
                        {
                            isDisconnectCallerEvent = true;
                            OnDisconnectEvent(this);
                            AddEventLog("PersistConnectAsync", false, "Disconnect success");
                        }

                        // Possible throw exception
                        InternalConnect();
                        IsConnected = CheckIsConnected();

                        if (IsConnected)
                        {
                            isConnectCallerEvent = true;
                            OnConnectEvent(this);
                            AddEventLog("PersistConnectAsync", false, "Connect success");
                        }
                    }
                    else
                    {
                        isDisconnectCallerEvent = false;

                        if (!isConnectCallerEvent)
                        {
                            isConnectCallerEvent = true;
                            OnConnectEvent(this);
                            AddEventLog("PersistConnectAsync", false, "Connect success");
                        }
                    }
                }
                catch ( Exception )
                {
                    // ignored
                }

                await Task.Delay(ConnectionPersistScanTime, token);
            }

            // ReSharper disable once FunctionNeverReturns
        }, TaskCreationOptions.LongRunning);
    }

    protected virtual bool CheckIsConnected()
    {
        try
        {
            return InternalIsConnected();
        }
        catch ( Exception e )
        {
            return false;
        }
    }


    public virtual Returning.Returning<Tag<T>> CreateTag< T >(TagParameters parameters = null) where T : IEquatable<T>
    {
        lock ( _CreateTagLock )
        {
            var res = Returning<Tag<T>>.Try(()=>
            {
                if (parameters == null) return Returning.Returning.Error("TagParameters must be of type TagParameters");
                if (!TagCacheEnable)
                {
                    var tagNew= InternalCreateTag<T>(parameters);
                    tagNew.MaxEventLogQueue       = _ControllerConfig.TagMaxEventLogQueue;
                    tagNew.MaxHistoryChangesQueue = _ControllerConfig.TagMaxHistoryChangesQueue;
                    return tagNew;
                }
                else
                {
                    var id = parameters.ParameterString;

                    if (_TagsCache.TryGetValue(id, out var tag))
                    {
                        return (Tag<T> )tag;
                    }
                    else
                    {
                        var tagNew = InternalCreateTag<T>(parameters);
                        _TagsCache.TryAdd(id, tagNew);
                        tagNew.MaxEventLogQueue       = _ControllerConfig.TagMaxEventLogQueue;
                        tagNew.MaxHistoryChangesQueue = _ControllerConfig.TagMaxHistoryChangesQueue;
                        return tagNew;
                    }
                }
                
            });

            if(res.Ok)
                AddEventLog("CreateTag", false, "CreateTag success " + res.Value.Parameters.ParameterString + " Is Cache" + TagCacheEnable);
            else
                AddEventLog("CreateTag", true, "CreateTag error " + res.Value.Parameters.ParameterString);
            
            return res;
        }
    }

    public virtual Returning.Returning<bool> IsTagExist< T >(TagParameters parameters = null) where T : IEquatable<T>
    {
        lock ( _CreateTagLock )
        {
            var res = Returning<bool>.Try(()=>
            {
                if (parameters == null) return Returning.Returning.Error("TagParameters must be of type TagParameters");
                
                if(!IsConnected) return Returning.Returning.Error("Controller not connected");
                
                 return InternalIsTagExist<T>(parameters);
            });

            if(res.Ok)
                AddEventLog("IsTagExist", false, "IsTagExist success ");
            else
                AddEventLog("IsTagExist", true, "IsTagExist error " );
            
            return res;
        }
    }
    
    
    public virtual IReadOnlyList<ITag> GetTags()
    {
        lock ( _CreateTagLock )
        {
            return _TagsCache.Values.ToList();
        }
    }

    protected virtual void AddEventLog(string eventName, bool hasError, string description)
    {
        try
        {
            if (EventLogs.Count >= MaxEventLogQueue)
            {
                EventLogs.TryDequeue(out _);
            }

            EventLogs.Enqueue(new EventLogDto(DateTime.Now, eventName, hasError, description));
            RaisePropertyChanged(nameof(EventLogs));
        }
        catch ( Exception ex )
        {
        }
    }

    #endregion

    #region Abstract Methods

    /// <summary>
    /// Use this method to connect to the controller <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller.  <br/>
    /// </summary>
    protected abstract void InternalConnect();

    /// <summary>
    /// Use this method to disconnect from the controller <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    protected abstract void InternalDisconnect();

    /// <summary>
    /// Use this method to check if the controller is connected <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    protected abstract bool InternalIsConnected();

    /// <summary>
    /// Create a new Tag <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    /// <param name="parameters"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    protected abstract Tag<T> InternalCreateTag< T >(TagParameters parameters = null) where T : IEquatable<T>;
    /// <summary>
    /// Check if tag exist in PLC <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    /// <param name="parameters"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    protected abstract bool InternalIsTagExist<T>(TagParameters parameters = null) where T : IEquatable<T>;
    
    #endregion

    protected void OnConnectEvent(Controller    e) { ConnectEvent?.Invoke(this, e); }
    protected void OnDisconnectEvent(Controller e) { DisconnectEvent?.Invoke(this, e); }

    #endregion
}
