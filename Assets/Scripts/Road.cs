using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(SplineExtrude))]
public class Road : MonoBehaviour
{
    [SerializeField] CarSpawner carSpawner;
    public float segmentLength = 5f;
    public float maxTurnAngle = 30f;
    public float tangentLength = 2f;
    public float maxSlopeAngle = 10f;
    public int numOfSegments = 8;

    float3 kForward = new float3(0f, 0f, 1f);
    float3 kUp = new float3(0f, 1f, 0f);

    SplineContainer container;
    public Spline spline;
    public float roadLength;
    float3 currentPosition;
    quaternion currentRotation = quaternion.identity;
    Transform playerTransform;
    Player player;
    public float normalizedPlayerPos = 0f;
    float prevDistance;
    float deltaDistance;
    public float traveledDistance = 0f;

    void Start()
    {
        // Inicializa el spline y genera los primeros segmentos de carretera.
        container = GetComponent<SplineContainer>();
        spline = container.Splines[0];
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        playerTransform = player.transform;
        GetComponent<SplineExtrude>().RebuildOnSplineChange = true;
        InitializeStateFromSpline();
        InitializeRoad();
        roadLength = container.CalculateLength();
        prevDistance = roadLength * normalizedPlayerPos;
    }

    void Update()
    {
        deltaDistance = roadLength * normalizedPlayerPos - prevDistance;
        prevDistance = roadLength * normalizedPlayerPos;

        if (spline.Count > 0)
        {
            ClosestOnSpline(playerTransform, out normalizedPlayerPos, out _, out _);
        }
        if (normalizedPlayerPos > 0.4)
        {
            // Cuando el jugador avanza lo suficiente se agrega un nuevo tramo y se reposicionan los coches.
            Vector3[] carPositions = carSpawner.SaveCarPositions();
            AddRoadSegment();
            spline.RemoveAt(0);
            carSpawner.UpdateCarPositions(carPositions);
            prevDistance = 0f;
        }
        if (!player.gameOver)
        {
            traveledDistance += deltaDistance;
        }
        
    }


    void InitializeRoad()
    {
        // Preconstruye varios segmentos para evitar huecos al comenzar.
        for (int i = 0; i < numOfSegments; i++)
        {
            AddRoadSegment();
        }
    }

    void InitializeStateFromSpline()
    {
        int knotCount = spline.Count;
        if (knotCount == 0)
        {
            currentPosition = float3.zero;
            currentRotation = quaternion.identity;
            return;
        }

        currentPosition = spline[knotCount - 1].Position;

        if (knotCount >= 2)
        {
            float3 prevPosition = spline[knotCount - 2].Position;
            float3 direction = math.normalizesafe(currentPosition - prevPosition, kForward);
            currentRotation = quaternion.LookRotationSafe(direction, kUp);
        }
        else
        {
            currentRotation = quaternion.identity;
        }
    }

    // Genera un nuevo tramo con variacion en giro y pendiente.
    void AddRoadSegment()
    {
        int lastIndex = spline.Count - 1;
        BezierKnot lastKnot = spline[lastIndex];

        float3 previousForward = math.normalizesafe(math.mul(currentRotation, kForward), kForward);

        float yawAngle = UnityEngine.Random.Range(-maxTurnAngle, maxTurnAngle);
        quaternion yawRotation = quaternion.AxisAngle(kUp, math.radians(yawAngle));
        currentRotation = math.mul(yawRotation, currentRotation);

        if (maxSlopeAngle > 0f)
        {
            float slopeAngle = UnityEngine.Random.Range(-maxSlopeAngle, maxSlopeAngle);
            if (!Mathf.Approximately(slopeAngle, 0f))
            {
                float3 rightAxis = math.normalizesafe(math.mul(currentRotation, new float3(1f, 0f, 0f)), new float3(1f, 0f, 0f));
                quaternion pitchRotation = quaternion.AxisAngle(rightAxis, math.radians(slopeAngle));
                currentRotation = math.mul(pitchRotation, currentRotation);
            }
        }

        float3 newForward = math.normalizesafe(math.mul(currentRotation, kForward), kForward);
        float3 averageForward = math.normalizesafe(previousForward + newForward, newForward);
        float3 newPosition = currentPosition + averageForward * segmentLength;

        lastKnot.TangentOut = previousForward * tangentLength;
        spline[lastIndex] = lastKnot;

        BezierKnot newKnot = new BezierKnot(newPosition)
        {
            TangentIn = -newForward * tangentLength,
            TangentOut = newForward * tangentLength,
            Rotation = quaternion.identity
        };

        spline.Add(newKnot);

        currentPosition = newPosition;
    }


    public void ClosestOnSpline(Transform transform, out float t, out Vector3 pointW, out Vector3 tangentW)
    {
        var spline = container.Spline;

        // Get object's position in the spline's LOCAL space
        float3 pLocal = container.transform.InverseTransformPoint(playerTransform.position);

        // Project to the spline
        float3 nearestLocal;
        SplineUtility.GetNearestPoint(spline, pLocal, out nearestLocal, out t, resolution: 8, iterations: 3);  // t is normalized

        // Convert back to world (or use the container’s world evaluators)
        pointW = container.EvaluatePosition(spline, t);
        tangentW = container.EvaluateTangent(spline, t);
    }
}
