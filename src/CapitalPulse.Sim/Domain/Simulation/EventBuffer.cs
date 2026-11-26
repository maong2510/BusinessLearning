namespace CapitalPulse.Sim.Domain.Simulation;

/// <summary>
/// Bo dem su kien cua 1 tick (04_technical_architecture_spec.md Sec 3.2/20.3 "EventBuffer"): Kernel xoa o dau
/// moi tick (<see cref="Clear"/>), cac <see cref="ISimSystem"/> <see cref="Append"/> trong tick qua <c>WorldState.Events</c>
/// (Kernel cai buffer vao state khi khoi tao); <c>Kernel.LastTickEvents</c> doc lai. Khong thread-safe (Sim don luong).
/// Thu tu = thu tu Append (tat dinh vi pipeline co thu tu co dinh). Noi dung hop le toi lan <c>AdvanceTick()</c> ke tiep.
/// </summary>
public sealed class EventBuffer : IReadOnlyList<SimEvent>
{
    private SimEvent[] _items = new SimEvent[16];
    private int _count;

    public int Count => _count;

    public SimEvent this[int index]
    {
        get
        {
            if ((uint)index >= (uint)_count) throw new ArgumentOutOfRangeException(nameof(index));
            return _items[index];
        }
    }

    public void Append(in SimEvent e)
    {
        if (_count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[_count++] = e;
    }

    public void Clear() => _count = 0;

    public ReadOnlySpan<SimEvent> AsSpan() => new(_items, 0, _count);

    public IEnumerator<SimEvent> GetEnumerator()
    {
        for (int i = 0; i < _count; i++) yield return _items[i];
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
