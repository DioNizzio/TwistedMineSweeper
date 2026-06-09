using System;

public static class GameCommands
{
    public static event Action GameOver;
    public static void GameOverEvent() => GameOver?.Invoke();

    public static event Action GameWon;
    public static void GameWonEvent() => GameWon?.Invoke();

    public static event Action<RevealTileCommand> OnRevealTile;
    public static void RevealTile(int x, int y) => OnRevealTile?.Invoke(new RevealTileCommand(x, y));

    public static event Action<ToggleFlagCommand> OnFlagTile;
    public static void FlagTile(int x, int y) => OnFlagTile?.Invoke(new ToggleFlagCommand(x, y));

    public static event Action<TileUiInfo> OnTileStateChanged;

    public static void UpdateTile(TileUiInfo tileInfo) => OnTileStateChanged?.Invoke(tileInfo);

    public static event Action<TileUIFlagInfo> OnTileFlagged;
    public static void UIFlagTile(TileUIFlagInfo tileInfo) => OnTileFlagged?.Invoke(tileInfo);

    public static event Action<int> OnFlagCountChanged;
    public static void FlagCountChanged(int count) => OnFlagCountChanged?.Invoke(count);

    public static event Action<int> OnTimerChanged;
    public static void TimerChanged(int time) => OnTimerChanged?.Invoke(time);
}