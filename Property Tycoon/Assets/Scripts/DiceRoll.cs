using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class DiceRoll : MonoBehaviour
{
    Rigidbody body;
    [SerializeField] private float maxRandomForceValue, startRollingForce;

    public float forceX, forceY, forceZ;
    public bool rolltaken = false;

    public int diceFaceNum;

    private void Awake()
    {
        Initalise();

    }

    private void Update()
    {
        if (body != null)
        {
            if (Input.GetKeyDown(KeyCode.Space)) //trigger the dice roll
            {
                Debug.Log("Roll");
                RollDice();
            }
        }
    }

    public void RollDice()
    {
        body.isKinematic = false;

        forceX = UnityEngine.Random.Range(0, maxRandomForceValue);
        forceY = UnityEngine.Random.Range(0, maxRandomForceValue);
        forceZ = UnityEngine.Random.Range(0, maxRandomForceValue);

        body.AddForce(Vector3.up * startRollingForce);
        body.AddTorque(forceX, forceY, forceZ);
        rolltaken = true;
        Debug.Log("Dice rolled, rolltaken: " + rolltaken); // Debug log for rolltaken

    }

    private void Initalise()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        transform.rotation = new Quaternion(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 306), UnityEngine.Random.Range(0, 360), 0);
        
    }
}
