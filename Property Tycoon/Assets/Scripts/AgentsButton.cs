using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AgentsButton : MonoBehaviour
{
    public void onAgentsButton ()
    {
        SceneManager.LoadScene(2);
    }
}