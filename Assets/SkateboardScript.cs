using UnityEngine;
using UnityEngine.InputSystem;


public class SkateboardScript : MonoBehaviour
{

    //Reference to the Rigidbody component of the skateboard
    public Rigidbody2D myRigidbody;
    public float ollieStrength;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.name = "Boardo";
    }

    // Update is called once per frame
    void Update()
    {

        var keyboard = Keyboard.current;
        if(keyboard == null) return;

        if (keyboard.rightArrowKey.isPressed)
        {
        myRigidbody.linearVelocity = Vector3.right * 10;

        Debug.Log("I am pressing right!"); // This will pop up in your Console
    myRigidbody.linearVelocity = new Vector2(10, myRigidbody.linearVelocity.y);
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            myRigidbody.linearVelocity = Vector3.left * ollieStrength;
        }
    
        if (keyboard.upArrowKey.isPressed)
        {
            myRigidbody.linearVelocity = Vector3.up * ollieStrength;
        }

         if (keyboard.downArrowKey.isPressed)
        {
            myRigidbody.linearVelocity = Vector3.down * ollieStrength;
        }

        if (keyboard.spaceKey.isPressed)
        {
            myRigidbody.linearVelocity = Vector3.up * ollieStrength;
        }
    }
}
