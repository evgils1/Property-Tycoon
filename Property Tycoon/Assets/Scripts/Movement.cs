using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public List<GameObject> waypoints;  // List of waypoints the player will move to
    public float speed = 2f;  // Movement speed
    public int spacenum = 0;  // The current space number the player is on
    private bool p1turn = true;  // Check if it's Player 1's turn
    private bool p2turn = false;
    private bool p3turn = false;
    private bool p4turn = false;
    private bool p5turn = false;
    private int diceResult;

    public GameObject Player1, Player2, Player3, Player4, Player5;  // Reference to the player object

    DiceFaceDetector detector;
    DiceRoll dice;
    DiceRoll dice2;  // Second dice reference for Player 2

    private bool isMoving = false;  // Flag to check if the player is currently moving
    private int targetWaypointIndex = 0;  // Index of the current waypoint the player is heading to

    private void Start()
    {
        // Set the starting position of each player
        Player1.transform.position = waypoints[0].transform.position;
        Player2.transform.position = waypoints[0].transform.position;
        Player3.transform.position = waypoints[0].transform.position;
        Player4.transform.position = waypoints[0].transform.position;
        Player5.transform.position = waypoints[0].transform.position;

        dice = GameObject.Find("Dice1").GetComponent<DiceRoll>();
        dice2 = GameObject.Find("Dice2").GetComponent<DiceRoll>();  // Find the dice
        detector = FindObjectOfType<DiceFaceDetector>();  // Find the DiceFaceDetector component in the scene
    }

    private void Update()
    {
        // Only move the player when the dice has been rolled
        if ((dice != null && dice.rollTaken) || (dice2 != null && dice2.rollTaken))  // Check if any dice has been rolled
        {
            // Check if the dice has stopped moving
            if (dice.GetComponent<Rigidbody>().velocity.magnitude < 0.1f || dice2.GetComponent<Rigidbody>().velocity.magnitude < 0.1f)
            {
                Debug.Log("Dice has stopped moving");

                // Ensure faceNum has been set and is not zero before moving player
                if (detector.faceNum > 0 && detector.faceNumDice2 > 0)
                {
                    PlayerMove(); // Move the player
                    dice.rollTaken = false;  // Reset rollTaken flag after moving player
                    dice2.rollTaken = false;  // Reset rollTaken flag for second dice
                }
            }
        }

        // Move the player smoothly to the target waypoint if needed
        if (isMoving)
        {
            PlayerMove();
        }
    }

    private void PlayerMove()
    {
        if (p1turn)  // Player 1's turn
        {
            if (detector.faceNum > 0 && detector.faceNumDice2 > 0)  // Only move if a valid dice face number was detected
            {
                diceResult = detector.faceNum + detector.faceNumDice2;  // Combine dice results
                spacenum += diceResult;  // Add the dice face number to spacenum

                // Ensure spacenum is within the bounds of the waypoints list
                spacenum = Mathf.Clamp(spacenum, 0, waypoints.Count - 1);  // Ensure spacenum is between 0 and waypoints.Count - 1

                Debug.Log("Player 1 will move " + diceResult + " spaces. New spacenum: " + spacenum);

                // Start moving the player towards the target waypoint
                StartCoroutine(MovePlayerThroughWaypoints(Player1));
                p1turn = false;  // Switch turn to Player 2
                p2turn = true;
            }
        }
        /**if (p2turn)  // Player 2's turn
        {
            if (detector.faceNum > 0 && detector.faceNumDice2 > 0)  // Only move if a valid dice face number was detected
            {
                diceResult = detector.faceNum + detector.faceNumDice2;  // Combine dice results
                spacenum += diceResult;  // Add the dice face number to spacenum

                // Ensure spacenum is within the bounds of the waypoints list
                spacenum = Mathf.Clamp(spacenum, 0, waypoints.Count - 1);  // Ensure spacenum is between 0 and waypoints.Count - 1

                Debug.Log("Player 2 will move " + diceResult + " spaces. New spacenum: " + spacenum);

                // Start moving the player towards the target waypoint
                StartCoroutine(MovePlayerThroughWaypoints(Player2));
                p2turn = false;  // Switch turn to Player 3
                p3turn = true;
            }
        }*/
    }

    private IEnumerator MovePlayerThroughWaypoints(GameObject Player)
    {
        // Loop through the waypoints
        for (int i = 0; i < spacenum; i++)
        {
            // Set the target waypoint for this move
            targetWaypointIndex = i;

            // Move the player to the next waypoint smoothly
            Vector3 targetPosition = waypoints[targetWaypointIndex].transform.position;

            // While player hasn't reached the target waypoint, keep moving
            while (Vector3.Distance(Player.transform.position, targetPosition) > 0.1f)
            {
                // Move player towards target waypoint
                Player.transform.position = Vector3.MoveTowards(Player1.transform.position, targetPosition, speed * Time.deltaTime);
                yield return null;  // Wait for the next frame to continue the movement
            }

            // Pause briefly at the waypoint (optional)
            yield return new WaitForSeconds(0.5f);
        }

        // When the player reaches the last waypoint, stop moving
        isMoving = false;
        Debug.Log("Player reached target waypoint at index " + targetWaypointIndex);
    }
}
