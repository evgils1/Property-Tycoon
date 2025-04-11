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

    // Start is called before the first frame update
    void Start()
    {
        // Set up button click listeners
        onePlayerButton.onClick.AddListener(() => StartGame(1));
        twoPlayerButton.onClick.AddListener(() => StartGame(2));
        threePlayerButton.onClick.AddListener(() => StartGame(3));
        fourPlayerButton.onClick.AddListener(() => StartGame(4));
        fivePlayerButton.onClick.AddListener(() => StartGame(5));
    }

    // This method is called when a button is clicked
    public void StartGame(int humanPlayerCount)
    {
        // Pass the selected number of human players to the GameManager
        GameManager.instance.StartGame(humanPlayerCount);
    }
}
