using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject Player1, Player2, Player3, Player4, Player5;
    private int[] turnOrder = new int[] { 1, 2, 3, 4, 5 }; // Player turn order
    private int pTurn = 0;  // Tracks whose turn it is (index in turnOrder array)
    private Movement movementScript;

    void Start()
    {
        movementScript = FindObjectOfType<Movement>();
        SetPlayerActive(0);  // Set Player 1 active at the start
    }

    void Update()
    {
        if (movementScript.IsTurnComplete() == true)  // Check if the current player's turn is complete
        {
            Debug.Log("turn ended");
            EndTurn();  // End the current player's turn and switch to the next player
        }
    }

    private void EndTurn()
    {
        // End current player's turn and move to the next player in turnOrder
        movementScript.ResetTurn();  // Reset turn flag in the movement script
        pTurn++;  // Move to the next player
        if (pTurn >= turnOrder.Length)
        {
            pTurn = 0;  // Wrap back to Player 1 after Player 5
        }

        SetPlayerActive(pTurn);  // Activate the player whose turn it is
        Debug.Log("It's Player " + turnOrder[pTurn] + "'s turn.");
    }

    private void SetPlayerActive(int playerIndex)
    {
        // Deactivate all players
        Player1.SetActive(false);
        Player2.SetActive(false);
        Player3.SetActive(false);
        Player4.SetActive(false);
        Player5.SetActive(false);

        // Activate the current player based on the turn order
        switch (turnOrder[playerIndex])
        {
            case 1:
                Player1.SetActive(true);
                break;
            case 2:
                Player2.SetActive(true);
                break;
            case 3:
                Player3.SetActive(true);
                break;
            case 4:
                Player4.SetActive(true);
                break;
            case 5:
                Player5.SetActive(true);
                break;
        }
    }
}
