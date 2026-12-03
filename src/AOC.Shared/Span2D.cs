namespace AOC.Shared;

public ref struct Span2D<T>
{
    public readonly int Width => _width;
    public readonly int Height => _span.Length / _width;

    private readonly Span<T> _span;
    private readonly int _width;

    public Span2D(Span<T> span, int width)
    {
        _span = span;
        _width = width;
    }

    public readonly ref T this[int x, int y] => ref _span[y * _width + x];
}
