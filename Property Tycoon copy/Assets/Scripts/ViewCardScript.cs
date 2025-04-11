using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class ViewCardScript : MonoBehaviour
{
    public TextMeshProUGUI PropertyName, GroupColour, Action, CanBeBought, RentUnimproved, OneImproved, TwoImproved, ThreeImproved, FourImproved, Hotel, Cost; 

    public MonopolyBoardClass boardData; 

    public static int cardIndex; 

    public FollowBoardPath boardPath; 
    void Start()
    {
        //string propertyToFind = FollowBoardPath.playerCardPos;

        //Debug.Log("Card pos: " + FollowBoardPath.playerCardPos); 

        MonopolyBoardClass.BoardSpace[] spaces = boardData.GetBoardSpaces();
        PropertyName.text = spaces[cardIndex].property; 
        GroupColour.text = spaces[cardIndex].group; 
        Action.text = spaces[cardIndex].action; 
        CanBeBought.text = spaces[cardIndex].canBeBought; 
        RentUnimproved.text = spaces[cardIndex].rentUnimproved.ToString(); 
        OneImproved.text = spaces[cardIndex].oneHouseImproved.ToString(); 
        TwoImproved.text = spaces[cardIndex].twoHouseImproved.ToString(); 
        ThreeImproved.text = spaces[cardIndex].threeHouseImproved.ToString(); 
        FourImproved.text = spaces[cardIndex].fourHouseImproved.ToString(); 
        Hotel.text = spaces[cardIndex].oneHotel.ToString(); 
        Cost.text = spaces[cardIndex].cost.ToString(); 

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
