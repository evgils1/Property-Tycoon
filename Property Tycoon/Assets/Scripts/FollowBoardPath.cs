using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class FollowBoardPath : MonoBehaviour
{
    public GameObject[] wayPoints;
    public Cards cardsScript;
    public MonopolyBoardClass boardClass;
    public PlayerTurns playerTurns;
    [HideInInspector]
    public int[] playerPositions = { 0, 0, 0, 0, 0 }; //playerOne = index 0, playerTwo = index 1 etc...
    public ViewCardScript cardScript;
    public static string potOrOpportunity;
    public static int index;
    [HideInInspector]
    public static string playerCardPos;
    [HideInInspector]
    public static string playerTag;
    public GameManager gameManager;

    void Start()
    {
        // Initialize all players to start position
        for (int i = 0; i < 5; i++)
        {
            playerTurns.players[i].transform.position = wayPoints[0].transform.position;
        }

        playerTag = this.tag;
        Debug.Log("wayPoints array length: " + wayPoints.Length);
    }

    void Update()
    {
        // Only allow movement when it's the current player's turn
        if (GameManager.buttonClicked == true && playerTurns.IsCurrentPlayerTurn(playerTurns.playersArrayPosition))
        {
            gameObject.transform.position = wayPoints[playerPositions[playerTurns.playersArrayPosition]].transform.position;
            GameManager.buttonClicked = false; // Reset button clicked state after movement
        }
    }

    public void MovePlayer(int steps, GameObject thePlayer)
    {
        // If the player has moved beyond the board, wrap around and restart from the beginning
        if (playerPositions[playerTurns.playersArrayPosition] + steps > 41)
        {
            int difference = 41 - playerPositions[playerTurns.playersArrayPosition];
            int stepsFromGo = steps - difference;
            thePlayer.transform.position = wayPoints[stepsFromGo].transform.position;
            playerPositions[playerTurns.playersArrayPosition] = stepsFromGo;

            index = FindBoardSpaceIndexByTag(playerCardPos);
            Debug.Log("Index is: " + index);

            ViewCardScript.cardIndex = index;

            string playerTag = thePlayer.tag;
            Debug.Log("Card pos of " + playerTag + ": " + playerCardPos);

            // Handle special board spaces like Opportunity Knocks or Potluck
            HandleSpecialSpaces(thePlayer);
        }
        // Normal move logic
        else
        {
            playerPositions[playerTurns.playersArrayPosition] += steps;
            thePlayer.transform.position = wayPoints[playerPositions[playerTurns.playersArrayPosition]].transform.position;
            playerCardPos = wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag;
            index = FindBoardSpaceIndexByTag(playerCardPos);
            Debug.Log("Index is: " + index);

            ViewCardScript.cardIndex = index;

            string playerTag = thePlayer.tag;
            Debug.Log("Card pos of " + playerTag + ": " + playerCardPos);

            // Handle special board spaces
            HandleSpecialSpaces(thePlayer);
        }
    }

    // This function handles special spaces like PotLuck and OpportunityKnocks
    private void HandleSpecialSpaces(GameObject thePlayer)
    {
        if (playerCardPos != "opportunityKnocks" && playerCardPos != "potLuck")
        {
            DelayScene();
        }
        else
        {
            if (wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag == "potLuck")
            {
                Debug.Log("PotLuck");
                potOrOpportunity = "pot";
                DelayScenePotOrOpportunity();
            }
            else if (wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag == "opportunityKnocks")
            {
                Debug.Log("OpportunityKnocks");
                potOrOpportunity = "opportunity";
                DelayScenePotOrOpportunity();
            }
        }
    }

    // This function will find the index of the board space based on its tag
    int FindBoardSpaceIndexByTag(string tagToFind)
    {
        // Assuming 'mySpaceList' is accessible here (it's from your MonopolyBoardClass script)
        return boardClass.mySpaceList.space
            .ToList()  // Convert to a List for easier LINQ operations
            .FindIndex(space => space.property == tagToFind);  // Match the tag with the 'property' field of BoardSpace
    }

    // Delay the scene transition to the "View Card" scene
    public void DelayScene()
    {
        Invoke(nameof(LoadViewCardScene), 3f);
    }

    // Scene transition to "View Card"
    private void LoadViewCardScene()
    {
        SceneManager.LoadScene("View Card");
    }

    // Delay the scene transition to the "PotOrOpportunity" scene
    public void DelayScenePotOrOpportunity()
    {
        Invoke(nameof(LoadPotOrOpportunityScene), 3f);
    }

    // Scene transition to "PotOrOpportunity"
    private void LoadPotOrOpportunityScene()
    {
        SceneManager.LoadScene("PotOrOpportunity");
    }
}
