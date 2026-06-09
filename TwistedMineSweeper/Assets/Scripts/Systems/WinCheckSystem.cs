using UnityEngine;

public class WinCheckSystem
{
    private BoardState _boardState;
    private int _totalTilesWithoutBombs = 71;

    public WinCheckSystem(BoardState boardState)
    {
        _boardState = boardState;
    }

    public void CheckSpacesRevealedIsZero()
    {
        if (_boardState.SpacesRevealed == _totalTilesWithoutBombs)
        {
            GameCommands.GameWonEvent();
        }
    }
}
