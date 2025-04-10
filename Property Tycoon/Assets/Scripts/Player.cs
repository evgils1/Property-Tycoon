using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject[] Players;
    public TextMeshProUGUI PlayerBalance;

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

}
