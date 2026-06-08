using UnityEngine;

public class EmptySpace : Space
{
    protected void Reveal()
    {        
        EventManager.Game.CheckConnectedEmptySpacesEvent();
        base.Reveal(this);
    }
}
