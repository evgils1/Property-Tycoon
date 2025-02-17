using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DiceFaceDetector : MonoBehaviour
{
    DiceRoll dice;
    public int faceNum;

    private void Awake()
    {
        dice = FindObjectOfType<DiceRoll>();
        if (dice == null)
        {
            Debug.LogError("DiceRoll component not found.");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (dice != null && dice.rolltaken && dice.GetComponent<Rigidbody>().velocity.magnitude < 0.2f) // Check if dice has stopped
        {
            int v = int.Parse(other.name) + 1;
            faceNum = v; // Parse face number from the collider's name
            Debug.Log("FaceNum detected: " + faceNum); // Debug log for faceNum

        }
       
    }
}
    
