
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DiceFaceDetector : MonoBehaviour
{
    public int faceNum = 0;  // Player 1's face number
    public int faceNumDice2 = 0;  // Player 2's face number

    DiceRoll dice;
    DiceRoll dice2;

    private void Awake()
    {
        dice = FindObjectOfType<DiceRoll>();
        dice2 = GameObject.Find("Dice2").GetComponent<DiceRoll>();  // Assuming the second dice is named "Dice2" in the scene
        
        if (dice == null || dice2 == null)
        {
            Debug.LogError("DiceRoll components not found.");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        // Detect face number for Player 1
        if (dice != null && dice.rollTaken && dice.GetComponent<Rigidbody>().velocity.magnitude < 0.2f) // Check if dice 1 has stopped
        {
            if (other.CompareTag("DiceFace"))
            {
                int v = int.Parse(other.name) + 1;  // Assuming the face names are numbers (e.g., "1", "2", etc.)
                faceNum = v;  // Set the face number for Player 1
                Debug.Log("Dice 1 faceNum detected: " + faceNum);
            }
        }

        // Detect face number for Player 2
        if (dice2 != null && dice2.rollTaken && dice2.GetComponent<Rigidbody>().velocity.magnitude < 0.2f) // Check if dice 2 has stopped
        {
            if (other.CompareTag("DiceFace"))
            {
                int v = int.Parse(other.name) + 1;  // Assuming the face names are numbers (e.g., "1", "2", etc.)
                faceNumDice2 = v;  // Set the face number for Player 2
                Debug.Log("Dice 2 faceNum detected: " + faceNumDice2);
            }
        }
    }
}
