namespace Ome.Engine.Natives;

/// <summary>
/// One of native's ten integer queues (3.37C's constructor 0x4053e0, 4.24J's int_queue_construct@0x4074c0): values are
/// added at the end and taken from the front, and a second reading position goes over them without taking any. Taking a
/// value the reading position still stood on moves that position along, so it is never before the front.
/// </summary>
internal sealed class IntQueue
{
    private const int Growth = 0x100;   // native's capacity at first, and what it grows by

    private readonly List<int> _values = new(Growth);
    private int _front, _reading;

    public int Count => _values.Count - _front;

    public void Enqueue(int value)
    {
        if (_front >= Growth && _values.Count == _values.Capacity)
        {
            _values.RemoveRange(0, _front);
            _reading -= _front;
            _front = 0;
        }
        _values.Add(value);
    }

    public bool TryDequeue(out int value)
    {
        value = 0;
        if (_front >= _values.Count) return false;
        value = _values[_front++];
        _reading = Math.Max(_reading, _front);
        return true;
    }

    public void Rewind() => _reading = _front;

    public bool TryRead(out int value)
    {
        value = 0;
        if (_reading >= _values.Count) return false;
        value = _values[_reading++];
        return true;
    }
}
