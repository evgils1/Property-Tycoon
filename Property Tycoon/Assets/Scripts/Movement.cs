using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public List<GameObject> waypoints;
    public float speed = 2f;
    public int spacenum = 0;
    private bool isMoving = false;
    private bool turnComplete = false;  // Flag to indicate if the player's turn is complete
    private int targetWaypointIndex = 0;
    private int diceResult;
    private bool p1turn = true;  // To check whose turn it is
    private DiceFaceDetector detector;
    private DiceRoll dice;
    private DiceRoll dice2;
    
    public GameObject Player1, Player2, Player3, Player4, Player5;

    private void Start()
    {
        Player1.transform.position = waypoints[0].transform.position;
        Player2.transform.position = waypoints[0].transform.position;
        Player3.transform.position = waypoints[0].transform.position;
        Player4.transform.position = waypoints[0].transform.position;
        Player5.transform.position = waypoints[0].transform.position;
        
        dice = GameObject.Find("Dice1").GetComponent<DiceRoll>();
        dice2 = GameObject.Find("Dice2").GetComponent<DiceRoll>();
        detector = FindObjectOfType<DiceFaceDetector>();
    }

    private void Update()
    {
        // Player turn logic
        if (p1turn && (dice != null && dice.rollTaken || dice2 != null && dice2.rollTaken))
        {
            if (dice.GetComponent<Rigidbody>().velocity.magnitude < 0.1f || dice2.GetComponent<Rigidbody>().velocity.magnitude < 0.1f)
            {
                Debug.Log("Dice has stopped moving");
                if (detector.faceNum > 0 && detector.faceNumDice2 > 0)
                {
                    diceResult = detector.faceNum + detector.faceNumDice2;
                    spacenum += diceResult;
                    spacenum = Mathf.Clamp(spacenum, 0, waypoints.Count - 1);
                    Debug.Log("Player 1 will move " + diceResult + " spaces. New spacenum: " + spacenum);
                    StartCoroutine(MovePlayerThroughWaypoints(Player1));
                    dice.rollTaken = false;
                    dice2.rollTaken = false;
                }
            }
        }
    }

    private IEnumerator MovePlayerThroughWaypoints(GameObject Player)
    {
        for (int i = 0; i < spacenum; i++)
        {
            targetWaypointIndex = i;
            Vector3 targetPosition = waypoints[targetWaypointIndex].transform.position;

            while (Vector3.Distance(Player.transform.position, targetPosition) > 0.1f)
            {
                Player.transform.position = Vector3.MoveTowards(Player.transform.position, targetPosition, speed * Time.deltaTime);
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);
        }

        isMoving = false;
        turnComplete = true;  // Mark the turn as complete
        Debug.Log("Player reached target waypoint.");
        IsTurnComplete();
    }

    public bool IsTurnComplete()
    {   if (turnComplete ==  true)
        {
            Debug.Log("Movement Update: Turn Complete");
            return turnComplete;
        }
        return turnComplete;
    }

    public void ResetTurn()
    {
        turnComplete = false;  // Reset the turn completion flag for the next player
    }
}
