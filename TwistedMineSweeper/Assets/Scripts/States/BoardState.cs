using System.Collections.Generic;
using UnityEngine;

public class BoardState
{
    private Dictionary<Vector2, TileState> _board = new Dictionary<Vector2, TileState>();
    private Vector2[] _bombLocations = new Vector2[10];
    private int _flagCount = 10;
    const int _size = 9, _bombCount = 10;
    int _spacesRevealed = 0;

    public Dictionary<Vector2, TileState> Board { get { return _board; } set{ _board = value; }}
    public Vector2[] BombLocations { get { return _bombLocations; } set { _bombLocations = value; } }
    public int FlagCount { get { return _flagCount; } set { _flagCount = value; } }
    public int Size { get { return _size; } }
    public int BombCount { get { return _bombCount; } }
    public int SpacesRevealed { get { return _spacesRevealed; } set { _spacesRevealed = value; } }
}
