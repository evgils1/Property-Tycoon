using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public List<Player> players;  // A list of all players
    public int currentPlayerIndex = 0;  // Tracks the current player's index in the list

    // Text assets for each player's position
    public TextAsset[] playerPositionFiles;
    internal static bool buttonClicked;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public Player GetCurrentPlayer()
    {
        return players[currentPlayerIndex];
    }

    public void NextTurn()
    {
        currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;  // Move to next player
    }

    public void SetPlayerPosition(Player player, int position)
    {
        // Find the index of the player in the list
        int playerIndex = players.IndexOf(player);
        
        if (playerIndex >= 0 && playerIndex < playerPositionFiles.Length)
        {
            // Set the player's position from the TextAsset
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
