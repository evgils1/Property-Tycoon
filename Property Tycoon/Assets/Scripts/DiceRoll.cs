using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DiceRoll : MonoBehaviour
{
    Rigidbody body;
    [SerializeField] private float maxRandomForceValue, startRollingForce;
    
    public float forceX, forceY, forceZ;
    public bool rollTaken = false;
    
    public int diceFaceNum;
    private Renderer diceRenderer;  // Reference to the Renderer component

    private void Awake()
    {
        Initalise();
    }

    private void Update()
    {
        // Detect spacebar press to trigger the dice roll
        if (Input.GetKeyDown(KeyCode.Space) && !rollTaken)
        {
            Debug.Log("Roll");
            ResetDice(); // Reset dice state for the new roll
            ShowDice();
            RollDice();
        }
    }

    // This function is called to make the dice roll
    public void RollDice()
    {
        body.isKinematic = false;
        
        forceX = UnityEngine.Random.Range(0, maxRandomForceValue);
        forceY = UnityEngine.Random.Range(0, maxRandomForceValue);
        forceZ = UnityEngine.Random.Range(0, maxRandomForceValue);
        
        body.AddForce(Vector3.up * startRollingForce);
        body.AddTorque(forceX, forceY, forceZ);
        rollTaken = true;
        
        // Start the coroutine to hide the dice after 5 seconds
        StartCoroutine(HideDiceAfterDelay(5f)); 
    }

    // Coroutine to hide the dice after a delay
    private IEnumerator HideDiceAfterDelay(float delay)
    {
        // Wait for the specified delay time
        yield return new WaitForSeconds(delay);
        
        // Hide the dice after the delay
        HideDice();
        
        rollTaken = false; // Reset rollTaken to allow the next roll
        Debug.Log("Dice hidden after turn.");
    }

    private void ShowDice()
    {
        // Make the dice visible when the spacebar is pressed
        diceRenderer.enabled = true;
    }

    private void HideDice()
    {
        // Hide the dice after the turn is finished
        diceRenderer.enabled = false;
    }

    private void Initalise()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;

        diceRenderer = GetComponent<Renderer>();  // Get the Renderer component to control visibility
        diceRenderer.enabled = false;  // Initially hide the dice
        transform.rotation = new Quaternion(UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 306), UnityEngine.Random.Range(0, 360), 0);
    }

    // Function to reset the dice's physics and state for the new roll
    private void ResetDice()
    {
        // Reset Rigidbody to ensure no residual velocity or angular velocity from the previous roll
        body.velocity = Vector3.zero;  // Reset linear velocity
        body.angularVelocity = Vector3.zero;  // Reset angular velocity

        // Reset rotation to avoid retaining the previous roll's orientation
        transform.position = new Vector3(0f,1f,0f);
        // Reset the dice face number (if you have a way to track the result)
        diceFaceNum = 0;  // Reset the dice face number to an initial state
    }
}
