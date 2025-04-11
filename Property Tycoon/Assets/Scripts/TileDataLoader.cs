using UnityEngine;
using System.IO;

public class TileDataLoader : MonoBehaviour
{
    public GameObject[] waypoints; // our 40 waypoints

    void Start()
    {
        LoadTileDataFromCSV();
    }

    void LoadTileDataFromCSV()
    {
        TextAsset csvFile = Resources.Load<TextAsset>("TileData");
        if (csvFile == null)
        {
            Debug.LogError("CSV file not found in Resources folder!");
            return;
        }

        string[] lines = csvFile.text.Split('\n');

        for (int i = 1; i < lines.Length; i++) // Skip header
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] values = line.Split(',');

            if (values.Length < 13) continue; // Ensure we have enough columns

            int pos;
            if (!int.TryParse(values[0], out pos)) continue;
            if (pos <= 0 || pos > waypoints.Length) continue;

            GameObject tile = waypoints[pos - 1]; // position 1-based in CSV, array is 0-based

            PropertyTile prop = tile.GetComponent<PropertyTile>();
            if (prop == null)
                prop = tile.AddComponent<PropertyTile>();

            prop.posNumber = pos;
            prop.property = values[1];
            prop.group = values[2];
            prop.action = values[3];

            // Handling "Can be bought" column (Yes/No -> boolean)
            bool canBeBought = (values[4].Trim() == "Yes");
            prop.canBeBought = canBeBought;

            // Parsing costs and rents (assuming proper formatting in CSV)
            int.TryParse(Sanitize(values[5]), out prop.cost);
            int.TryParse(Sanitize(values[6]), out prop.rentUnimproved);
            int.TryParse(Sanitize(values[7]), out prop.oneHouseImproved);
            int.TryParse(Sanitize(values[8]), out prop.twoHouseImproved);
            int.TryParse(Sanitize(values[9]), out prop.threeHouseImproved);
            int.TryParse(Sanitize(values[10]), out prop.fourHouseImproved);
            int.TryParse(Sanitize(values[11]), out prop.oneHotel);

            // Optionally, log the data for debugging
            Debug.Log($"Loaded property {prop.property} (Pos: {prop.posNumber}), Cost: {prop.cost}, Rent (Unimproved): {prop.rentUnimproved}");
        }

        Debug.Log("✅ Tile data loaded from CSV!");
    }

    // Sanitize input to clean unwanted characters and convert to a proper numeric string
    string Sanitize(string input)
    {
        if (string.IsNullOrEmpty(input)) return "0";
        string cleaned = input.Replace("�", "").Replace("£", "").Replace("$", "").Trim();
        float f;
        if (float.TryParse(cleaned, out f))
            return Mathf.RoundToInt(f).ToString();
        return "0"; // return "0" if parsing fails
    }
}
