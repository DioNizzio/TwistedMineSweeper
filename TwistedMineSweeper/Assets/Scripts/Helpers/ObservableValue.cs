using System;

public class ObservableValue<T>
{
    private T _value;

    public event Action<T> Changed;

    public T Value
    {
        get => _value;
        set
        {
            if (!Equals(_value, value))
            {
                _value = value;
                Changed?.Invoke(_value);
            }
        }
    }

    public ObservableValue(T initialValue = default)
    {
        _value = initialValue;
    }
}
