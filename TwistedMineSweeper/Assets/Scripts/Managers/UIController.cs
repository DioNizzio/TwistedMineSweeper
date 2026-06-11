using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private List<Button> _buttons;
    [SerializeField] private TMP_Text _flagCountText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private Sprite _bombSprite;
    [SerializeField] private Sprite _flagSprite;
    [SerializeField] private Sprite _defaultSprite;
    private Dictionary<Vector2Int, Button> _tileButtons;
    private int _size = 9;

    private void Awake()
    {
        _tileButtons = new Dictionary<Vector2Int, Button>();
        _defaultSprite = _buttons[0].image.sprite;
        InitializeDictionary();
    }

    private void OnEnable()
    {
        GameCommands.GameOver += DeactivateButtons;
        GameCommands.GameWon += DeactivateButtons;
        GameCommands.OnTileStateChanged += UpdateTileUI;
        GameCommands.OnTileFlagged += UpdateTileFlagUI;
        GameCommands.OnFlagCountChanged += UpdateFlagCountText;
        GameCommands.OnTimerChanged += UpdateTimerText;
    }


    private void OnDisable()
    {
        GameCommands.GameOver -= DeactivateButtons;
        GameCommands.GameWon -= DeactivateButtons;
        GameCommands.OnTileStateChanged -= UpdateTileUI;
        GameCommands.OnTileFlagged -= UpdateTileFlagUI;
        GameCommands.OnFlagCountChanged -= UpdateFlagCountText;
        GameCommands.OnTimerChanged -= UpdateTimerText;
    }

    private void InitializeDictionary()
    {
        for (int i = 0; i < _size; i++)
        {
            for(int j = 0; j < _size; j++)
            {
                int index = i * _size + j;

                Vector2Int pos = new Vector2Int(i, j);
                _tileButtons.Add(pos, _buttons[index]);
            }
        }
    }

    private void UpdateTileUI(TileUiInfo tile)
    {        
        Button button = _tileButtons[new Vector2Int(tile.X, tile.Y)];

        if (tile.IsBomb)
            button.image.sprite = _bombSprite;
        else if (tile.IsNumbered)
            button.GetComponentInChildren<TMP_Text>().text = tile.Number.ToString();

        button.interactable = false;
        button.image.color = Color.white;
    }

    private void UpdateTileFlagUI(TileUIFlagInfo tile)
    {
        Button button = _tileButtons[new Vector2Int(tile.X, tile.Y)];
        
        if (tile.IsFlagged)
        {
            button.image.sprite = _flagSprite;
            button.image.color = Color.white;
        }
        else
        {
            button.image.sprite = _defaultSprite;
            button.image.color = Color.grey;
        }
    }

    private void UpdateFlagCountText(int count)
    {
        _flagCountText.text = count.ToString();
    }

    private void UpdateTimerText(int time)
    {
        _timerText.text = time.ToString();
    }

    private void DeactivateButtons()
    {
        foreach (var button in _tileButtons.Values)
            button.interactable = false;
    }
}