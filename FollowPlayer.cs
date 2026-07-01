using UnityEngine;
using UnityEngine.InputSystem;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 5, -8);
    private Vector3 offset2 = new Vector3(-0.05643606f, 1.983312f, 0.576623f);
    public InputAction action;
    private float moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        action.Enable();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        moveInput = action.ReadValue<float>();
        if (action.IsPressed())
        {
            transform.position = player.transform.position + offset2;
            transform.rotation = player.transform.rotation;
        }
        else
        {
            transform.position = player.transform.position + offset;
            transform.rotation = Quaternion.Euler(new Vector3(12.4f, -357.798f, 0.546f));
        }

    }
}
