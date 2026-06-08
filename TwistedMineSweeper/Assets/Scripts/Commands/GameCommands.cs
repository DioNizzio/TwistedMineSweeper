using System;

public static class GameCommands
{
    public static event Action GameOver;
    public static void GameOverEvent() => GameOver?.Invoke();

    public static event Action<RevealTileCommand> OnRevealTile;
    public static void RevealTile(int x, int y) => OnRevealTile?.Invoke(new RevealTileCommand(x, y));

    public static event Action<ToggleFlagCommand> OnFlagTile;
    public static void FlagTile(int x, int y) => OnFlagTile?.Invoke(new ToggleFlagCommand(x, y));

    public static event Action<TileState> OnTileStateChanged;

    public static void UpdateTile(TileState tileState) => OnTileStateChanged?.Invoke(tileState);

    public static event Action<TileState> OnTileFlagged;
    public static void FlagTile(TileState tileState) => OnTileFlagged?.Invoke(tileState);
}