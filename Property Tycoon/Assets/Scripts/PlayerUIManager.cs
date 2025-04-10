using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUIManager: MonoBehaviour
{
    public static PlayerUIManager instance;

    [System.Serializable]
    public class PropertyUI
    {
        public int propertyPosition;
        public GameObject player1Panel;
        public GameObject player2Panel;
        public GameObject player3Panel;
        public GameObject player4Panel;
        public GameObject player5Panel;
        public GameObject bankPanel;
    }

    public List<PropertyUI> propertyUIPanels;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        ResetAllPropertyPanels();
    }

    public void ResetAllPropertyPanels() //method on start of game to reset all property icons, all player icons will be disabled
    {
        foreach (var p in propertyUIPanels)
        {
            p.player1Panel?.SetActive(false);
            p.player2Panel?.SetActive(false);
            p.player3Panel?.SetActive(false);
            p.player4Panel?.SetActive(false);
            p.player5Panel?.SetActive(false);
            p.bankPanel?.SetActive(false); //bank starts with all the properties in their possession
        }
    }

    public void ShowPropertyPanel(int position, Player owner)
    {
        var p = propertyUIPanels.Find(p => p.propertyPosition == position);
        if (p != null)
        {
            Debug.LogWarning($"No UI panel found for proeprty at position {position}");
            return;
        }

        if (owner == null)
        {
            p.bankPanel?.SetActive(true);
        }
        else if (owner.name.Contains("1"))
        {
            p.player1Panel?.SetActive(true);
        }
        else if (owner.name.Contains("2"))
        {
            p.player2Panel?.SetActive(true);
        }
        else if (owner.name.Contains("3"))
        {
            p.player3Panel?.SetActive(true);
        }
        else if (owner.name.Contains("4"))
        {
            p.player4Panel?.SetActive(true);
        }
        else if (owner.name.Contains("5"))
        {
            p.player5Panel?.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Unknown User");
        }
    }
}
