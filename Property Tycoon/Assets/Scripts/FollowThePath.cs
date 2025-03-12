using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowThePath : MonoBehaviour
{
    public Transform[] wayPoints; 

    [SerializeField]
    private float moveSpeed = 1f; 

    [HideInInspector]
    public int wayPointIndex = 0; 

    public bool moveAllowed = false;
    private int stepsToMove = 0;

    private void Start()
    {
        // Start at the first waypoint position
        transform.position = wayPoints[wayPointIndex].transform.position; 
    }

    private void Update()
    {
        // Move if allowed
        if (moveAllowed)
        {
            if (stepsToMove > 0)  // Only move if there are steps to move
            {
                Move();
            }
        }
    }

    private void Move()
    {
        // Move towards the next waypoint
        if (wayPointIndex < wayPoints.Length)
        {
            // Move towards the current waypoint
            transform.position = Vector2.MoveTowards(transform.position,
                wayPoints[wayPointIndex].transform.position,
                moveSpeed * Time.deltaTime);

            // Check if we've reached the current waypoint
            if (transform.position == wayPoints[wayPointIndex].transform.position)
            {
                wayPointIndex++;
                stepsToMove--;  // Decrease steps left to move

                // Stop moving if we completed all steps
                if (stepsToMove == 0)
                {
                    moveAllowed = false;
                }
            }
        }
    }

    // Move the player by a specific number of steps
    public void MoveBySteps(int steps)
    {
        if (steps > 0)
        {
            stepsToMove = steps;  // Set how many steps to move
            moveAllowed = true;  // Allow movement
        }
    }
}
