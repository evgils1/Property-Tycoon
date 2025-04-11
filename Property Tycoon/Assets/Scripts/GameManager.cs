using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;  // Singleton instance

    // Player-related variables
    public List<Player> players = new List<Player>();  // Holds references to players
    public int currentPlayerIndex = 0;  // Tracks the current player's index in the list

    // Prefabs and spawn points for the players
    public List<GameObject> playerPrefabs;  // Prefabs for Human and AI Players
    public List<Transform> spawnPoints;     // Spawn points for players (where they'll start on the board)

    // Text assets for each player's position (this can be expanded based on your board)
    public TextAsset[] playerPositionFiles;

    internal static bool buttonClicked;

    private string selectedDifficulty = "Easy";  // Default difficulty

    // Ensure only one instance of the GameManager exists
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Start the game with the given number of human players and selected difficulty
    public void StartGame(int humanPlayerCount, string difficulty)
    {
        selectedDifficulty = difficulty;  // Store the selected difficulty
        players.Clear();  // Clear out previous players

        for (int i = 0; i < 6; i++)  // Maximum 6 players
        {
            GameObject playerObject;

            // Determine if this is an AI or Human player based on the selected human player count
            if (i < humanPlayerCount)
                playerObject = Instantiate(playerPrefabs[0], spawnPoints[i].position, Quaternion.identity); // Human
            else
                playerObject = Instantiate(playerPrefabs[1], spawnPoints[i].position, Quaternion.identity); // AI

            Player playerScript = playerObject.GetComponent<Player>();
            players.Add(playerScript);

            // Set initial position from the TextAsset if applicable
            SetPlayerPosition(playerScript, i);
        }

        // Adjust the AI difficulty
        AdjustAIDifficulty(selectedDifficulty);
    }

    // Get the current player
    public Player GetCurrentPlayer()
    {
        return players[currentPlayerIndex];  // Returns the current player based on the index
    }

    // Move to the next player's turn
    public void NextTurn()
    {
        currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;  // Move to next player

        Player currentPlayer = players[currentPlayerIndex];

        if (currentPlayerIndex >= players.Count - 3)  // Check if the player is AI or human
        {
            // If AI (assuming the last 3 players are AI)
            Debug.Log($"It's AI's turn!");
            // Handle AI's turn logic here (like automating the dice roll or AI actions based on difficulty)
        }
        else
        {
            // Handle human player's turn (waiting for user input, etc.)
            Debug.Log($"It's {currentPlayer.name}'s turn!");
        }
    }

    // Set player position from a file (or other logic)
    public void SetPlayerPosition(Player player, int position)
    {
        int playerIndex = players.IndexOf(player);

        if (playerIndex >= 0 && playerIndex < playerPositionFiles.Length)
        {
            // Set the player's position from the TextAsset (could be used for saved positions)
            string positionText = playerPositionFiles[playerIndex].text.Trim();
            int newPosition = int.Parse(positionText);
            player.currentPosition = newPosition;
        }
        else
        {
            Debug.LogError("Player position file is missing or invalid.");
        }
    }

    // Adjust AI behavior based on difficulty
    private void AdjustAIDifficulty(string difficulty)
    {
        switch (difficulty)
        {
            case "Easy":
                // Adjust AI to be easy (e.g., slower, more predictable)
                Debug.Log("AI set to Easy mode");
                break;
            case "Medium":
                // Adjust AI to be medium (e.g., moderately skilled)
                Debug.Log("AI set to Medium mode");
                break;
            case "Hard":
                // Adjust AI to be hard (e.g., more aggressive, faster)
                Debug.Log("AI set to Hard mode");
                break;
            default:
                Debug.LogError("Unknown difficulty level");
                break;
        }
    }
}
