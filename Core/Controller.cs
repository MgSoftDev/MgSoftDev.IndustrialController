using System;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Helpers;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Controller : BindableBase
{
    protected Controller(ControllerConnection controllerConnection) { ControllerConnection = controllerConnection; }

    #region Fields

    protected CancellationTokenSource _PersistConnectCancellationTokenSource;

    #endregion


    #region Properties

    public virtual string Id=>ControllerConnection?.ToString();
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

    public abstract Tag<T> CreateTag< T >(TagParameters parameters = null) where T : IEquatable<T>;

    public virtual Task ConnectAsync(bool persist = true)
    {
        return Task.Run(()=>
        {
            Connect(persist);
        });
    }

    public virtual void Connect(bool persist = true)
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
    }

    public virtual Task DisconnectAsync() { return Task.Run(Disconnect); }

    public virtual void Disconnect()
    {
        _PersistConnectCancellationTokenSource?.Cancel();
        IsConnectionPersisted = false;
        IsConnected           = false;
        InternalDisconnect();
        OnDisconnectEvent(this);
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
