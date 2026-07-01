using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movment tuning (editable in Inspector)
    public float speed = 5.0f;
    public float turnSpeed = 100f;

    // Input System action exposed in Inspector for binding
    public InputAction moveAction;

    // Current input value (x = left/right, y = forward/back)
    private Vector2 moveInput;

    // Start is called once before the first execution of Update
    void Start()
    {
        // Enable the MoveAction so it starts reading input
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read to 2D vector from the MoveAction
        moveInput = moveAction.ReadValue<Vector2>();

        // Move forward/back along local Z using the y component
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);

        // Rotate around local Y (yaw) using the x Componenet
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * moveInput.x);
    }
}