using UnityEngine;

public class GuardVision : MonoBehaviour
{
    private Transform player; // Reference to the player's transform
    [SerializeField] private float visionRange = 10f; // Range of the guard's vision
    [SerializeField] private float visionAngle = 45f; // Angle of the guard's vision cone
    [SerializeField] private LayerMask obstructionMask; // Layer mask for obstacles that can block vision
    [SerializeField] private float turningSpeed=1f; // speed at which the guard turns towards the player
    [SerializeField] private float turningRange = 5f; // Speed of rotation towards the player

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // Find the player by tag
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawLine(transform.position, player.position, Color.red); // Draw a line to the player for debugging

        Vector3 LeftBoundary = Quaternion.AngleAxis(-visionAngle / 2f, Vector3.up) * transform.forward; // Calculate left boundary of vision cone
        Vector3 RightBoundary = Quaternion.AngleAxis(visionAngle / 2f, Vector3.up) * transform.forward; // Calculate right boundary of vision cone

       bool leftHitDetected = Physics.Raycast(transform.position, LeftBoundary, out RaycastHit leftHit, visionRange, obstructionMask); // Raycast to the left boundary
        bool rightHitDetected = Physics.Raycast(transform.position, RightBoundary, out RaycastHit rightHit, visionRange, obstructionMask); // Raycast to the right boundary


        Vector3 endPointLeft= leftHitDetected ? leftHit.point : transform.position + LeftBoundary * visionRange; // Calculate endpoint of left boundary
        Vector3 endPointRight= rightHitDetected ? rightHit.point : transform.position + RightBoundary * visionRange; // Calculate endpoint of right boundary

        Debug.DrawLine(transform.position, endPointLeft, Color.yellow); // Draw the vision cone for debugging
        Debug.DrawLine(transform.position, endPointRight, Color.yellow); // Draw the vision cone for debugging
        float distanceToPlayer = Vector3.Distance(transform.position, player.position); // Calculate distance to the player
        if(distanceToPlayer <= visionRange) // Check if the player is within vision range
        {
            
            Vector3 directionToPlayer = (player.position - transform.position).normalized; // Calculate direction to the player
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer); // Calculate angle to the player

            if(angleToPlayer <= visionAngle / 2f) // Check if the player is within vision angle
            {
                if(!Physics.Linecast(transform.position, player.position, obstructionMask)) // Check for obstructions
                {
                    Debug.Log("Player detected!"); // Player is detected
                    // Add logic for what happens when the player is detected (e.g., alert state)
                }
                else
                {
                    Debug.Log("Player in sight but obstructed!"); // Player is obstructed
                }
            }
        }
    }
}
