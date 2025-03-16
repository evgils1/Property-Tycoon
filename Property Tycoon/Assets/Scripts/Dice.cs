using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice : MonoBehaviour
{
    public SpriteRenderer diceRenderer;
    public Sprite[] diceFaces; //assign dice faces in correct order i.e. sideOne, sideTwo etc...

    public FollowBoardPath boardPath; 

    public void buttonPress()
    {
        int randomNumber = UnityEngine.Random.Range(0, 6);

        int diceSide = randomNumber + 1; 

        diceRenderer.sprite = diceFaces[randomNumber]; 

        Debug.Log("Dice Side: " + diceSide); 

        boardPath.MovePlayer(diceSide); 

    }
}
