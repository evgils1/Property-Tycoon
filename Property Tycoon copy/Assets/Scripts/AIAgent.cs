using UnityEngine;

public class AIAgent : MonoBehaviour
{
    public string aiName = "AI Agent";
    public float money = 1500f;
    public int currentWaypointIndex = 0;
    public GameObject[] waypoints;

    private void Start()
    {
        // Initialize if needed
    }

    // Public method for handling movement with dice roll
    public void MoveAI(int diceRoll)
    {
        currentWaypointIndex = (currentWaypointIndex + diceRoll) % waypoints.Length;  // Move the AI forward by the dice roll
        Transform targetWaypoint = waypoints[currentWaypointIndex].transform;

        // Move the AI to the new waypoint
        transform.position = targetWaypoint.position;

        // Check the tile type (property or special tile)
        PropertyTile property = targetWaypoint.GetComponent<PropertyTile>();
        if (property != null)
        {
            HandleProperty(property);
        }
        else
        {
            HandleNonPropertyTile(currentWaypointIndex);
        }
    }

    // Handles the property tile logic
    private void HandleProperty(PropertyTile property)
    {
        if (!property.IsOwned)
        {
            // Decide to buy if affordable and it's a good investment
            if (money >= property.cost && ShouldBuyProperty(property))
            {
                AIBuyProperty(property);
            }
            else
            {
                // Optionally, the AI can choose not to buy or look for an auction (not implemented here)
                Debug.Log($"{aiName} can't afford {property.name} or doesn't see value in it.");
            }
        }
        else if (property.Owner != this.gameObject)
        {
            // If it's owned by another player, pay rent
            float rent = property.rentUnimproved;
            PayRent(rent, property.Owner);
        }
    }

    // Determines whether the AI should buy a property based on rent potential
    private bool ShouldBuyProperty(PropertyTile property)
    {
        // Basic logic: Buy property if its rent is higher than its cost
        if (property.rentUnimproved > property.cost * 0.2f)  // For example, if rent is more than 20% of the cost
        {
            Debug.Log($"{aiName} decides to buy {property.name} because it's a good investment.");
            return true;
        }

        // Add other conditions here, like property type, or compare rents between properties
        Debug.Log($"{aiName} decides NOT to buy {property.name} because it's not a good investment.");
        return false;
    }

    // Handles non-property tile actions (like landing on special tiles)
    private void HandleNonPropertyTile(int index)
    {
        switch (index)
        {
            case 0: // GO
                Debug.Log($"{aiName} passed GO and collects $200");
                money += 200;
                break;
            case 4: // Income Tax
                Debug.Log($"{aiName} pays Income Tax of $200");
                money -= 200;
                break;
            case 2:
            case 17:
            case 33:
                Debug.Log($"{aiName} landed on Potluck");
                break;
            case 7:
            case 22:
            case 37:
                Debug.Log($"{aiName} landed on Opportunity Knocks");
                break;
            case 20:
                Debug.Log($"{aiName} landed on Free Parking");
                break;
            case 10:
                Debug.Log($"{aiName} is just visiting Jail");
                break;
            case 30:
                Debug.Log($"{aiName} goes to Jail");
                currentWaypointIndex = 10;
                transform.position = waypoints[10].transform.position;
                break;
            default:
                Debug.Log($"{aiName} landed on a normal tile");
                break;
        }
    }

    // Handles the purchase of a property
    public void AIBuyProperty(PropertyTile property)
    {
        Debug.Log($"{aiName} bought {property.name} for ${property.cost}");
        money -= property.cost;
        property.IsOwned = true;
        property.Owner = this.gameObject;
    }

    // Handles paying rent to another player
    public void PayRent(float amount, GameObject owner)
    {
        Debug.Log($"{aiName} pays ${amount} in rent to {owner.name}");
        money -= amount;

        // Transfer money to the property owner (if needed, e.g., another AI agent)
        AIAgent ownerAgent = owner.GetComponent<AIAgent>();
        if (ownerAgent != null)
        {
            ownerAgent.money += amount;
        }
    }

    // Basic AI logic for taking the turn
    public void TakeTurn()
    {
        // Dice roll logic
        int diceRoll = Random.Range(1, 7) + Random.Range(1, 7);
        Debug.Log($"{aiName} rolled a {diceRoll}");
        MoveAI(diceRoll);  // Move based on the dice roll
    }
}
