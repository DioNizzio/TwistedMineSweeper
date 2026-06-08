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
            _boardState.Board[bombLocation].IsRevealed = true;
        }
        // Trigger Game Over event
    }
}
