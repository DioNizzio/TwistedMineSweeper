using System;

public class TileState
{
    private int _x, _y, _number;
    private bool _isRevealed, _isFlagged, _isBomb = false, _isEmpty = false, _isNumbered = false;

    public int X { get { return _x; } set { _x = value; } }
    public int Y { get { return _y; } set { _y = value; } }
    public int Number { get { return _number; } set { _number = value; } }
    public bool IsRevealed { get { return _isRevealed; } set { _isRevealed = value; } }
    public bool IsFlagged { get { return _isFlagged; } set { _isFlagged = value; } }
    public bool IsBomb { get { return _isBomb; } set { _isBomb = value; } }
    public bool IsEmpty { get { return _isEmpty; } set { _isEmpty = value; } }
    public bool IsNumbered { get { return _isNumbered; } set { _isNumbered = value; } }
}
