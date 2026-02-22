using UnityEngine;
using UnityEngine.UI;

public class BirdSelection : MonoBehaviour
{
    public GameObject birdButtonPrefab;
    public Transform birdSelectionContainer;
    public BirdData[] availableBirds; // Assign Eagle, Hummingbird, Owl in Inspector

    private void Start()
    {
        DisplayBirds();
    }

    void DisplayBirds()
    {
        foreach (BirdData bird in availableBirds)
        {
            GameObject birdButton = Instantiate(birdButtonPrefab, birdSelectionContainer);
            birdButton.GetComponentInChildren<Text>().text = bird.birdName;

            BirdData capturedBird = bird; // capture for closure
            birdButton.GetComponent<Button>().onClick.AddListener(() => SelectBird(capturedBird));
        }
    }

    void SelectBird(BirdData bird)
    {
        GameManager.Instance.SelectBird(bird);
        GameManager.Instance.LoadScene("LevelSelectScene");
    }
}
