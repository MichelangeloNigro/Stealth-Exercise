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
    [SerializeField] int trianglesNumber = 1;

    public Mesh FOVMesh;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // Find the player by tag
        FOVMesh = new Mesh();
        FOVMesh.name = "Guard FOV";
        FOVMesh.MarkDynamic();

        fovMeshFilter.mesh = FOVMesh;
    }


    private void CreateMeshFOV(Vector3[] points, Vector2[] uvs)
    {
        FOVMesh.Clear();
        FOVMesh.SetVertices(points);
        FOVMesh.SetUVs(0, uvs);
        FOVMesh.SetTriangles(trianglesN, 0);
        FOVMesh.RecalculateNormals();
        FOVMesh.RecalculateBounds();
    }

    // Update is called once per frame
    void Update()
    {
        trianglesN.Clear();
        List<Vector3> points = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();

        //Si creano e si aggiungono il primo punto e la sua uv, cioè l'origine della guardia, il vertice del triangolo.
        points.Add(fovMeshFilter.transform.InverseTransformPoint(transform.position));
        uvs.Add(new Vector2(0.5f, 0f)); // Guard

        //essendo che con, per esmpio 3 raggi si ottengono 
        for (int x = 0; x <= trianglesNumber; x++)
        {
            //given the number of rays i create the various steps in which the cone is divided
            float t = (float)x / trianglesNumber;
            float angle = Mathf.Lerp(-visionAngle / 2f, visionAngle / 2f, t);
            //we calculate the direction the ray has to take given the angle and the guard position
            Vector3 RayDirection = Quaternion.AngleAxis(angle, Vector3.up) * transform.forward;
            //We check if the vision is not obstructed by obstacles
            bool HitDetected = Physics.Raycast(transform.position, RayDirection, out RaycastHit Hit, visionRange, obstructionMask); // Raycast to the left boundary
            //we decide to either use the max distance point or the point where the vision collide with an obstacle
            Vector3 endPoint = HitDetected ? Hit.point : transform.position + RayDirection * visionRange; // Calculate endpoint of left boundary
            //we firstly add the new point at it's uv, and then create a triangle
            points.Add(fovMeshFilter.transform.InverseTransformPoint(endPoint));
            uvs.Add(new Vector2(t, 1f));
            //senza l'if creeremmo un triangolo 0,0,1 che non ha senso
            if (x > 0)
            {
                addTriangle(0, x, x + 1);
            }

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
