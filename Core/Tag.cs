using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Dtos;
using MgSoftDev.Returning;
using MgSoftDev.IndustrialController.Core.Helpers;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Tag< T > : BindableBase, ITag where T : IEquatable<T>
{
    public Tag(Controller controller, TagParameters parameters)
    {
        Controller                 =  controller;
        Parameters                 =  parameters;
        ValueObject                =  Value;
        Controller.ConnectEvent    += ControllerOnConnectEvent;
        controller.DisconnectEvent += ControllerOnDisconnectEvent;
    }



    #region Fields

    object _Lock = 1;

    #endregion

    #region Properties

    public Controller    Controller { get; protected set; }
    public TagParameters Parameters { get; protected set; }

    #endregion

    #region Obsebable Properties

    private T _Value;

    public T Value
    {
        get=>_Value;
        protected set=>SetProperty(ref _Value, value);
    }

    private object _ValueObject;

    public object ValueObject
    {
        get=>_ValueObject;
        protected set=>SetProperty(ref _ValueObject, value);
    }

    private string _ErrorCode;

    public string ErrorCode
    {
        get=>_ErrorCode;
        protected set=>SetProperty(ref _ErrorCode, value);
    }

    private string _ErrorDescription;

    public string ErrorDescription
    {
        get=>_ErrorDescription;
        protected set=>SetProperty(ref _ErrorDescription, value);
    }

    private bool _Exists;

    public bool Exists
    {
        get=>_Exists;
        protected set=>SetProperty(ref _Exists, value);
    }

    private int _MaxHistoryChanges = 100;

    public int MaxHistoryChangesQueue
    {
        get=>_MaxHistoryChanges;
        set=>SetProperty(ref _MaxHistoryChanges, value);
    }

    private ConcurrentQueue<TagHistoryChangeDto> _TagHistoryChanges = new();

    public ConcurrentQueue<TagHistoryChangeDto> TagHistoryChanges
    {
        get=>_TagHistoryChanges;
        protected set=>SetProperty(ref _TagHistoryChanges, value);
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
     protected   set=>SetProperty(ref _EventLogs, value);
    }

    #endregion

    #region Events

    public event EventHandler<ITag.ValueChangeType> ValueChangeEvent;

    #endregion

    #region Methods

    void ControllerOnConnectEvent(object sender, Controller e)
    {
        UpdateStatus();
    }

    void ControllerOnDisconnectEvent(object sender, Controller e)
    {
        Exists = false;
    }
    #region Virtual Methods

    protected virtual void AddTagHistoryChange(object value, ITag.ValueChangeType valueChangeType)
    {
        try
        {
            if (TagHistoryChanges.Count >= MaxHistoryChangesQueue)
            {
                TagHistoryChanges.TryDequeue(out _);
            }

            TagHistoryChanges.Enqueue(new TagHistoryChangeDto(DateTime.Now, value, valueChangeType));
            RaisePropertyChanged(nameof(TagHistoryChanges));
        }
        catch ( Exception ex )
        {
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

    #region Read

    public virtual Returning.Returning Read()
    {
        lock ( _Lock )
        {
            var res = Returning.Returning.Try(()=>
            {
                ErrorCode        = string.Empty;
                ErrorDescription = string.Empty;

                if (!Controller.IsConnected) return Returning.Returning.Error("Controller is not connected");

                var oldValue = Value;
                Value       = InternalRead();
                ValueObject = Value;

                if (!oldValue.Equals(Value))
                {
                    AddTagHistoryChange(Value, ITag.ValueChangeType.Read);
                    OnValueChangeEvent(ITag.ValueChangeType.Read);
                }

                return Returning.Returning.Success();
            });

            if (!res.Ok)
            {
                AddEventLog("Read", true, "Error occured to try read tag value");
                ErrorCode        = "API_Read";
                ErrorDescription = "Error occured to try read tag value";
            }
            else
            {
                AddEventLog("Read", false, "Tag value read");
            }

            return res;
        }
    }

    public virtual ReturningAsync ReadAsync(CancellationToken token = default( CancellationToken )) { return Returning.Returning.TryTask(Read); }

    public virtual Returning<bool> ReadTo(Func<T, bool> expectedCondition, TimeSpan timeout)
    {
        var res = Returning<bool>.Try(()=>
        {
            var startDate = DateTime.Now;

            while ( DateTime.Now.Subtract(startDate)
                            .TotalMilliseconds <
                    timeout.TotalMilliseconds )
            {
                Read();

                if (expectedCondition(Value))
                {
                    return true;
                }
            }

            return false;
        });

        if(res.Ok)
            AddEventLog("ReadTo", false, "Tag value read to expected condition which is " + res.Value);
        else
            AddEventLog("ReadTo", true, "Error occured to try read tag value to expected condition");

        return res;
    }

    public virtual ReturningAsync<bool> ReadToAsync(Func<T, bool> expectedCondition, TimeSpan timeout, CancellationToken token = default( CancellationToken ))
    {
        return Returning<bool>.TryTask(()=>ReadTo(expectedCondition, timeout));
    }
    

    #endregion
    
    #region Write

    public virtual Returning.Returning Write(T value)
    {
        lock ( _Lock )
        {
            var res = Returning.Returning.Try(()=>
            {
                ErrorCode        = string.Empty;
                ErrorDescription = string.Empty;

                if (!Controller.IsConnected) return Returning.Returning.Error("Controller is not connected");

                InternalWrite(value);

                if (Value.Equals(value)) return Returning.Returning.Success();

                Value       = value;
                ValueObject = Value;
                AddTagHistoryChange(Value, ITag.ValueChangeType.Write);
                OnValueChangeEvent(ITag.ValueChangeType.Write);

                return Returning.Returning.Success();
            });

            if (!res.Ok)
            {
                AddEventLog("Write", true, "Error occured to try write tag value");
                ErrorCode        = "API_Write";
                ErrorDescription = "Error occured to try write tag value";
            }
            else
            {
                AddEventLog("Write", false, "Tag value write");
            }

            return res;
        }
    }

    public virtual ReturningAsync WriteAsync(T value, CancellationToken token = default( CancellationToken )) { return Returning.Returning.TryTask(()=>Write(value)); }


    public virtual Returning.Returning Write(object value) { return Returning.Returning.Try(()=>Write(( T ) Convert.ChangeType(value, typeof( T )))); }

    public virtual ReturningAsync WriteAsync(object value, CancellationToken token = default( CancellationToken )) { return Returning.Returning.TryTask(()=>Write(value)); }

    #endregion

    public virtual Returning.Returning UpdateStatus()
    {
        lock ( _Lock )
        {
            var res = Returning.Returning.Try(()=>
            {
                if (!Controller.IsConnected) return Returning.Returning.Error("Controller is not connected");

                var (errorCode, errorDescription, exist) = InternalUpdateStatus();

                ErrorCode        = errorCode;
                ErrorDescription = errorDescription;
                Exists           = exist;

                return Returning.Returning.Success();
            });

            if (!res.Ok)
            {
                AddEventLog("UpdateStatus", true, "Error occured to try update tag status");
                ErrorCode        = "API_UpdateStatus";
                ErrorDescription = "Error occured to try update tag status";
                Exists           = false;
            }
            else
                AddEventLog("UpdateStatus", false, "Tag status updated");

            return res;
        }
    }

    #endregion


    protected virtual void OnValueChangeEvent(ITag.ValueChangeType e) { ValueChangeEvent?.Invoke(this, e); }

    #region Abstract Methods

    /// <summary>
    /// Use this method to read the value from the controller, and return it as a T. <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    /// <returns></returns>
    protected abstract T InternalRead();

    /// <summary>
    /// Use this method to write the value to the controller. <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    /// <param name="value"></param>
    protected abstract void InternalWrite(T value);

    /// <summary>
    /// Use this method to update the status of the tag. <br/>
    /// Note: This method is called from a lock, so it is thread safe. <br/>
    /// Note: Not use try/catch, it will be handled by the caller. <br/>
    /// </summary>
    /// <returns></returns>
    protected abstract (string ErrorCode, string ErrorDescription, bool Exist) InternalUpdateStatus();

    #endregion

    #endregion
}

public interface ITag
{
    #region Properties

    Controller    Controller  { get; }
    TagParameters Parameters  { get; }
    object        ValueObject { get; }

    string ErrorCode        { get; }
    string ErrorDescription { get; }

    bool Exists                 { get; }
    int  MaxHistoryChangesQueue { get; }

    ConcurrentQueue<TagHistoryChangeDto> TagHistoryChanges { get; }

    int MaxEventLogQueue { get; }

    ConcurrentQueue<EventLogDto> EventLogs { get; }

    #endregion

    #region Events

    event EventHandler<ValueChangeType> ValueChangeEvent;

    #endregion

    Returning.Returning Read();
    ReturningAsync      ReadAsync(CancellationToken token = default( CancellationToken ));
    Returning.Returning Write(object                value);
    ReturningAsync      WriteAsync(object           value, CancellationToken token = default( CancellationToken ));

    public enum ValueChangeType
    {
        Read,
        Write
    }
}
