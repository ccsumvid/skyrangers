// path/to/BirdSelection.cs
using UnityEngine;
using UnityEngine.UI;

public class BirdSelection : MonoBehaviour
{
    public GameObject birdButtonPrefab; // Prefab for bird buttons
    public Transform birdSelectionContainer; // Parent object for bird buttons

    private void Start()
    {
        DisplayBirds();
    }

    void DisplayBirds()
    {
        Bird[] birds = new Bird[]
        {
            new Bird("Eagle", "Dive Attack"),
            new Bird("Hummingbird", "Speed Boost"),
            new Bird("Owl", "Stealth Mode"),
            // ... add more birds ...
        };

        foreach (Bird bird in birds)
        {
            GameObject birdButton = Instantiate(birdButtonPrefab, birdSelectionContainer);
            birdButton.GetComponentInChildren<Text>().text = bird.Name;
            birdButton.GetComponent<Button>().onClick.AddListener(() => SelectBird(bird));
        }
    }

    void SelectBird(Bird bird)
    {
        Debug.Log($"Selected bird: {bird.Name} with ability: {bird.Ability}");
        // ... transition to the game ...
    }
}

[System.Serializable]
public class Bird
{
    public string Name;
    public string Ability;

    public Bird(string name, string ability)
    {
        Name = name;
        Ability = ability;
    }
}