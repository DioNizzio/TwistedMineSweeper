using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InputSystem : MonoBehaviour, IPointerClickHandler
{
    public int X, Y;

    public void OnPointerClick(PointerEventData eventData)
    {
        Button button = GetComponent<Button>();
        if (!button.interactable)
            return;

        else if (eventData.button == PointerEventData.InputButton.Left)
            GameCommands.RevealTile(X, Y);

        else if (eventData.button == PointerEventData.InputButton.Right)
            GameCommands.FlagTile(X, Y);
    }
}
