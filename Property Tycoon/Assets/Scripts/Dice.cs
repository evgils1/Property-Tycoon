using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class Dice : MonoBehaviour
{
    public SpriteRenderer dice1Renderer;
    public SpriteRenderer dice2Renderer;
    public Sprite[] dice1Faces; //assign dice faces in correct order i.e. sideOne, sideTwo etc...
    public Sprite[] dice2Faces; //assign dice faces in correct order i.e. sideOne, sideTwo etc...

    private int diceSide1;
    private int diceSide2;

    public int diceResult; //used in boardmanaging

    public FollowBoardPath boardPath; 
    public PlayerTurns playerTurns; 

    //generate random dice number 
    public void buttonPress()
    {
        int randomNumber1 = UnityEngine.Random.Range(0, 6);
        int randomNumber2 = UnityEngine.Random.Range(0, 6);

        diceSide1 = randomNumber1 + 1; 
        diceSide2 = randomNumber2 + 1; 

        int diceResult = diceSide1 + diceSide2;

        dice1Renderer.sprite = dice1Faces[randomNumber1]; 
        dice2Renderer.sprite = dice1Faces[randomNumber2]; 

        StartCoroutine(DelayedMove(1.5f)); 

    }

    //move player after slight delay
    IEnumerator DelayedMove(float seconds)
    {
        yield return new WaitForSeconds(seconds); // Wait before moving

        if(playerTurns.playersArrayPosition == 4)
        {
            boardPath.MovePlayer(diceSide1 + diceSide2, playerTurns.players[playerTurns.playersArrayPosition]); 
            playerTurns.playersArrayPosition = 0; 
            playerTurns.displayPlayerTurn(); 
        }

        else
        {
            boardPath.MovePlayer(diceSide1 + diceSide2, playerTurns.players[playerTurns.playersArrayPosition]); 
            playerTurns.playersArrayPosition += 1; 
            playerTurns.displayPlayerTurn();      
        }

        
    }
}
