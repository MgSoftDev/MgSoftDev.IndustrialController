using System;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.Returning;
using MgSoftDev.IndustrialController.Core.Helpers;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Tag< T > : BindableBase, ITag where T : IEquatable<T>
{
    #region Fields

    object _Lock = 1;

    #endregion

    #region Properties

    public  Controller Controller { get; protected set; }
    private T          _Value;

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

    #endregion

    #region Events

    public event EventHandler<ITag.ValueChangeType> ValueChangeEvent;

    #endregion

    #region Methods

    #region Virtual Methods

    public virtual Returning.Returning Read()
    {
        lock ( _Lock )
        {
           return Returning.Returning.Try(()=>
            {
                var oldValue = Value;
                Value       = InternalRead();
                ValueObject = Value;

                if (!oldValue.Equals(Value))
                {
                    OnValueChangeEvent(ITag.ValueChangeType.Read);
                }
            });
        }
    }

    public virtual ReturningAsync ReadAsync(CancellationToken token = default( CancellationToken )) { return Returning.Returning.TryTask(Read); }

    public virtual Returning<bool> ReadTo(Func<T, bool> expectedCondition, TimeSpan timeout)
    {
        return Returning<bool>.Try(()=>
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
    }

    public virtual ReturningAsync<bool> ReadToAsync(Func<T, bool> expectedCondition, TimeSpan timeout, CancellationToken token = default( CancellationToken ))
    {
        return Returning.Returning<bool>.TryTask(()=>ReadTo(expectedCondition, timeout));
    }

    public virtual Returning.Returning Write(T value)
    {
        lock ( _Lock )
        {
            return Returning.Returning.Try(()=>
            {
                InternalWrite(value);

                if (Value.Equals(value)) return;

                Value       = value;
                ValueObject = Value;
                OnValueChangeEvent(ITag.ValueChangeType.Write);
            });
        }
    }

    public virtual ReturningAsync WriteAsync(T value, CancellationToken token = default( CancellationToken )) { return Returning.Returning.TryTask(()=>Write(value)); }


    public virtual Returning.Returning Write(object value) { return Returning.Returning.Try(()=>Write(( T ) value)); }

    public virtual ReturningAsync WriteAsync(object value, CancellationToken token = default( CancellationToken )) { return Returning.Returning.TryTask(()=>Write(value)); }

    #endregion


    protected virtual void OnValueChangeEvent(ITag.ValueChangeType e) { ValueChangeEvent?.Invoke(this, e); }

    #region Abstract Methods

    protected abstract T    InternalRead();
    protected abstract void InternalWrite(T value);

    #endregion

    #endregion
}

public interface ITag
{
    #region Properties

    Controller Controller  { get; }
    object     ValueObject { get; }

    #endregion

    #region Events

    event EventHandler<ValueChangeType> ValueChangeEvent;

    #endregion

    Returning.Returning Read();
    ReturningAsync      ReadAsync(CancellationToken token = default( CancellationToken ));
    Returning.Returning Write(object                value);
    ReturningAsync      WriteAsync(object           value, CancellationToken token = default( CancellationToken ));

    enum ValueChangeType
    {
        Read,
        Write
    }
}
