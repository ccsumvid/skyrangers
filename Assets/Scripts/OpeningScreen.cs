using UnityEngine;
using UnityEngine.UI;

public class OpeningScreen : MonoBehaviour
{
    public Button startButton;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        GameManager.Instance.LoadScene("BirdSelectionScene");
    }
}
