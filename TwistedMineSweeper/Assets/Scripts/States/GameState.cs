public class GameState
{
    private int _timer = 0;
    private const int _currentSeed = 12345;
    private bool _isGameOver = false;

    public int Timer { get { return _timer; } set { _timer = value; } }
    public bool IsGameOver { get { return _isGameOver; } set { _isGameOver = value; } }

    //public int CurrentSeed { get { return _currentSeed; } set { _currentSeed = value; } }
    public int CurrentSeed { get { return _currentSeed; } }
}
