using System;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Helpers;
using MgSoftDev.Returning;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Controller : BindableBase
{
    protected Controller(ControllerConnection controllerConnection) { ControllerConnection = controllerConnection; }

    #region Fields

    protected CancellationTokenSource _PersistConnectCancellationTokenSource;
    private   object                  _ConnectLock = 1;

    #endregion


    #region Properties

    public virtual string Id=>ControllerConnection?.ConnectionString;
    private        bool   _IsConnectionPersisted;

    public bool IsConnectionPersisted
    {
        get=>_IsConnectionPersisted;
        private set=>SetProperty(ref _IsConnectionPersisted, value);
    }

    public ControllerConnection ControllerConnection { get; private set; }

    private bool _IsConnected;

    public bool IsConnected
    {
        get=>_IsConnected;
        set=>SetProperty(ref _IsConnected, value);
    }

    #endregion

    #region Events

    event EventHandler<Controller> ConnectEvent;
    event EventHandler<Controller> DisconnectEvent;

    #endregion


    #region Methods

    public abstract Returning.Returning<Tag<T>> CreateTag< T >(TagParameters parameters = null) where T : IEquatable<T>;

    public virtual ReturningAsync ConnectAsync(bool persist = true)
    {
        return Returning.Returning.TryTask(()=> Connect(persist));
    }

    public virtual Returning.Returning Connect(bool persist = true)
    {
        lock ( _ConnectLock )
        {
            return Returning.Returning.Try(()=>
            {
                _PersistConnectCancellationTokenSource?.Cancel();
                IsConnectionPersisted = persist;
                InternalConnect();
                IsConnected = InternalIsConnected();

                if (IsConnected)
                {
                    if (persist)
                    {
                        _PersistConnectCancellationTokenSource = new CancellationTokenSource();
                        PersistConnectAsync(_PersistConnectCancellationTokenSource.Token);
                    }

                    OnConnectEvent(this);
                }
            });
        }
    }

    public virtual ReturningAsync DisconnectAsync() { return Returning.Returning.TryTask(Disconnect); }

    public virtual Returning.Returning Disconnect()
    {
        return Returning.Returning.Try(()=>
        {
            _PersistConnectCancellationTokenSource?.Cancel();
            IsConnectionPersisted = false;
            IsConnected           = false;
            InternalDisconnect();
            OnDisconnectEvent(this);
        });
    }

    protected virtual Task PersistConnectAsync(CancellationToken token)
    {
        return Task.Factory.StartNew(async ()=>
        {
            bool isDisconnectCallerEvent = false;
            bool isConnectCallerEvent    = false;

            while ( token.IsCancellationRequested )
            {
                try
                {
                    IsConnected = InternalIsConnected();

                    if (!IsConnected)
                    {
                        isConnectCallerEvent = false;

                        if (!isDisconnectCallerEvent)
                        {
                            isDisconnectCallerEvent = true;
                            OnDisconnectEvent(this);
                        }

                        InternalConnect();
                        IsConnected = InternalIsConnected();

                        if (IsConnected)
                        {
                            isConnectCallerEvent = true;
                            OnConnectEvent(this);
                        }
                    }
                    else
                    {
                        isDisconnectCallerEvent = false;

                        if (!isConnectCallerEvent)
                        {
                            isConnectCallerEvent = true;
                            OnConnectEvent(this);
                        }
                    }
                }
                catch ( Exception )
                {
                    // ignored
                }

                await Task.Delay(1000, token);
            }

            // ReSharper disable once FunctionNeverReturns
        }, TaskCreationOptions.LongRunning);
    }

    protected abstract void InternalConnect();
    protected abstract void InternalDisconnect();
    protected abstract bool InternalIsConnected();
    protected          void OnConnectEvent(Controller    e) { ConnectEvent?.Invoke(this, e); }
    protected          void OnDisconnectEvent(Controller e) { DisconnectEvent?.Invoke(this, e); }

    #endregion
}
