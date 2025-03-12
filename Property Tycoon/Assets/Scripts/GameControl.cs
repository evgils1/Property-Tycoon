using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    private static GameObject playerMoveText, player; 

    public static int diceSideThrown = 0;
    public static int playerStartWaypoint = 0; 

    public static bool gameOver = false;

    void Start()
    {
        player = GameObject.Find("Player");
        player.GetComponent<FollowThePath>().moveAllowed = false;
    }

    void Update()
    {
        if (player.GetComponent<FollowThePath>().wayPointIndex > playerStartWaypoint + diceSideThrown)
        {
            player.GetComponent<FollowThePath>().moveAllowed = false; 
            playerStartWaypoint = player.GetComponent<FollowThePath>().wayPointIndex - 1;
        }
    }

    public static void MovePlayer()
    {
        player.GetComponent<FollowThePath>().moveAllowed = true;
        int spacesToMove = GameControl.diceSideThrown;  // Use diceSideThrown to determine how many spaces to move
        player.GetComponent<FollowThePath>().MoveBySteps(spacesToMove);
    }

    public static void RollDice()
    {
        diceSideThrown = Random.Range(1, 7);  // Roll a dice between 1 and 6
    }
}
