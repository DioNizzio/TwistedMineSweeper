using UnityEngine;
using Random = System.Random;

public class BoardGenerationSystem
{
    private GameState _gameState;
    private BoardState _boardState;

    public BoardGenerationSystem(GameState gameState, BoardState boardState)
    {
        _gameState = gameState;
        _boardState = boardState;
    }

    public void GenerateBoard()
    {
        GenerateEmptyBoard();
        GenerateBombs();
        AssignTiles();
        DebugBoard();
    }

    private void GenerateEmptyBoard()
    {
        for (int x = 0; x < _boardState.Size; x++)
        {
            for (int y = 0; y < _boardState.Size; y++)
            {
                TileState tile = new TileState { X = x, Y = y };
                _boardState.Board[new Vector2(x, y)] = tile;
            }
        }
    }

    private void GenerateBombs()
    {
        Random rng = new Random(_gameState.CurrentSeed);

        for (int i = 0; i < _boardState.BombCount-1; i++)
        {
            int x = rng.Next(0, _boardState.Size);
            int y = rng.Next(0, _boardState.Size);

            if (_boardState.Board.TryGetValue(new Vector2(x, y), out TileState tile) && tile.IsBomb)
                i--;
            else
            {
                _boardState.Board[new Vector2(x, y)].IsBomb = true;
                _boardState.BombLocations[i] = new Vector2(x, y);
            }
        }
    }

    private void AssignTiles()
    {
        foreach (var tile in _boardState.Board)
        {
            if (tile.Value.IsBomb)
                continue;
            else
            {
                tile.Value.Number = CalculateNumber(tile.Value.X, tile.Value.Y);

                if (tile.Value.Number == 0)
                    tile.Value.IsEmpty = true;
                else 
                    tile.Value.IsNumbered = true;
            }
        }
    }

    private int CalculateNumber(int x, int y)
    {
        int count = 0;
        foreach (var dir in NeighbourGridDirections.AllNeighbors)
        {
            Vector2 neighbourPos = new Vector2(x + dir.x, y + dir.y);

            if (_boardState.Board.TryGetValue(neighbourPos, out TileState tile) && tile.IsBomb)
            {
                count++;
            }
        }
        return count;
    }

    private void DebugBoard()
    {
        foreach (var tile in _boardState.Board)
            Debug.Log("(" + tile.Value.X + "," + tile.Value.Y + ") is bomb?" + tile.Value.IsBomb + " and has number: " + tile.Value.Number + " | ");
    }
}
