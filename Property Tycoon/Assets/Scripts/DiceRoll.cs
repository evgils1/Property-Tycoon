using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceRoll : MonoBehaviour
{
    public Sprite[] diceSides;
    public SpriteRenderer rend; 
    public bool coroutineAllowed = true;

    public void Start()
    {
        diceSides = Resources.LoadAll<Sprite>("DiceSides/");
        Debug.Log("Loaded diceSides count: " + diceSides.Length);

        rend.sprite = diceSides[5]; 

        if (rend.sprite == null)
        {
            Debug.LogError("Sprite is NULL!", this);
        }
        else
        {
            Debug.Log("Sprite is still there!");
        }
    }

    public void Update()
    {
        if (Input.GetMouseButtonDown(0) && !GameControl.gameOver && coroutineAllowed)
        {
            StartCoroutine("RollTheDice"); 
        }
    }

    public IEnumerator RollTheDice()
    {
        coroutineAllowed = false;
        int randomDiceSide = 0;

        // Simulate rolling the dice with multiple values
        for (int i = 0; i <= 20; i++)
        {
            randomDiceSide = Random.Range(0, 6);
            rend.sprite = diceSides[randomDiceSide];  // Update the dice sprite
            yield return new WaitForSeconds(0.05f);  // Wait for a small amount of time before the next update
        }

        // After the rolling effect, set the dice side thrown
        GameControl.diceSideThrown = randomDiceSide + 1;  // Add 1 since dice sides are 1-6, not 0-5
        Debug.Log("Side:" + GameControl.diceSideThrown);

        // Trigger player movement based on the dice roll
        GameControl.MovePlayer(); 

        coroutineAllowed = true;  // Allow the coroutine to be triggered again
    }



}
