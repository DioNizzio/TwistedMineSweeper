using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    private void Awake()
    {

    }

    private void OnEnable()
    {
        GameCommands.OnTileStateChanged += UpdateTileUI;
        GameCommands.OnTileFlagged += UpdateTileFlagUI;
    }
    private void OnDisable()
    {
        GameCommands.OnTileStateChanged -= UpdateTileUI;
        GameCommands.OnTileFlagged -= UpdateTileFlagUI;
    }

    private void UpdateTileUI(TileState tile)
    {

    }

    private void UpdateTileFlagUI(TileState tile)
    {

    }
}
