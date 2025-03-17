using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowBoardPath : MonoBehaviour
{
    public GameObject[] wayPoints;
    
    public PlayerTurns playerTurns; 
    //public GameObject Player; 
    [HideInInspector]
    public int[] playerPositions = {0,0,0,0,0}; //playerOne = index 0, playerTwo = index 1 etc...

    void Start()
    {
        for(int i=0;i<5;i++)
        {
            playerTurns.players[i].transform.position = wayPoints[0].transform.position;
        }
        /*
        if (wayPoints.Length > 0 && wayPoints[0] != null)
        {
            Player.transform.position = wayPoints[0].transform.position;
        }
        else
        {
            Debug.LogError("Waypoints are not assigned!");
        }*/
    }


    public void MovePlayer(int steps, GameObject thePlayer)
    {
        //playerPos
        if(playerPositions[playerTurns.playersArrayPosition] + steps > 41)
        {
            int difference = 41 - playerPositions[playerTurns.playersArrayPosition]; 
            int stepsFromGo = steps - difference; 
            thePlayer.transform.position = wayPoints[stepsFromGo].transform.position;
            playerPositions[playerTurns.playersArrayPosition] = stepsFromGo; 
        }

        else
        {
            playerPositions[playerTurns.playersArrayPosition] += steps; 
            thePlayer.transform.position = wayPoints[playerPositions[playerTurns.playersArrayPosition]].transform.position;

        }
 
    }
}
