public class TileUiInfo
{
    private int _x, _y, _number;
    private bool _isBomb, _isEmpty, _isNumbered;

    public int X => _x;
    public int Y => _y;
    public int Number => _number;
    public bool IsBomb => _isBomb;
    public bool IsEmpty => _isEmpty;
    public bool IsNumbered => _isNumbered;

    public TileUiInfo(int x, int y, int number, bool isBomb, bool isEmpty, bool isNumbered)
    {
        _x = x;
        _y = y;
        _number = number;
        _isBomb = isBomb;
        _isEmpty = isEmpty;
        _isNumbered = isNumbered;
    }
}
