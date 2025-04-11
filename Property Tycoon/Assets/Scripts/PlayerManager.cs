using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public GameObject humanPrefab;
    public GameObject aiPrefab;
    public Transform[] spawnPoints; // Waypoint[0] usually (like GO tile)

    public int numberOfHumans = 1; // Set from main menu

    private List<GameObject> players = new List<GameObject>();

    void Start()
    {
        SetupPlayers();
    }

    void SetupPlayers()
    {
        int totalPlayers = 6;
        int numberOfAIs = totalPlayers - numberOfHumans;

        for (int i = 0; i < numberOfHumans; i++)
        {
            GameObject human = Instantiate(humanPrefab, spawnPoints[i].position, Quaternion.identity);
            players.Add(human);
            // Add human control logic later if needed
        }

        for (int i = 0; i < numberOfAIs; i++)
        {
            GameObject ai = Instantiate(aiPrefab, spawnPoints[i + numberOfHumans].position, Quaternion.identity);
            players.Add(ai);
        }

        Debug.Log($"{numberOfHumans} humans and {numberOfAIs} AI players created.");
    }
}

