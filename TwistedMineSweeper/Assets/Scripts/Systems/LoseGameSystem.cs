using UnityEngine;

public class LoseGameSystem
{
    private GameState _gameState;
    private BoardState _boardState;

    public LoseGameSystem(GameState gameState, BoardState boardState)
    {
        _gameState = gameState;
        _boardState = boardState;
    }

    public void LoseGame()
    {
        foreach(var bombLocation in _boardState.BombLocations)
        {
            TileState tile = _boardState.Board[bombLocation];
            tile.IsRevealed = true;
            GameCommands.UpdateTile(new TileUiInfo(tile.X, tile.Y, tile.Number, tile.IsBomb, tile.IsEmpty, tile.IsNumbered)); // Notify listeners of the tile state change
        }
        _gameState.IsGameOver = true;
        GameCommands.GameOverEvent(); // Notify listeners that the game is over
    }
}
