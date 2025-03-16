using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerTurns : MonoBehaviour
{
    public GameObject[] players; //always assign like playerOne, playerTwo, playerThree, playerFour, playerFive
    public TextMeshProUGUI playerTurnText;

    void Start()
    {
        playerTurnText.text = "Player One Turn"; 
    }
}
