using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameState _gameState;
    private BoardState _boardState;
    private BoardGenerationSystem _boardGenerationSystem;
    private RevealSystem _revealSystem;
    private LoseGameSystem _loseGameSystem;
    private FlagSystem _flagSystem;
    private WinCheckSystem _winCheckSystem;
    private bool _firstClick;

    private void Awake()
    {
        _firstClick = false;
    }

    private void Start()
    {
        _gameState = new GameState();
        _boardState = new BoardState();
        _boardGenerationSystem = new BoardGenerationSystem(_gameState, _boardState);       
        _loseGameSystem = new LoseGameSystem(_gameState, _boardState);
        _revealSystem = new RevealSystem(_boardState, _loseGameSystem);
        _flagSystem = new FlagSystem(_boardState);
        _winCheckSystem = new WinCheckSystem(_boardState);
    }

    private void OnEnable()
    {
        GameCommands.GameOver += GameOver;
        GameCommands.OnRevealTile += ButtonClicked;
        GameCommands.OnFlagTile += TriggeredFlag;
    }

    private void OnDisable()
    {
        GameCommands.GameOver -= GameOver;
        GameCommands.OnRevealTile -= ButtonClicked;
        GameCommands.OnFlagTile -= TriggeredFlag;
    }

    // private void GenerateSeed(GameState gameState) => gameState.CurrentSeed = Random.Range(0, int.MaxValue); // Generate Seed

    public void ButtonClicked(RevealTileCommand command)
    {
        if (!_firstClick) // If first click, generate seed and board
        {
            //GenerateSeed(_gameState);
            _boardGenerationSystem.GenerateBoard();

            _firstClick = true;
        }

        _revealSystem.RevealTile(command.X, command.Y);
        _winCheckSystem.CheckSpacesRevealedIsZero();
    }

    public void TriggeredFlag(ToggleFlagCommand command)
    {
        _flagSystem.ChangeFlagState(command.X, command.Y);
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");
    }
}
