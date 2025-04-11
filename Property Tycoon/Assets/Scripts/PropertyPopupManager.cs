using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PropertyPopupManager : MonoBehaviour
{
    public static PropertyPopupManager Instance;

    public GameObject popupPanel;
    public TextMeshPro popupText;
    public Button yesButton;
    public Button noButton;

    private BoardSpace currentProperty;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        popupPanel.SetActive(false); //hide the panel when not in use

        yesButton.onClick.AddListener(OnYesButtonClicked);
        noButton.onClick.AddListener(OnNoButtonClicked);
    }

    public void ShowPopup(BoardSpace property)
    {
        currentProperty = property;

        popupText.text = $"Do you want to buy {property.propName} for ${property.cost}";

        popupPanel.SetActive(true);
    }

    private void OnYesButtonClicked()
    {

        Player currentplayer = GameManager.instance.GetCurrentPlayer();
        if (BankManager.instance.TransferFromPlayer(currentProperty.Owner, currentProperty.cost))
        {
            
            currentProperty.Owner = currentplayer ;
            
            popupPanel.SetActive(false);

        }
        else
        {
            Debug.Log("Not enough Funds");
        }
    }

    private void OnNoButtonClicked()
    {
        popupPanel?.SetActive(false);
    }
}
