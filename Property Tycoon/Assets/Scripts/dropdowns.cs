using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro; 

public class dropdowns : MonoBehaviour
{
    [System.Serializable]
    public class Player
    {
        public string name;
        public int cash;
        public List<string> properties;
    }

    public List<TMP_Dropdown> playerDropdowns; // Assign in Inspector
    public List<Player> players = new List<Player>();

    void Start()
    {
        players.Add(new Player {
        name = "Alice",
        cash = 1500,
        properties = new List<string> { "Boardwalk", "Park Place" }
        });

        players.Add(new Player {
        name = "Bob",
        cash = 1500,
        properties = new List<string> { "Boardwalk", "Park Place" }
        });

        players.Add(new Player {
        name = "Joe",
        cash = 1500,
        properties = new List<string> { "Boardwalk", "Park Place" }
        });

        players.Add(new Player {
        name = "Lucy",
        cash = 1500,
        properties = new List<string> { "Boardwalk", "Park Place" }
        });

        players.Add(new Player {
        name = "Grace",
        cash = 1500,
        properties = new List<string> { "Boardwalk", "Park Place" }
        });


        DisplayPlayerData();
    }

    void DisplayPlayerData()
    {
        for (int i = 0; i < players.Count && i < playerDropdowns.Count; i++)
        {
            Player player = players[i];
            TMP_Dropdown dropdown = playerDropdowns[i];

            dropdown.ClearOptions();

            List<string> options = new List<string>
            {
                player.name
            };

            foreach (string prop in player.properties)
                options.Add($"Property: {prop}");

            dropdown.AddOptions(options);
        }
    }
}
