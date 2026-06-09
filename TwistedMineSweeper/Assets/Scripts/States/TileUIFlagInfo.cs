public class TileUIFlagInfo
{
    private int _x, _y;
    private bool _isFlagged;

    public int X => _x;
    public int Y => _y;
    public bool IsFlagged => _isFlagged;

    public TileUIFlagInfo(int x, int y, bool isFlagged)
    {
        _x = x;
        _y = y;
        _isFlagged = isFlagged;
    }
}
