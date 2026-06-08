using System;

public static class EventManager
{
    public static class Game 
    {
        public static event Action GameOver;
        public static void GameOverEvent() => GameOver?.Invoke();

        public static event Action InitGame;
        public static void InitGameEvent() => InitGame?.Invoke();

        public static event Action CheckConnectedEmptySpaces;
        public static void CheckConnectedEmptySpacesEvent() => CheckConnectedEmptySpaces?.Invoke();
    }   

    public static class UI
    {
        public static event Action<Space> ButtonReveal;
        public static void ButtonRevealEvent(Space type) => ButtonReveal?.Invoke(type);

        public static event Action<Space> ButtonFlag;
        public static void ButtonFlagEvent(Space space) => ButtonFlag?.Invoke(space);
    }
}
