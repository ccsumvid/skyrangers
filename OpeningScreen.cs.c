// path/to/OpeningScreen.cs
using UnityEngine;
using UnityEngine.UI;

public class OpeningScreen : MonoBehaviour
{
    public GameObject startButton; // Reference to the start button

    private void Start()
    {
        startButton.GetComponent<Button>().onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        // Load the Bird Selection scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("BirdSelectionScene");
    }
}