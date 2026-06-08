public class GameState
{
    private ObservableValue<int> _timer = new ObservableValue<int>(0);
    private ObservableValue<int> _flagCount = new ObservableValue<int>(10);
    private const int _currentSeed = 12345;
    private bool _isGameOver = false;

    public ObservableValue<int> Timer { get { return _timer; } set { _timer = value; } }
    public ObservableValue<int> FlagCount { get { return _flagCount; } set { _flagCount = value; } }
    public bool IsGameOver { get { return _isGameOver; } set { _isGameOver = value; } }

    //public int CurrentSeed { get { return _currentSeed; } set { _currentSeed = value; } }
    public int CurrentSeed { get { return _currentSeed; } }
}
