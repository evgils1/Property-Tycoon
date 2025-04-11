using UnityEngine;

public class PropertyTile : MonoBehaviour
{
    // Position number on the board
    public int posNumber;

    // Name of the property (e.g., "The Old Creek")
    public string property;

    // Group this property belongs to (e.g., "Brown")
    public string group;

    // Action text for properties like "Take card" or "Pay tax"
    public string action;

    // Whether the property can be bought
    public bool canBeBought;

    // The cost to buy the property
    public int cost;

    // Rent when there are no houses or hotels
    public int rentUnimproved;

    // Rent with improvements (1 house, 2 houses, etc.)
    public int oneHouseImproved;
    public int twoHouseImproved;
    public int threeHouseImproved;
    public int fourHouseImproved;

    // Rent with one hotel
    public int oneHotel;

    // New properties to track ownership
    public bool IsOwned;  // Whether the property is owned
    public GameObject Owner;  // The GameObject that owns the property (probably a player or AI)

    // Example of how to display property information (could be used in UI)
    public void DisplayPropertyInfo()
    {
        Debug.Log($"Property: {property}");
        Debug.Log($"Group: {group}");
        Debug.Log($"Cost: ${cost}");
        Debug.Log($"Rent Unimproved: ${rentUnimproved}");
        Debug.Log($"Rent with 1 House: ${oneHouseImproved}");
        Debug.Log($"Rent with 1 Hotel: ${oneHotel}");
    }

    // Example of how to update the rent based on the number of houses (simple logic)
    public int GetRent(int numberOfHouses)
    {
        if (numberOfHouses == 0)
        {
            return rentUnimproved; // Rent with no houses
        }
        else if (numberOfHouses == 1)
        {
            return oneHouseImproved; // Rent with 1 house
        }
        else if (numberOfHouses == 2)
        {
            return twoHouseImproved; // Rent with 2 houses
        }
        else if (numberOfHouses == 3)
        {
            return threeHouseImproved; // Rent with 3 houses
        }
        else if (numberOfHouses == 4)
        {
            return fourHouseImproved; // Rent with 4 houses
        }
        else
        {
            return oneHotel; // Rent with 1 hotel
        }
    }
}
