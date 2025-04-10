using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DifficultyButton : MonoBehaviour
{
    public void onLevelButton ()
    {
        SceneManager.LoadScene(3);
    }
}
