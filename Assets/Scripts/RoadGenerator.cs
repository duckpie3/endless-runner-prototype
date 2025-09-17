using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using Unity.VisualScripting;

[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(SplineExtrude))]
public class RoadGenerator : MonoBehaviour
{
    [SerializeField] float segmentLength = 5f;
    [SerializeField] float maxTurnAngle = 30f;
    [SerializeField] float tangentLength = 2f;
    [SerializeField] float maxSlopeAngle = 10f;
    [SerializeField] int numOfSegments = 8;

    static readonly float3 kForward = new float3(0f, 0f, 1f);
    static readonly float3 kUp = new float3(0f, 1f, 0f);

    SplineContainer container;
    Spline spline;
    float3 currentPosition;
    quaternion currentRotation = quaternion.identity;
    Transform player;

    Vector3 point, tangent;
    float p = 0;

    void Start()
    {
        container = GetComponent<SplineContainer>();
        spline = container.Splines[0];
        player = GameObject.FindGameObjectWithTag("Player").transform;
        InitializeStateFromSpline();
        InitializeRoad();
    }

    void Update()
    {
        
        if (spline.Count > 0)
        {
            ClosestOnSpline(out p, out point, out tangent);
        }
        if (p > 0.4)
        {
            AddRoadSegment();
            spline.RemoveAt(0);
        }
    }


    void InitializeRoad()
    {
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

    void AddRoadSegment()
    {
        if (spline.Count == 0)
            return;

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

    // Returns normalized t [0..1], world-space point and tangent on the spline
    void ClosestOnSpline(out float t, out Vector3 pointW, out Vector3 tangentW)
    {
        var spline = container.Spline;

        // Get object's position in the spline's LOCAL space
        float3 pLocal = container.transform.InverseTransformPoint(player.position);

        // Project to the spline
        float3 nearestLocal;
        SplineUtility.GetNearestPoint(spline, pLocal, out nearestLocal, out t, resolution: 8, iterations: 3);  // t is normalized

        // Convert back to world (or use the container’s world evaluators)
        pointW = container.EvaluatePosition(spline, t);
        tangentW = container.EvaluateTangent(spline, t);
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawSphere(point, .5f);
    }
}
