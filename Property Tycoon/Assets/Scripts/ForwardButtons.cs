using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ForwardButtons : MonoBehaviour
{
    public void onButton ()
    {
        SceneManager.LoadScene(1);
    }
}
