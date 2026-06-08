using UnityEngine;

public class Space : MonoBehaviour
{

    private void Awake()
    {
        
    }

    protected virtual void Reveal(Space type)
    {
        EventManager.UI.ButtonRevealEvent(type);
    }

    protected virtual void Flag(Space space)
    {
        EventManager.UI.ButtonFlagEvent(space);
    }
}
