using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cards : MonoBehaviour
{
    public Sprite[] potLuckCards; 
    public Sprite[] opportunityKnocksCards; 
    public SpriteRenderer placeHolderCard; 

    [HideInInspector]
    //public string potLuckOrOpportunityKnocks; //string assigned is either : "potLuck" or "opportunityKnocks"

    void Start()
    {
        readPotOrOpportunity(); 
    }

    public void readPotOrOpportunity()
    {
        string path = Application.persistentDataPath + "/potOrOpportunity.txt";
        string content = File.ReadAllText(path); 
        DisplayCard(content); 
    }

    public void DisplayCard(string cardType)
    {
        if(cardType == "pot")
        {
            placeHolderCard.sprite = potLuckCards[0]; 
            ShuffleCards(potLuckCards);
            Debug.Log("Player has drawn pot luck card"); 
        }

        else if(cardType == "opportunity")
        {
            placeHolderCard.sprite = opportunityKnocksCards[0];
            ShuffleCards(opportunityKnocksCards);
            Debug.Log("Player has drawn opportunity knocks card"); 
        }
    }


    public void ShuffleCards(Sprite[] images)
    {
        Sprite temp = images[0]; 

        for(int i =0;i<images.Length-1;i++)
        {
            images[i] = images[i+1]; 
        }

        images[images.Length-1] = temp; 

    }

    /*private string[] words = {"apple", "banana", "cherry", "grape", "orange", "kiwi"};

    void Start()
    {
        string temp = words[0]; 

        for(int i =0;i<words.Length-1;i++)
        {
            words[i] = words[i+1]; 
        }

        words[words.Length-1] = temp; 

        Debug.Log(string.Join(", ", words));
    }*/
}
