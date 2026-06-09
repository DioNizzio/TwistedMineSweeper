using UnityEngine;

public class RevealSystem
{
    private BoardState _boardState;
    private LoseGameSystem _loseGameSystem;

    public RevealSystem(BoardState boardState, LoseGameSystem loseGameSystem)
    {
        _boardState = boardState;
        _loseGameSystem = loseGameSystem;
    }

    public void RevealTile(int x, int y)
    {
        TileState tile = _boardState.Board[new(x, y)];
        tile.IsRevealed = true;
        GameCommands.UpdateTile(new TileUiInfo(tile.X, tile.Y, tile.Number, tile.IsBomb, tile.IsEmpty, tile.IsNumbered)); // Notify listeners of the tile state change
        _boardState.SpacesRevealed++;

        if (tile.IsBomb)
            _loseGameSystem.LoseGame();
        else if (tile.IsEmpty)
            TriggerEmptyTilesChain(x, y);
    }

    private void TriggerEmptyTilesChain(int x, int y)
    {
        foreach (var dir in NeighbourGridDirections.AllNeighbors)
        {
            Vector2 neighbourPos = new(x + dir.x, y + dir.y);

            if (neighbourPos.x < 0 || neighbourPos.x > _boardState.Size || neighbourPos.y < 0 || neighbourPos.y > _boardState.Size || _boardState.Board.TryGetValue(neighbourPos, out TileState tile) && tile.IsRevealed)
                continue;

            else if (_boardState.Board.TryGetValue(neighbourPos, out tile) && tile.IsNumbered)
                RevealTile((int)neighbourPos.x, (int)neighbourPos.y);

            else if (_boardState.Board.TryGetValue(neighbourPos, out tile) && tile.IsEmpty)
                RevealTile((int)neighbourPos.x, (int)neighbourPos.y);
        }
    }
}