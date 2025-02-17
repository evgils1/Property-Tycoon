using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowDiceButton : MonoBehaviour
{
    public DiceScript[] dice; // Assign the dice objects in the Inspector

    public void OnThrowDice()
    {
        foreach (DiceScript die in dice)
        {
            die.RollDice();
        }
    }
}
