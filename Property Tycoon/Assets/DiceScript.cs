using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceScript : MonoBehaviour
{

    public float throwForce = 5f;      // Upward force when thrown
    public float torqueForce = 10f;    // Spinning force
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>(); // Get Rigidbody component
    }

    public void RollDice()
    {
        // Reset velocity to avoid accumulation of forces
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Apply a small upward force
        rb.AddForce(Vector3.up * throwForce, ForceMode.Impulse);

        // Apply random spin (torque) in all directions
        rb.AddTorque(
            Random.Range(-torqueForce, torqueForce),
            Random.Range(-torqueForce, torqueForce),
            Random.Range(-torqueForce, torqueForce),
            ForceMode.Impulse
        );
    }

    
    /*private float shakeDuration = 2f;
    private float shakeAmount = 0.3f;
    private float rotationAmount = 30f; 


    private Quaternion originalRotation; 
    private Vector3 originalPosition;

    private void Awake()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    public void ShakeAndRotate()
    {
        StopAllCoroutines(); // Stop any previous movement
        StartCoroutine(ShakeAndRotateCoroutine());
    }

    private IEnumerator ShakeAndRotateCoroutine()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;

            // Apply random small movement
            transform.localPosition = originalPosition + (Vector3)Random.insideUnitSphere * shakeAmount;

            // Apply random rotation on all axes
            transform.localRotation = originalRotation * Quaternion.Euler(
                Random.Range(-rotationAmount, rotationAmount),
                Random.Range(-rotationAmount, rotationAmount),
                Random.Range(-rotationAmount, rotationAmount)
            );

            yield return null;
        }

        // Reset position and rotation after shake
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
    }*/

}
