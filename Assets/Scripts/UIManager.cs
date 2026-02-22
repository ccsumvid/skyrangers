using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance => _instance;

    [Header("HUD")]
    public Slider hpBar;
    public Text hpText;

    [Header("Win Screen")]
    public GameObject winPanel;
    public Text starsText;
    public Button nextLevelButton;
    public Button levelSelectButton;

    [Header("Fail Screen")]
    public GameObject failPanel;
    public Button retryButton;
    public Button failLevelSelectButton;

    private PlayerController _player;
    private BirdData _birdData;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _player = FindObjectOfType<PlayerController>();
        _birdData = GameManager.Instance.SelectedBird;

        winPanel.SetActive(false);
        failPanel.SetActive(false);

        nextLevelButton.onClick.AddListener(GoToNextLevel);
        levelSelectButton.onClick.AddListener(GoToLevelSelect);
        retryButton.onClick.AddListener(RetryLevel);
        failLevelSelectButton.onClick.AddListener(GoToLevelSelect);
    }

    private void Update()
    {
        if (_player == null || _birdData == null) return;
        float hpPercent = (float)_player.CurrentHP / _birdData.maxHP;
        hpBar.value = hpPercent;
        hpText.text = $"{_player.CurrentHP}/{_birdData.maxHP}";
    }

    public void ShowWinScreen(int stars)
    {
        Time.timeScale = 0f;
        winPanel.SetActive(true);
        starsText.text = new string('*', stars) + new string('-', 3 - stars);
    }

    public void ShowFailScreen()
    {
        Time.timeScale = 0f;
        failPanel.SetActive(true);
    }

    void GoToNextLevel()
    {
        Time.timeScale = 1f;
        int next = GameManager.Instance.CurrentLevel.levelIndex + 1;
        if (next > 25)
        {
            GoToLevelSelect();
            return;
        }
        // Reload same scene — LevelManager will pick up the new CurrentLevel
        // For now, go back to level select to pick next level
        GoToLevelSelect();
    }

    void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadScene("LevelSelectScene");
    }

    void RetryLevel()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadScene("GameplayScene");
    }
}
