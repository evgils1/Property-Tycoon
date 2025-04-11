using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using OpenCover.Framework.Model;
using System;

public class MonopolyBoardClass : MonoBehaviour
{
    public TextAsset textAssetData; 

    [System.Serializable]


    public class BoardSpace
    {   
        public int posNumber; 
        public string property; 
        public string group;
        public string action;
        public string canBeBought; 
        public int cost;
        public int rentUnimproved;
        public int oneHouseImproved;
        public int twoHouseImproved;
        public int threeHouseImproved;
        public int fourHouseImproved;
        public int oneHotel; 

    }
    [System.Serializable]

    public class BoardSpaceList
    {
        public BoardSpace[] space; 
    }

    public BoardSpaceList mySpaceList = new BoardSpaceList();

    void Start()
    {
        ReadCSV(); 
        Debug.Log("First Space Property: " + mySpaceList.space[0].property);
    }

    //reading csv file and displaying 
    void ReadCSV()
    {
        string[] data = textAssetData.text.Split(new string[] {",", "\n"}, StringSplitOptions.None);

        int numColumns = 13;  // Each row should have 13 values
        int tableSize = (data.Length / numColumns) - 1; // Subtract 1 for the header row
        mySpaceList.space = new BoardSpace[tableSize];

        for (int i = 0; i < tableSize; i++)
        {
            int index = numColumns * (i + 1); // Start from row 1 (skip header)

            mySpaceList.space[i] = new BoardSpace();

            mySpaceList.space[i].posNumber = int.TryParse(data[index], out int pos) ? pos : 0;
            mySpaceList.space[i].property = data[index + 1];
            mySpaceList.space[i].group = data[index + 2];
            mySpaceList.space[i].action = data[index + 3];
            mySpaceList.space[i].canBeBought = data[index + 4];
            mySpaceList.space[i].cost = int.TryParse(data[index + 5], out int cost) ? cost : 0;
            mySpaceList.space[i].rentUnimproved = int.TryParse(data[index + 6], out int rent) ? rent : 0;
            mySpaceList.space[i].oneHouseImproved = int.TryParse(data[index + 7], out int oneHouse) ? oneHouse : 0;
            mySpaceList.space[i].twoHouseImproved = int.TryParse(data[index + 8], out int twoHouse) ? twoHouse : 0;
            mySpaceList.space[i].threeHouseImproved = int.TryParse(data[index + 9], out int threeHouse) ? threeHouse : 0;
            mySpaceList.space[i].fourHouseImproved = int.TryParse(data[index + 10], out int fourHouse) ? fourHouse : 0;
            mySpaceList.space[i].oneHotel = int.TryParse(data[index + 11], out int hotel) ? hotel : 0;
        }
    }

    public BoardSpace[] GetBoardSpaces()
    {
        return mySpaceList.space;
    }


}
