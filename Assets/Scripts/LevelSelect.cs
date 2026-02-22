using UnityEngine;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public GameObject levelButtonPrefab;
    public Transform levelGrid;
    public LevelData[] allLevels; // Assign all 25 LevelData assets in Inspector

    private void Start()
    {
        BuildLevelGrid();
    }

    void BuildLevelGrid()
    {
        for (int i = 0; i < allLevels.Length; i++)
        {
            LevelData level = allLevels[i];
            GameObject btn = Instantiate(levelButtonPrefab, levelGrid);

            Text label = btn.GetComponentInChildren<Text>();
            label.text = $"{level.levelIndex}\n{GetStarString(level.levelIndex)}";

            Button button = btn.GetComponent<Button>();
            bool unlocked = GameManager.Instance.IsLevelUnlocked(level.levelIndex);
            button.interactable = unlocked;

            LevelData captured = level;
            button.onClick.AddListener(() => StartLevel(captured));
        }
    }

    string GetStarString(int levelIndex)
    {
        int stars = GameManager.Instance.GetStars(levelIndex);
        return stars == 0 ? "---" : new string('*', stars);
    }

    void StartLevel(LevelData level)
    {
        GameManager.Instance.CurrentLevel = level;
        GameManager.Instance.LoadScene("GameplayScene");
    }
}
