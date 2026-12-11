using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameBehavior : MonoBehaviour
{
    public TextMeshProUGUI HealthText, ItemText, ProgressText;

    private int _itemsCollected = 0;
    private int _playerHP = 5;

    private string _ItemBaseText;
    private string _HealthBaseText;
    public int MaxItems = 2;

    public Button WinButton;
    public Button LoseButton;

    public string gameSceneName = "TitleScreen";

    public void Start()
    {
        _ItemBaseText = ItemText.text;

        UpdateText(ItemText, _ItemBaseText, _itemsCollected);
        _HealthBaseText = HealthText.text;
        UpdateText(HealthText, _HealthBaseText, _playerHP);
    }
    public int Items
    {
        get{ return _itemsCollected;}
        set { _itemsCollected = value;
        UpdateText(ItemText, _ItemBaseText, Items);
            if (_itemsCollected >= MaxItems)
            {
                ProgressText.text = "You've found all the items!";
                WinButton.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                ProgressText.text = "Item found, only " +
                (MaxItems - _itemsCollected) + " more to go!";
            }
            Debug.LogFormat("Items: {0}", _itemsCollected);
        }
    }
    public int HP
    {
        get
        {
            return _playerHP;
        }
        set
        {
            _playerHP = value;
            UpdateText(HealthText, _HealthBaseText, HP);
            if (_playerHP <= 0)
            {
                ProgressText.text = "You suck!";
                LoseButton.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    void UpdateText(TextMeshProUGUI whichText, string baseText, int value)
    {
        whichText.text = baseText+ value;
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }

    public void WinGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
