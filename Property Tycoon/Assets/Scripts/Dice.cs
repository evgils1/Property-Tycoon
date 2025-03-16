using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice : MonoBehaviour
{
    public SpriteRenderer dice1Renderer;
    public SpriteRenderer dice2Renderer;
    public Sprite[] dice1Faces; //assign dice faces in correct order i.e. sideOne, sideTwo etc...
    public Sprite[] dice2Faces; //assign dice faces in correct order i.e. sideOne, sideTwo etc...


    public FollowBoardPath boardPath; 

    public void buttonPress()
    {
        int randomNumber1 = UnityEngine.Random.Range(0, 6);
        int randomNumber2 = UnityEngine.Random.Range(0, 6);

        int diceSide1 = randomNumber1 + 1; 
        int diceSide2 = randomNumber2 + 1; 


        dice1Renderer.sprite = dice1Faces[randomNumber1]; 
        dice2Renderer.sprite = dice1Faces[randomNumber2]; 


        boardPath.MovePlayer(diceSide1 + diceSide2); 

    }
}
