using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class GuardVision : MonoBehaviour
{
    private Transform player;

    [Header("Field of View")]
    [SerializeField] private MeshFilter fovMeshFilter;
    [SerializeField] private float visionRange = 10f;
    [SerializeField] private float visionAngle = 45f;
    [SerializeField] private LayerMask obstructionMask;
    [SerializeField, Min(1)] private int trianglesNumber = 10;
    [SerializeField, Min(0)] private int CornerPrecision = 0;


    [Header("Guard Movement")]
    [SerializeField] private float turningSpeed = 1f;
    [SerializeField] private float turningRange = 5f;

    private Mesh FOVMesh;

    private readonly List<Vector3> points = new();
    private readonly List<Vector2> uvs = new();
    private readonly List<int> trianglesN = new();
    private readonly List<HitInfo> raysHit = new();


    private void addTriangle(int vertex, int point1, int point2)
    {
        trianglesN.Add(vertex);
        trianglesN.Add(point1);
        trianglesN.Add(point2);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // Find the player by tag
        FOVMesh = new Mesh();
        FOVMesh.name = "Guard FOV";
        FOVMesh.MarkDynamic();

        fovMeshFilter.mesh = FOVMesh;
    }

    private void CheckPlayerVisibility()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position); // Calculate distance to the player
        if (distanceToPlayer <= visionRange) // Check if the player is within vision range
        {

            Vector3 directionToPlayer = player.position - transform.position;
            directionToPlayer.y = 0f;

            Vector3 forward = transform.forward;
            forward.y = 0f;

            float angleToPlayer = Vector3.Angle(forward, directionToPlayer);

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
    private void CreateMeshFOV()
    {
        points.Clear();
        uvs.Clear();
        trianglesN.Clear();
        raysHit.Clear();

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
            HitInfo current = CastVisionRay(angle);
            raysHit.Add(current);

            if (x > 0)
            {
                HitInfo previous = raysHit[x - 1];
                RefineInterval(previous, current, 0);

            }

            AddVisionPoint(current);
        }

        FOVMesh.Clear();
        FOVMesh.SetVertices(points);
        FOVMesh.SetUVs(0, uvs);
        FOVMesh.SetTriangles(trianglesN, 0);
        FOVMesh.RecalculateNormals();
        FOVMesh.RecalculateBounds();
    }

    private List<Collider> FindNearbyObstacles()
    {
        List<Collider> OnlyVisible = new List<Collider>();
        var allObstacles = Physics.OverlapSphere(transform.position, visionRange, obstructionMask);
        foreach (Collider Obstacle in allObstacles)
        {
            Vector3 directionToObstacle = Obstacle.transform.position - transform.position;
            directionToObstacle.y = 0f;
            Vector3 forward = transform.forward;
            forward.y = 0f;

            float angleToObstacle = Vector3.Angle(forward, directionToObstacle);

            if (angleToObstacle <= visionAngle / 2f)
            {
                OnlyVisible.Add(Obstacle);
                Debug.DrawLine(transform.position,Obstacle.transform.position,Color.blue);
            }
        }
        return OnlyVisible;

    }
    private void RefineInterval(HitInfo previous, HitInfo current, int depth)
    {
        if (depth >= CornerPrecision)
            return;
        float angleToCast = (previous.angle + current.angle) / 2f;
        HitInfo mid = CastVisionRay(angleToCast);

        float leftDifference = Mathf.Abs(previous.Distance - mid.Distance);
        float rightDifference = Mathf.Abs(mid.Distance - current.Distance);

        bool differentCollider =
            previous.target != mid.target ||
            mid.target != current.target;

        if (differentCollider || leftDifference > 2f || rightDifference > 2f)
        {
            Debug.DrawLine(transform.position, mid.point, Color.red);

            RefineInterval(previous, mid, depth + 1);

            AddVisionPoint(mid);

            RefineInterval(mid, current, depth + 1);
        }

    }
    private void AddVisionPoint(HitInfo ray)
    {
        points.Add(fovMeshFilter.transform.InverseTransformPoint(ray.point));

        float u = (ray.angle + visionAngle / 2f) / visionAngle;
        float vmid = ray.Distance / visionRange;

        uvs.Add(new Vector2(u, vmid));

        int lastVertex = points.Count - 1;
        if (points.Count >= 3)
        {
            addTriangle(0, lastVertex - 1, lastVertex);
        }
    }
    private HitInfo CastVisionRay(float angle)
    {
        Vector3 RayDirection =
    Quaternion.AngleAxis(angle, Vector3.up) * transform.forward;

        bool HitDetected = Physics.Raycast(
            transform.position,
            RayDirection,
            out RaycastHit Hit,
            visionRange,
            obstructionMask
        );

        Vector3 endPoint = HitDetected
            ? Hit.point
            : transform.position + RayDirection * visionRange;

        float distance = HitDetected ? Hit.distance : visionRange;
        return new HitInfo(endPoint, HitDetected ? Hit.collider : null, angle, distance);
    }

    // Update is called once per frame
    void Update()
    {
        FindNearbyObstacles();
        CreateMeshFOV();
        CheckPlayerVisibility();
    }
    private void OnDestroy()
    {
        if (FOVMesh != null)
            Destroy(FOVMesh);
    }
}

public struct HitInfo
{
    public float Distance;

    public float angle;
    public Vector3 point;
    public Collider target;

    public HitInfo(Vector3 contactP, Collider targ, float rayAngle, float dist)
    {
        point = contactP;
        Distance = dist;
        target = targ;
        angle = rayAngle;
    }
}