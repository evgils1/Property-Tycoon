using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public List<Player> players;  // A list of all players
    public int currentPlayerIndex = 0;  // Tracks the current player's index in the list

    public List<GameObject> playerPrefabs; // Prefabs for Human and AI
    public List<Transform> spawnPoints;    // Spawn points for each player (where they'll start on the board)

    // Text assets for each player's position (this can be expanded based on your board)
    public TextAsset[] playerPositionFiles;

    internal static bool buttonClicked;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Start the game with the given number of human players
    public void StartGame(int humanPlayerCount)
    {
        players.Clear();  // Clear out previous players

        for (int i = 0; i < 6; i++)  // Maximum 6 players
        {
            GameObject playerObject;

            // Determine if this is an AI or Human player based on humanPlayerCount
            if (i < humanPlayerCount)
                playerObject = Instantiate(playerPrefabs[0], spawnPoints[i].position, Quaternion.identity); // Human
            else
                playerObject = Instantiate(playerPrefabs[1], spawnPoints[i].position, Quaternion.identity); // AI

            Player playerScript = playerObject.GetComponent<Player>();
            players.Add(playerScript);

            // Set initial position from the TextAsset if applicable
            SetPlayerPosition(playerScript, i);
        }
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
            // If AI (simple condition, assuming the last 3 players are AI)
            Debug.Log($"It's AI's turn!");
            // Handle AI's turn logic here
        }
        else
        {
            // Here you can add logic for human player’s turn (e.g., waiting for user input)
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
}
