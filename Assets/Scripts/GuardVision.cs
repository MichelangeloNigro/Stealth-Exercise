using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class GuardVision : MonoBehaviour
{
    private Transform player; // Reference to the player's transform
    [SerializeField] MeshFilter fovMeshFilter;
    [SerializeField] private float visionRange = 10f; // Range of the guard's vision
    [SerializeField] private float visionAngle = 45f; // Angle of the guard's vision cone
    [SerializeField] private LayerMask obstructionMask; // Layer mask for obstacles that can block vision
    [SerializeField] private float turningSpeed = 1f; // speed at which the guard turns towards the player
    [SerializeField] private float turningRange = 5f; // Speed of rotation towards the player

    private List<int> trianglesN = new List<int>();

    private void addTriangle(int vertex, int point1, int point2)
    {
        trianglesN.Add(vertex);
        trianglesN.Add(point1);
        trianglesN.Add(point2);
    }
    [SerializeField] int rays = 1;

    public Mesh FOVMesh;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // Find the player by tag
    }


    private void CreateMeshFOV(Vector3[] vertex, Vector2[] uvs)
    {
        FOVMesh = new Mesh
        {
            vertices = vertex,
            uv = uvs,
            triangles = trianglesN.ToArray()
        };
        FOVMesh.RecalculateNormals();
        fovMeshFilter.mesh = FOVMesh;
    }

    // Update is called once per frame
    void Update()
    {
        trianglesN.Clear();
        List<Vector3> points = new List<Vector3>();
        points.Add(fovMeshFilter.transform.InverseTransformPoint(transform.position));
        Debug.DrawLine(transform.position, player.position, Color.red); // Draw a line to the player for debugging
        List<Vector2> uvs = new List<Vector2>()
         {
            new Vector2(0.5f, 0f), // Guard: tip
            new Vector2(0f, 1f)   // Left endpoint
        };


        Vector3 LeftBoundary = Quaternion.AngleAxis(-visionAngle / 2f, Vector3.up) * transform.forward; // Calculate left boundary of vision cone
        Vector3 RightBoundary = Quaternion.AngleAxis(visionAngle / 2f, Vector3.up) * transform.forward; // Calculate right boundary of vision cone

        bool leftHitDetected = Physics.Raycast(transform.position, LeftBoundary, out RaycastHit leftHit, visionRange, obstructionMask); // Raycast to the left boundary
        bool rightHitDetected = Physics.Raycast(transform.position, RightBoundary, out RaycastHit rightHit, visionRange, obstructionMask); // Raycast to the right boundary


        Vector3 endPointLeft = leftHitDetected ? leftHit.point : transform.position + LeftBoundary * visionRange; // Calculate endpoint of left boundary
        Vector3 endPointRight = rightHitDetected ? rightHit.point : transform.position + RightBoundary * visionRange; // Calculate endpoint of right boundary
        points.Add(fovMeshFilter.transform.InverseTransformPoint(endPointLeft));

        Debug.DrawLine(transform.position, endPointLeft, Color.yellow); // Draw the vision cone for debugging
        Debug.DrawLine(transform.position, endPointRight, Color.yellow); // Draw the vision cone for debugging
        List<Vector3> leftPoints = new List<Vector3>();
        List<Vector3> rightPoints = new List<Vector3>();
        for (var x = 0; x < rays; x++)
        {
            float rayintermidiate = (visionAngle / 2f) / (rays + 1);
            Vector3 boundright = transform.position + (Quaternion.AngleAxis(rayintermidiate * (x + 1), Vector3.up) * transform.forward) * visionRange;
            Vector3 boundLeft = transform.position + (Quaternion.AngleAxis(-rayintermidiate * (x + 1), Vector3.up) * transform.forward) * visionRange;
            bool leftHitIntermidiateDetected = Physics.Raycast(transform.position,
            (boundLeft - transform.position).normalized,
            out RaycastHit leftHitIntermediate,
            visionRange,
            obstructionMask); // Raycast to the left boundary
            bool rightHitIntermidaiteDetected = Physics.Raycast(transform.position,
    (boundright - transform.position).normalized,
    out RaycastHit rightHitIntermediate,
    visionRange,
    obstructionMask); // Raycast to the right boundary


            Vector3 endPointLeftIntermediate =
                leftHitIntermidiateDetected ? leftHitIntermediate.point : boundLeft;

            Vector3 endPointRightIntermediate =
                rightHitIntermidaiteDetected ? rightHitIntermediate.point : boundright;

            rightPoints.Add(fovMeshFilter.transform.InverseTransformPoint(endPointRightIntermediate));
            leftPoints.Add(fovMeshFilter.transform.InverseTransformPoint(endPointLeftIntermediate));

        }
        points.AddRange(leftPoints.AsEnumerable().Reverse());
        points.AddRange(rightPoints);
        points.Add(fovMeshFilter.transform.InverseTransformPoint(endPointRight));
        uvs.Clear();
        uvs.Add(new Vector2(0.5f, 0f)); // Guard

        for (int i = 1; i < points.Count; i++)
        {
            float u = (float)(i - 1) / (points.Count - 2);
            uvs.Add(new Vector2(u, 1f));
        }
        for (int i = 1; i < points.Count - 1; i++)
        {
            addTriangle(0, i, i + 1);
        }


        CreateMeshFOV(points.ToArray(), uvs.ToArray());
        float distanceToPlayer = Vector3.Distance(transform.position, player.position); // Calculate distance to the player
        if (distanceToPlayer <= visionRange) // Check if the player is within vision range
        {

            Vector3 directionToPlayer = (player.position - transform.position).normalized; // Calculate direction to the player
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer); // Calculate angle to the player

            if (angleToPlayer <= visionAngle / 2f) // Check if the player is within vision angle
            {
                if (!Physics.Linecast(transform.position, player.position, obstructionMask)) // Check for obstructions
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
