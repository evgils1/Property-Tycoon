using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    // Reference to the buttons for selecting the number of human players
    public Button onePlayerButton;
    public Button twoPlayerButton;
    public Button threePlayerButton;
    public Button fourPlayerButton;
    public Button fivePlayerButton;

    // Reference to the difficulty buttons
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    private int selectedHumanPlayerCount = 1; // Default to 1 human player
    private string selectedDifficulty = "Easy"; // Default difficulty

    // Start is called before the first frame update
    void Start()
    {
        // Set up button click listeners for player count
        onePlayerButton.onClick.AddListener(() => StartGame(1));
        twoPlayerButton.onClick.AddListener(() => StartGame(2));
        threePlayerButton.onClick.AddListener(() => StartGame(3));
        fourPlayerButton.onClick.AddListener(() => StartGame(4));
        fivePlayerButton.onClick.AddListener(() => StartGame(5));

        // Set up button click listeners for difficulty level
        easyButton.onClick.AddListener(() => SelectDifficulty("Easy"));
        mediumButton.onClick.AddListener(() => SelectDifficulty("Medium"));
        hardButton.onClick.AddListener(() => SelectDifficulty("Hard"));
    }

    // This method is called when a button is clicked for the number of human players
    public void StartGame(int humanPlayerCount)
    {
        selectedHumanPlayerCount = humanPlayerCount;  // Store the selected human player count
        GameManager.instance.StartGame(selectedHumanPlayerCount, selectedDifficulty);  // Pass to GameManager
    }

    // This method is called when a difficulty button is clicked
    private void SelectDifficulty(string difficulty)
    {
        selectedDifficulty = difficulty;  // Store the selected difficulty
    }
}
