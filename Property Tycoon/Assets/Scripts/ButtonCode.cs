using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class ButtonCode : MonoBehaviour
{
    public static FollowBoardPath boardPath;

    void Start()
    {
        //FollowBoardPath.backButtonClicked = true; 
    }

    public void BackToBoardButton()
    {
       // Debug.Log("Back button clicked from button code: " + FollowBoardPath.backButtonClicked); 
        
        SceneManager.LoadScene("Main Board"); 
    }

}
