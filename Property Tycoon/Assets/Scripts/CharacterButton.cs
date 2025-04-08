using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterButton : MonoBehaviour
{
    public void onCharacterButton ()
    {
        SceneManager.LoadScene(4);
    }
}

