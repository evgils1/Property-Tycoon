using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance;

    public TextAsset boardCSV; 
    public List<BoardSpace> boardSpaces = new();

    private Dice Dice;

    public Player currentPlayer;
    

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        LoadBoardData();

    }

    void LoadBoardData()
    {
        string[] lines = boardCSV.text.Split('\n');

        for (int i = 1; i < lines.Length; i++) // Skip header
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] parts = lines[i].Split(',');

            GameObject boardSpaceObj = new GameObject("BoardSpace" + 1);
            BoardSpace space = boardSpaceObj .AddComponent<BoardSpace>();

            space.position = int.Parse(parts[0]);
            space.propName = parts[1];
            space.propGroup = parts[2];
            space.action = parts[3];
            space.canBeBought = parts[4].Trim().ToLower() == "yes";
            space.cost = int.TryParse(parts[5], out int cost) ? cost : 0;
            space.variableRent = parts[6].Trim().ToLower() == "yes";
            space.rentLevels = new int[6];
            space.Owner = null;
            space.houseCount = 0;
            

            if (space.propGroup.Contains("Utility"))
            {
                space.type = PropertyType.Utility;
            }
            else if (space.propGroup.Contains("Station"))
            {
                space.type = PropertyType.Station;
            }
            else
                space.type = PropertyType.Standard;

            // Read rent values
            for (int j = 0; j < 6; j++)
            {
                int.TryParse(parts[7 + j], out int rent);
                space.rentLevels[j] = rent;
            }

            boardSpaces.Add(space);
        }
        Debug.Log(boardCSV.text);
    }

    public BoardSpace GetSpaceAt(int position)
    {
        return boardSpaces.Find(s => s.position == position);
    }

    public List<BoardSpace> GetOwnedProperties(Player player)
    {
        return boardSpaces.FindAll(s => s.Owner == player);
    }

    public int CalculateRent(BoardSpace space)
    {
        if(space.Owner == null) return 0;
        switch (space.type)
        {
            case PropertyType.Utility:
                return CalculateUtilityRent(space);

            case PropertyType.Station:
                return CalculateStationRent(space);

            case PropertyType.Standard:
            default:
                return space.rentLevels[Mathf.Clamp(space.houseCount, 0, 5)];
        }
    }

    public int CalculateUtilityRent(BoardSpace space) //method to pay rent when player owns x utility spaces
    {
        if (Dice.diceResult <= 0 || space.Owner == null) return 0; // if no ones owns it the rent doesnt get paid
        
        //count the utilities the player owns
        int ownedUtilities = BoardManager.Instance.boardSpaces.Count(s => s.type == PropertyType.Utility && s.Owner == space.Owner);

        //rent based on utilities
        if (ownedUtilities == 1)
        {
            return Dice.diceResult * 4;
        }
        else if (ownedUtilities == 2)
        {
            return Dice.diceResult * 10;
        }
        else
            return 0;

    }

    public int CalculateStationRent(BoardSpace space) 
    {
        //count the station the playe owns
        int ownedStations = BoardManager.Instance.boardSpaces.Count(s => s.type == PropertyType.Station && s.Owner == space.Owner);

        return ownedStations switch
        {
            2 => 50,
            3 => 100,
            4 => 200,
            _ => 25,
        };
        

    }

    public void PlayerMove()
    {
        int newPosition = currentPlayer.currentPosition + Dice.diceResult;
        BoardSpace space = BoardManager.Instance.GetSpaceAt(newPosition);


        currentPlayer.LandOnProperty(newPosition);

    }
}
