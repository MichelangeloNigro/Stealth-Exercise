using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Speed of the player movement
    [SerializeField] private InputActionReference move; // Input action for movement


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        // Get input from the player
        Vector2 input = move.action.ReadValue<Vector2>();

        // Calculate movement direction
        Vector3 movement = new Vector3(input.x, 0f, input.y).normalized;

        // Move the player
        transform.Translate(movement * speed * Time.fixedDeltaTime, Space.World);
    }
}
