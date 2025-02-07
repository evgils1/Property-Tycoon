using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointManager : MonoBehaviour
{

    public List<Transform> WayPoints = new List<Transform>();
    public bool isMoving;
    public int waypointIndex;
    public float moveSpeed;
    DiceRoll dice;

    // Start is called before the first frame update
    void Start()
    {
        dice = FindObjectOfType<DiceRoll>();
        StartMoving();
    }

    public void StartMoving()
    {
        waypointIndex = 0;
        isMoving = true;

    }
    // Update is called once per frame
    void Update()
    {
        if (!isMoving)
        {
            return;
        }

        if (waypointIndex<dice.diceFaceNum)
        { 
            transform.position = Vector3.MoveTowards(current: transform.position, target: WayPoints[waypointIndex].position, maxDistanceDelta: Time.deltaTime * moveSpeed);

            var distance = Vector3.Distance(a:transform.position, b:WayPoints[waypointIndex].position);
            if (distance <= 0.05f)
            {
               waypointIndex++;
            }

        }
       
    }
}
