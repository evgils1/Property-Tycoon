using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public bool IsAI;  // Flag to determine if the player is AI or human
    public string name;
    public int currentPosition;
    public GameObject[] Players;
    public TextMeshProUGUI PlayerBalance;
    BoardSpace Space;
    public bool isBankrupt = false;
    private int currentPlayerIndex = 0;
    public GameObject[] playerMarkers;


    private void Start() ///game setup
    {
        //GameManager.instance.SetPlayerPosition(this, currentPosition);
        BankManager.instance.RegisterPlayer(this);

        foreach (GameObject marker in playerMarkers)
        {
            marker.SetActive(false);
        }
    }

    public void PassGo() //200 cash when player passes go
    {
        BankManager.instance.PayGo(this);
    }
    public void LandOnProperty(int propertyPosition)
    {
        BoardSpace space = BoardManager.Instance.GetSpaceAt(propertyPosition);
        if (Space.Owner == null)
        {
            PropertyPopupManager.Instance.ShowPopup(space);

        }
    }

    public void UpdatePosition(int newPosition)
    {
        currentPosition = newPosition;


    }

    public void BuyProperty(int cost)
    {
        if(!Space.canBeBought || Space.Owner != null)
        {
            Debug.Log("Can't be bought");
            return;
        }
        if (BankManager.instance.TransferFromPlayer(this, cost))
        {
            Space.Owner = this;
            
            Debug.Log($"{gameObject.name} bought {Space.propName} for ${Space.cost}.");
            EnablePlayerMarker(Space.position);

        }
        else
        {
            Debug.Log("You do not have enough funds for this property.");
        }
    }

    public void EnablePlayerMarker(int propertyPosition)
    {
        GameObject correspondingMarker = playerMarkers[propertyPosition];
        correspondingMarker.SetActive(true);
    }

    public void SellProperty(int cost) //Sell property back to bank when too low on funds
    {
        if (Space.Owner == this && BankManager.instance.TransferToPlayer(this, cost))
        {
            Space.Owner = null;
            Debug.Log($"{gameObject.name} sold {Space.propName} for ${Space.cost}.");
        }
        else
        {
            Debug.Log("This player does not own the property");
        }
    }

    public void DeclareBankruptcy() //Method to allow players to declare bankruptcy once needed
    {
        isBankrupt = true;
        Debug.Log("player has gone bankrupt!");

        //Transfer properties back to the bank


    }



}
