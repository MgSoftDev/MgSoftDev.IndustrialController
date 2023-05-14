using System;
using System.Threading;
using System.Threading.Tasks;
using MgSoftDev.IndustrialController.Core.Helpers;

namespace MgSoftDev.IndustrialController.Core;

public abstract class Tag< T > : BindableBase, ITag where T : IEquatable<T>
{
    #region Fields

    object _Lock=1;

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

    public virtual void Read()
    {
        lock ( _Lock )
        {
            try
            {
                var oldValue = Value;
                Value = InternalRead();

                if (!oldValue.Equals(Value))
                {
                    ValueObject = Value;
                    OnValueChangeEvent(ITag.ValueChangeType.Read);
                }
            }
            catch ( Exception )
            {
                // ignored
            }
        }
    }

    public virtual Task ReadAsync(CancellationToken token = default( CancellationToken )) { return Task.Run(Read, token); }

    public virtual bool ReadTo(Func<T, bool> expectedCondition, TimeSpan timeout)
    {
        try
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
        }
        catch ( Exception e )
        {
            // ignored
        }

        return false;
    }

    public virtual Task<bool> ReadToAsync(Func<T, bool> expectedCondition, TimeSpan timeout, CancellationToken token = default( CancellationToken ))
    {
        return Task.Run(()=>ReadTo(expectedCondition, timeout), token);
    }

    public virtual void Write(T value)
    {
        lock ( _Lock )
        {
            try
            {
                InternalWrite(value);

                if (Value.Equals(value)) return;

                Value       = value;
                ValueObject = Value;
                OnValueChangeEvent(ITag.ValueChangeType.Write);
            }
            catch ( Exception e )
            {
                // ignored
            }
        }
    }

    public virtual Task WriteAsync(T value, CancellationToken token = default( CancellationToken )) { return Task.Run(()=>Write(value), token); }


    public virtual void Write(object value)
    {
        try
        {
            Write(( T ) value);
        }
        catch ( Exception e )
        {
        }
    }

    public virtual Task WriteAsync(object value, CancellationToken token = default( CancellationToken )) { return Task.Run(()=>Write(value), token); }

    #endregion


    protected virtual void OnValueChangeEvent(ITag.ValueChangeType e) { ValueChangeEvent?.Invoke(this, e); }

    #region Abstract Methods

    public abstract T    InternalRead();
    public abstract void InternalWrite(T value);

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

    void Read();
    Task ReadAsync(CancellationToken token = default( CancellationToken ));
    void Write(object                value);
    Task WriteAsync(object           value, CancellationToken token = default( CancellationToken ));

    enum ValueChangeType
    {
        Read,
        Write
    }
}
