using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Dtos;
using MgSoftDev.IndustrialController.Core.Helpers;
using MgSoftDev.ReturningCore;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Tag< T > : BindableBase, ITag 
{
    public Tag(Controller controller, TagParameters parameters)
    {
        Controller                 =  controller;
        Parameters                 =  parameters;
        ValueObject                =  Value;
        Controller.ConnectEvent    += ControllerOnConnectEvent;
        controller.DisconnectEvent += ControllerOnDisconnectEvent;
        //BindingOperations.EnableCollectionSynchronization(Logs, new object());

    }


    #region Fields

    object _Lock                  = 1;
    object _LockEventLogs         = 1;
    object _LockTagHistoryChanges = 1;
    bool   _ReadOkOneShot         =true, _ReadToOkOneShot =true, _WrtiteOkOneShot =true;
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

    private List<TagHistoryChangeDto> _TagHistoryChanges = new();

    public List<TagHistoryChangeDto> TagHistoryChanges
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

    private List<EventLogDto> _EventLogs = new();

    public List<EventLogDto> EventLogs
    {
        get=>_EventLogs;
        protected set=>SetProperty(ref _EventLogs, value);
    }

    #endregion

    #region Events

    public event EventHandler<ITag.ValueChangeType> ValueChangeEvent;

    #endregion

    #region Methods

    void ControllerOnConnectEvent(object sender, Controller e) { UpdateStatus(); }

    void ControllerOnDisconnectEvent(object sender, Controller e) { Exists = false; }

    #region Virtual Methods

    protected virtual void AddTagHistoryChange(object value, ITag.ValueChangeType valueChangeType)
    {
        lock ( TagHistoryChanges )
        {
            try
            {
                var tem =  new List<TagHistoryChangeDto>(TagHistoryChanges);
                if (tem.Count >= MaxHistoryChangesQueue)
                {
                    tem.RemoveAt(tem.Count - 1);
                }

                tem.Insert(0, new TagHistoryChangeDto(DateTime.Now, value, valueChangeType));
                TagHistoryChanges = tem;
            }
            catch ( Exception ex )
            {
            }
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

    #region Read

    public virtual Returning Read()
    {
        lock ( _Lock )
        {
            var res = Returning.Try(()=>
            {
                ErrorCode        = string.Empty;
                ErrorDescription = string.Empty;

                if (!Controller.IsConnected)
                {
                    ErrorDescription = "Controller is not connected";
                    return Returning.Error("Controller is not connected");
                }

                var oldValue = Value;
                Value       = InternalRead();
                ValueObject = Value;

                if (!oldValue?.Equals(Value) == true)
                {
                    AddTagHistoryChange(Value, ITag.ValueChangeType.Read);
                    OnValueChangeEvent(ITag.ValueChangeType.Read);
                }

                return Returning.Success();
            });

            if (!res.Ok && _ReadOkOneShot)
            {
                _ReadOkOneShot   = false;
                ErrorCode        = "API_Read";
                ErrorDescription = string.IsNullOrEmpty(ErrorDescription) ? "Error occured to try read tag value" : ErrorDescription;
                AddEventLog("Read", true, ErrorCode + ": " + ErrorDescription);
            }
            else if(res.Ok && !_ReadOkOneShot)
            {
                _ReadOkOneShot = true;
                AddEventLog("Read", false, "Tag value read");
            }

            return res;
        }
    }

    public virtual Task<Returning> ReadAsync(CancellationToken token = default( CancellationToken )) { return Returning.TryTask(Read); }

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

        if (res.Ok)
        {
            _ReadToOkOneShot = true;
            AddEventLog("ReadTo", false, "Tag value read to expected condition which is " + res.Value);
        }
        else if (!res.Ok && _ReadToOkOneShot)
        {
            _ReadToOkOneShot = false;
            AddEventLog("ReadTo", true, "Error occured to try read tag value to expected condition");
        }

        return res;
    }

    public virtual Task<Returning<bool>> ReadToAsync(Func<T, bool> expectedCondition, TimeSpan timeout, CancellationToken token = default( CancellationToken ))
    {
        return Returning<bool>.TryTask(()=>ReadTo(expectedCondition, timeout));
    }

    #endregion


    #region Write

    public virtual Returning Write(T value)
    {
        lock ( _Lock )
        {
            var res = Returning.Try(()=>
            {
                ErrorCode        = string.Empty;
                ErrorDescription = string.Empty;

                if (!Controller.IsConnected)
                {
                    ErrorDescription = "Controller is not connected";
                    return Returning.Error("Controller is not connected");
                }

                InternalWrite(value);

                if (Value?.Equals(value)== true) return Returning.Success();

                Value       = value;
                ValueObject = Value;
                AddTagHistoryChange(Value, ITag.ValueChangeType.Write);
                OnValueChangeEvent(ITag.ValueChangeType.Write);

                return Returning.Success();
            });

            if (!res.Ok && _WrtiteOkOneShot)
            {
                _WrtiteOkOneShot = false;  
                ErrorCode        = "API_Write";
                ErrorDescription = string.IsNullOrEmpty(ErrorDescription) ? "Error occured to try write tag value" : ErrorDescription;
                AddEventLog("Write", true, ErrorCode + ": " + ErrorDescription);
              
            }
            else if(res.Ok && !_WrtiteOkOneShot)
            {
                _WrtiteOkOneShot = true;
                AddEventLog("Write", false, "Tag value write");
            }

            return res;
        }
    }

    public virtual Task<Returning> WriteAsync(T value, CancellationToken token = default( CancellationToken )) { return Returning.TryTask(()=>Write(value)); }


    public virtual Returning Write(object value) { return Returning.Try(()=>Write(( T ) Convert.ChangeType(value, typeof( T )))); }

    public virtual Task<Returning> WriteAsync(object value, CancellationToken token = default( CancellationToken )) { return Returning.TryTask(()=>Write(value)); }

    #endregion

    public virtual Returning UpdateStatus()
    {
        lock ( _Lock )
        {
            var res = Returning.Try(()=>
            {
                ErrorCode        = string.Empty;
                ErrorDescription = string.Empty;

                if (!Controller.IsConnected)
                {
                    ErrorDescription= "Controller is not connected";
                    return Returning.Error("Controller is not connected");
                }

                var (errorCode, errorDescription, exist) = InternalUpdateStatus();

                ErrorCode        = errorCode;
                ErrorDescription = errorDescription;
                Exists           = exist;

                return Returning.Success();
            });

            if (!res.Ok)
            {
                Exists           = false;
                ErrorCode        = "API_UpdateStatus";
                ErrorDescription = string.IsNullOrEmpty(ErrorDescription) ? "Error occured to try update tag status" : ErrorDescription;
                AddEventLog("UpdateStatus", true, ErrorCode + ": " + ErrorDescription);
               
            }
            else AddEventLog("UpdateStatus", false, "Tag status updated");

            return res;
        }
    }

    #endregion


    protected virtual void OnValueChangeEvent(ITag.ValueChangeType e)
    {
        ValueChangeEvent?.Invoke(this, e);
    }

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

    List<TagHistoryChangeDto> TagHistoryChanges { get; }

    int MaxEventLogQueue { get; }

    List<EventLogDto> EventLogs { get; }

    #endregion

    #region Events

    event EventHandler<ValueChangeType> ValueChangeEvent;

    #endregion

    Returning       Read();
    Task<Returning> ReadAsync(CancellationToken token = default( CancellationToken ));
    Returning       Write(object                value);
    Task<Returning> WriteAsync(object           value, CancellationToken token = default( CancellationToken ));

    public enum ValueChangeType
    {
        Read,
        Write
    }
}
