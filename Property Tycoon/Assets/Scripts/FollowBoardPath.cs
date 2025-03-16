using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowBoardPath : MonoBehaviour
{
    public GameObject[] wayPoints;
    
    public GameObject Player; 
    public int playerOnePos = 0; 

    void Start()
    {
        if (wayPoints.Length > 0 && wayPoints[0] != null)
        {
            Player.transform.position = wayPoints[0].transform.position;
        }
        else
        {
            Debug.LogError("Waypoints are not assigned!");
        }
    }


    public void MovePlayer(int steps)
    {
        Debug.Log(steps); 

        //playerOnePos += steps; 
        //Player.transform.position = wayPoints[playerOnePos].transform.position;

        if(playerOnePos + steps > 41)
        {
            int difference = 41 - playerOnePos; 
            int stepsFromGo = steps - difference; 
            Player.transform.position = wayPoints[stepsFromGo].transform.position;
            playerOnePos = stepsFromGo; 
        }

        else
        {
            playerOnePos += steps; 
            Player.transform.position = wayPoints[playerOnePos].transform.position;

        }
 
    }
}
