using UnityEngine;
using System.Collections;  // <-- Add this line

public class GameController : MonoBehaviour
{
    public AIAgent aiAgent;

    void Start()
    {
        aiAgent = FindObjectOfType<AIAgent>();
        StartCoroutine(PlayAITurn());  // Start the AI turn automatically
    }

    // Coroutine to simulate AI taking turns
    private IEnumerator PlayAITurn()
    {
        while (true)  // Loop through turns, modify as per your game flow
        {
            aiAgent.TakeTurn();  // AI takes its turn
            yield return new WaitForSeconds(2f);  // Wait for 2 seconds before next turn (feel free to adjust)
        }
    }
}
