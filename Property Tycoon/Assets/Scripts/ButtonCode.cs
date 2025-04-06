using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonCode : MonoBehaviour
{
    public void BackToBoardButton()
    {
        SceneManager.LoadScene("Main Board"); 
    }

}
