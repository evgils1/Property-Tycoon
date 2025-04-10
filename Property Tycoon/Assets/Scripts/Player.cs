using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEditor.Build.Content;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject[] Players;
    public TextMeshProUGUI PlayerBalance;

    public bool isBankrupt { get; private set; } = false;


    private void Start() ///game setup
    {
        BankManager.instance.RegisterPlayer(this);
    }

    public void PassGo() //200 cash when player passes go
    {
        BankManager.instance.PayGo(this);
    }

    public void BuyProperty(int cost)
    {
        if (BankManager.instance.TransferFromPlayer(this, cost))
        {
            //where buying properties will happen
        }
        else
        {
            Debug.Log("You do not have enough funds for this property.");
        }
    }

    public void Update()
    {
        if (Players != null  && BankManager.instance != null)
        {
            int balance = BankManager.instance.GetBalance(this);
            PlayerBalance.text = $"Balance: ${balance}";
        }
    }

    public void DeclareBankruptcy() //Method to allow players to declare bankruptcy once needed
    {
        isBankrupt = true;
        Debug.Log("player has gone bankrupt!");

        //Transfer properties back to the bank


    }

}
