using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BankManager : MonoBehaviour
{
    public static BankManager instance;

    public int TotalMoney = 50000; //max amount for the bank
    private Dictionary<Player, int> playerBalances = new Dictionary<Player, int>();

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void RegisterPlayer(Player player) //game setup 
    {
        if (!playerBalances.ContainsKey(player))
            playerBalances.Add(player, 1500); 
    }
    
    public int GetBalance(Player player)
    {
        return playerBalances.ContainsKey(player) ? playerBalances[player] : 0;
    }

    public bool TransferToPlayer(Player player, int amount)
    {
        if (TotalMoney >= amount)
        {
            playerBalances[player] += amount;
            TotalMoney += amount;
            return true;
        }
        return false;
    }

    public bool TransferFromPlayer(Player player, int amount)
    {
        if (TotalMoney >= amount)
        {
            playerBalances[player] += amount;
            TotalMoney += amount;
            return true;
        }
        return false;
    }

    public void PayGo(Player player, int amount = 200)
    {
        TransferToPlayer(player, amount);
    }
}

