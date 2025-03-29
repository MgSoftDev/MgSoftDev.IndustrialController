using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Dtos;
using MgSoftDev.IndustrialController.Core.Helpers;
using MgSoftDev.ReturningCore;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Controller : BindableBase
{
    protected Controller(ControllerConnection controllerConnection, ControllerConfig config = null)
    {
        ControllerConnection = controllerConnection;

        _ControllerConfig = config ?? new ControllerConfig();
        TagCacheEnable    = _ControllerConfig.TagCacheEnable;
        MaxEventLogQueue  = _ControllerConfig.ControllerMaxEventLogQueue;
    }

    #region Fields
    object                                                _LockEventLogs = 1;
    protected          CancellationTokenSource            _PersistConnectCancellationTokenSource;
    private            object                             _ConnectLock   = 1;
    private            object                             _CreateTagLock = 1;
    protected readonly ConcurrentDictionary<string, ITag> _TagsCache     = new();
    ControllerConfig                                      _ControllerConfig;

    #endregion


    #region Properties

    public virtual string Id=>ControllerConnection?.ConnectionString;


    public ControllerConnection ControllerConnection { get; private set; }
    public bool                 TagCacheEnable       { get; }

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

    private List<EventLogDto> _EventLogs = new();

    public List<EventLogDto> EventLogs
    {
        get=>_EventLogs;
        protected set=>SetProperty(ref _EventLogs, value);
    }

    #endregion

    #region Events

    public event EventHandler<Controller> ConnectEvent;
    public event EventHandler<Controller> DisconnectEvent;

    #endregion

    #region Methods

    #region Virtual Methods

    public virtual Task<Returning> ConnectAsync(bool persist = true) { return Returning.TryTask(()=>Connect(persist)); }

    public virtual Returning Connect(bool persist = true, int connectionPersistScanTimeInSeconds = 5, bool forceConnect=false)
    {
        lock ( _ConnectLock )
        {
            var res = Returning.Try(()=>
            {
                if (IsConnected) return Returning.Unfinished("Already connected", UnfinishedInfo.NotifyType.Success, "001");
                if(IsConnectionPersisted && persist && forceConnect == false) return Returning.Unfinished("There is no connection with PLC, but the persistence is activated.", UnfinishedInfo.NotifyType.Success, "002");
                InternalConnect();
                IsConnected = CheckIsConnected();

                if (IsConnected) OnConnectEvent(this);

                return Returning.Success();
            });

            if (res.ResultType != Returning.TypeResult.Unfinished)
            {
                IsConnectionPersisted     = persist;
                ConnectionPersistScanTime = TimeSpan.FromSeconds(connectionPersistScanTimeInSeconds);

                _PersistConnectCancellationTokenSource?.Cancel();
                _PersistConnectCancellationTokenSource = new CancellationTokenSource();
                PersistConnectAsync(_PersistConnectCancellationTokenSource.Token);
            }

            if (res.ResultType      == Returning.TypeResult.Success) AddEventLog("Connect", false, "Connect success");
            else if (res.ResultType == Returning.TypeResult.Error) AddEventLog("Connect", true, "Connect error");
            else AddEventLog("Connect", false, "Already connected");

            return res;
        }
    }

    public virtual Task<Returning> DisconnectAsync() { return Returning.TryTask(Disconnect); }

    public virtual Returning Disconnect()
    {
        var res = Returning.Try(()=>
        {
            _PersistConnectCancellationTokenSource?.Cancel();
            IsConnectionPersisted = false;
            IsConnected           = false;
            InternalDisconnect();
            OnDisconnectEvent(this);
        });

        if (res.Ok) AddEventLog("Disconnect", false, "Disconnect success");
        else AddEventLog("Disconnect", true, "Disconnect error");

        return res;
    }

    protected virtual Task PersistConnectAsync(CancellationToken token)
    {
        return Task.Factory.StartNew(async ()=>
        {
            var isDisconnectCallerEvent = false;
            var isConnectCallerEvent    = IsConnected;

            while ( !token.IsCancellationRequested )
            {
                await Task.Delay(ConnectionPersistScanTime, token);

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

                        if(IsConnectionPersisted)
                        {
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


    public virtual Returning<Tag<T>> CreateTag< T >(TagParameters parameters = null) 
    {
        lock ( _CreateTagLock )
        {
            var res = Returning<Tag<T>>.Try(()=>
            {
                if (parameters == null) return Returning.Error("TagParameters must be of type TagParameters");

                if (!TagCacheEnable)
                {
                    var tagNew = InternalCreateTag<T>(parameters);
                    tagNew.MaxEventLogQueue       = _ControllerConfig.TagMaxEventLogQueue;
                    tagNew.MaxHistoryChangesQueue = _ControllerConfig.TagMaxHistoryChangesQueue;

                    return tagNew;
                }
                else
                {
                    var id = parameters.ParameterString;

                    if (_TagsCache.TryGetValue(id, out var tag))
                    {
                        return ( Tag<T> ) tag;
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

            if (res.Ok) AddEventLog("CreateTag", false, "CreateTag success " + parameters?.ParameterString + " Is Cache" + TagCacheEnable);
            else AddEventLog("CreateTag", true, "CreateTag error "           + parameters?.ParameterString);

            return res;
        }
    }

    public virtual Returning<bool> IsTagExist< T >(TagParameters parameters = null) 
    {
        lock ( _CreateTagLock )
        {
            var res = Returning<bool>.Try(()=>
            {
                if (parameters == null) return Returning.Error("TagParameters must be of type TagParameters");

                if (!IsConnected) return Returning.Error("Controller not connected");

                return InternalIsTagExist<T>(parameters);
            });

            if (res.Ok) AddEventLog("IsTagExist", false, "IsTagExist success ");
            else AddEventLog("IsTagExist", true, "IsTagExist error ");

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
        lock ( _LockEventLogs )
        {
            try
            {
                var tem =  new List<EventLogDto>(EventLogs);
                if (tem.Count >= MaxEventLogQueue)
                {
                    tem.RemoveAt(tem.Count - 1);
                }

                tem.Insert(0, new EventLogDto(DateTime.Now, eventName, hasError, description));
                EventLogs = tem;
            }
            catch ( Exception ex )
            {
            }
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
    protected abstract Tag<T> InternalCreateTag< T >(TagParameters parameters = null) ;

    /// <summary>
    /// Check if tag exist in PLC <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    /// <param name="parameters"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    protected abstract bool InternalIsTagExist< T >(TagParameters parameters = null);

    #endregion

    protected void OnConnectEvent(Controller    e) { ConnectEvent?.Invoke(this, e); }
    protected void OnDisconnectEvent(Controller e) { DisconnectEvent?.Invoke(this, e); }

    #endregion
}
