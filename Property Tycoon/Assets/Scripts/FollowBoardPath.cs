using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FollowBoardPath : MonoBehaviour
{
    public GameObject[] wayPoints;
    public Cards cardsScript; 
    public PlayerTurns playerTurns; 
    [HideInInspector]
    public int[] playerPositions = {0,0,0,0,0}; //playerOne = index 0, playerTwo = index 1 etc...

    void Start()
    {
        for(int i=0;i<5;i++)
        {
            playerTurns.players[i].transform.position = wayPoints[0].transform.position; //initialize all players to start position
        }

    }


    public void MovePlayer(int steps, GameObject thePlayer)
    {
        //calculate if player has moved around board once so it restarts position 
        if(playerPositions[playerTurns.playersArrayPosition] + steps > 41)
        {
            int difference = 41 - playerPositions[playerTurns.playersArrayPosition]; 
            int stepsFromGo = steps - difference; 
            thePlayer.transform.position = wayPoints[stepsFromGo].transform.position;
            playerPositions[playerTurns.playersArrayPosition] = stepsFromGo; 

            //viewing card if land on pot luck or opportunity knocks 

            if(wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag == "potLuck")
            {
                Debug.Log("PotLuck"); 
                writePotOrOpportunity("pot"); 
                DelayScene(); 
            }

            else if(wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag == "opportunityKnocks")
            {
                Debug.Log("OpportunityKnocks"); 
                writePotOrOpportunity("opportunity"); 
                DelayScene(); 
            }
        }

        //moves player around board like normal
        else
        {
            playerPositions[playerTurns.playersArrayPosition] += steps; 
            thePlayer.transform.position = wayPoints[playerPositions[playerTurns.playersArrayPosition]].transform.position;

            Debug.Log(wayPoints[playerPositions[playerTurns.playersArrayPosition]]); 

            //viewing card if land on pot luck or opportunity knocks 

            if(wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag == "potLuck")
            {
                Debug.Log("PotLuck"); 
                writePotOrOpportunity("pot"); 
                DelayScene();
            }

            else if(wayPoints[playerPositions[playerTurns.playersArrayPosition]].tag == "opportunityKnocks")
            {
                Debug.Log("OpportunityKnocks"); 
                writePotOrOpportunity("opportunity"); 
                DelayScene(); 
                
            }

        }
 
    }

    public void writePotOrOpportunity(string cardType)
    {
        string path = Application.persistentDataPath + "/potOrOpportunity.txt";

        if (cardType == "pot")
        {
            string content = "pot";
            File.WriteAllText(path, content); 
        }

        else if(cardType == "opportunity")
        {
            string content = "opportunity";
            File.WriteAllText(path, content); 
        }
    }

    public void DelayScene()
    {
        Invoke(nameof(LoadViewCardScene), 3f); 
    }

    private void LoadViewCardScene()
    {
        SceneManager.LoadScene("View Card"); 
    }


}
