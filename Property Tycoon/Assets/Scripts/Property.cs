using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Property : MonoBehaviour
{
    public float Price = 200f;
    public bool IsOwned = false;
    public GameObject Owner;  // Reference to the owner (player or AI)
}
