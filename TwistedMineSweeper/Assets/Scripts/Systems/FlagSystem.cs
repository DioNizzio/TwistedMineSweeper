using UnityEngine;

public class FlagSystem
{
    private BoardState _boardState;

    public FlagSystem(BoardState boardState) =>_boardState = boardState;

    public void ChangeFlagState(int x, int y)
    {
        if (_boardState.Board.TryGetValue(new Vector2(x, y), out TileState tile) && tile.IsFlagged)
        {
            tile.IsFlagged = false;
            _boardState.FlagCount++;
        }
        else
        {
            tile.IsFlagged = true;
            _boardState.FlagCount--;
        }

        GameCommands.UIFlagTile(new TileUIFlagInfo(tile.X, tile.Y, tile.IsFlagged)); // Notify listeners of the tile flag state change
        GameCommands.FlagCountChanged(_boardState.FlagCount); // Notify listeners of the flag count change
    }
}
