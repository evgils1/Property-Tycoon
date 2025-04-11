// PlayerTurns.cs
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerTurns : MonoBehaviour
{
    public GameObject[] players; // Always assign like playerOne, playerTwo, playerThree, playerFour, playerFive

    [HideInInspector]
    public int playersArrayPosition = 0;
    public TextMeshProUGUI playerTurnText;

    void Start()
    {
        playerTurnText.text = "Player One Turn";
    }

    // Updates the player turn text based on the current player's position in the array
    public void displayPlayerTurn()
    {
        switch (playersArrayPosition)
        {
            case 0:
                playerTurnText.text = "Player One Turn";
                break;
            case 1:
                playerTurnText.text = "Player Two Turn";
                break;
            case 2:
                playerTurnText.text = "Player Three Turn";
                break;
            case 3:
                playerTurnText.text = "Player Four Turn";
                break;
            case 4:
                playerTurnText.text = "Player Five Turn";
                break;
        }
    }

    // Public getter for playersArrayPosition
    public int GetCurrentPlayerPosition()
    {
        return playersArrayPosition;
    }

    // Check if the current player's turn matches the player being checked
    public bool IsCurrentPlayerTurn(int playerIndex)
    {
        return playersArrayPosition == playerIndex;
    }
}
