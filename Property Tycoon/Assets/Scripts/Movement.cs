using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public Transform[] waypoints; // Assign in Inspector
    public float moveSpeed = 5f;
    
    private int currentPosition = 0;
    
    public void RollDice()
    {
        int diceRoll = Random.Range(1, 7); // Roll a six-sided die
        StartCoroutine(MovePlayer(diceRoll));
    }

    private IEnumerator MovePlayer(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            currentPosition = (currentPosition + 1) % waypoints.Length; // Loop back if needed
            Vector3 targetPosition = waypoints[currentPosition].position;

            // Move smoothly to next waypoint
            while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }

            yield return new WaitForSeconds(0.2f); // Pause slightly between moves
        }
    }

    /*
    public List<GameObject> waypoints;  // List of waypoints the player will move to
    public float speed = 2;  // Movement speed
    public int spacenum = 0;  // The current space number the player is on
    private bool p1turn = true;  // Check if it's Player 1's turn

    public GameObject Player;  // Reference to the player object

    DiceFaceDetector detector;
    DiceRoll dice;

    private void Start()
    {
        // Set the starting position of the player
        Player.transform.position = new Vector3(-4.45f, 0.35f, 4.34f);
        dice = FindObjectOfType<DiceRoll>();  // Find the DiceRoll component in the scene
        detector = FindObjectOfType<DiceFaceDetector>();  // Find the DiceFaceDetector component in the scene
    }
    
    private void Update()
    {
        // Only move the player when the dice has been rolled
        if (dice != null && dice.rolltaken)
        {
            // Check if the dice has stopped moving
            if (dice.GetComponent<Rigidbody>().velocity.magnitude < 0.1f)
            {
                Debug.Log("Dice has stopped moving");

                // Ensure faceNum has been set and is not zero before moving player
                if (detector.faceNum > 0)
                {
                    PlayerMove(); // Move the player
                    dice.rolltaken = false; // Reset rolltaken flag after moving player
                }
                else
                {
                    Debug.Log("Waiting for dice to stop and detect faceNum...");
                }
            }
        }
    }

    private void PlayerMove()
    {
        if (p1turn == true)
        {
            if (detector.faceNum > 0) // Only move if a valid dice face number was detected
            {
                spacenum += detector.faceNum; // Add the dice face number to spacenum

                // Ensure spacenum is never negative using Mathf.Max to clamp it to 0
                spacenum = Mathf.Max(spacenum, 0);

                //count the spaces as it moves
                for (int i = 0; i < spacenum; i++)
                {
                    // Ensure spacenum is within the bounds of the waypoints list
                    if (spacenum >= waypoints.Count)
                    {
                        // If spacenum exceeds waypoints.Count, reset to 0 (or any other value you want)
                        spacenum %= waypoints.Count;  // Wrap around to the beginning of the list
                        Debug.Log("New lap! Spacenum wrapped around to: " + spacenum);
                    }

                    // Get the position of the target waypoint
                    Vector3 targetPosition = waypoints[i].transform.position;

                    // Move the player towards the target waypoint
                    Player.transform.position = new Vector3(targetPosition.x, Player.transform.position.y, targetPosition.z);
               

                    Debug.Log("Player moved to space: " + spacenum + " at position: " + targetPosition);
                }
               
            }
        }
    }*/
}
