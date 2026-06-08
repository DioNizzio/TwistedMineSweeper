using UnityEngine;

public class BombSpace : Space
{
    protected void Reveal()
    {
        base.Reveal(this);
        EventManager.Game.GameOverEvent();
    }
}
