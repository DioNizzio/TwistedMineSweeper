using UnityEngine;

public class FlagSystem
{
    private BoardState _boardState;

    public FlagSystem(BoardState boardState) =>_boardState = boardState;

    public void ChangeFlagState(int x, int y)
    {
        if (_boardState.Board.TryGetValue(new Vector2(x, y), out TileState tile) && tile.IsFlagged)
            tile.IsFlagged = false;
        else
            tile.IsFlagged = true;

        GameCommands.FlagTile(tile); // Notify listeners of the tile flag state change
    }
}
