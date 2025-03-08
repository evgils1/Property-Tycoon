using UnityEngine;
using UnityEngine.UI; // Required for UI Button

public class diceSwitcher : MonoBehaviour
{
    public Texture2D[] diceTextures; // Assign six textures in Inspector
    public Renderer rend; // Drag the Plane’s Renderer here manually

    void Start()
    {
        if (diceTextures.Length != 6)
        {
            Debug.LogError("Please assign exactly six textures!");
            return;
        }

        // Optional: Assign renderer automatically
        if (rend == null)
            rend = GetComponent<Renderer>();
    }

    public void RollDice()
    {
        int randomSide = Random.Range(0, 6); // Random number 0-5
        rend.material.mainTexture = diceTextures[randomSide]; // Assign texture
    }
}
