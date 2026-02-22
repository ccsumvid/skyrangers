using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("GameManager");
                _instance = go.AddComponent<GameManager>();
                // In editor tests, don't mark as DontDestroyOnLoad
                if (Application.isPlaying)
                    DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    // For test teardown only
    public static void ResetInstance()
    {
        if (_instance != null)
        {
            Object.DestroyImmediate(_instance.gameObject);
            _instance = null;
        }
    }

    private BirdData _selectedBird;
    private LevelData _currentLevel;
    private Dictionary<int, int> _levelStars = new Dictionary<int, int>();

    public BirdData SelectedBird => _selectedBird;

    public LevelData CurrentLevel
    {
        get => _currentLevel;
        set => _currentLevel = value;
    }

    public void SelectBird(BirdData bird)
    {
        _selectedBird = bird;
    }

    public int GetStars(int levelIndex)
    {
        return _levelStars.TryGetValue(levelIndex, out int stars) ? stars : 0;
    }

    public void SetStars(int levelIndex, int stars)
    {
        stars = Mathf.Clamp(stars, 0, 3);
        if (!_levelStars.ContainsKey(levelIndex) || _levelStars[levelIndex] < stars)
            _levelStars[levelIndex] = stars;
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        if (levelIndex <= 1) return true;
        return GetStars(levelIndex - 1) > 0;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
