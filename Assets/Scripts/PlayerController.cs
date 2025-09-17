using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float maxForwardSpeed = 20f;
    [SerializeField] float maxReverseSpeed = 8f;
    [SerializeField] float acceleration = 30f;
    [SerializeField] float deceleration = 25f;
    [SerializeField] float brakeStrength = 60f;
    [SerializeField] float turnSpeed = 140f;

    [Header("Grounding")]
    [SerializeField] LayerMask groundMask = ~0;
    [SerializeField] float rideHeight = 0.5f;
    [SerializeField] float groundCheckDistance = 2f;
    [SerializeField] float groundCastOffset = 0.5f;
    [SerializeField] float alignSpeed = 8f;

    Rigidbody rb;
    float currentSpeed;

    public float CurrentSpeed => currentSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (!rb.isKinematic)
        {
            Debug.LogWarning("PlayerController expects the attached Rigidbody to be kinematic.");
            rb.isKinematic = true;
        }

        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        float throttle = Input.GetAxisRaw("Vertical");
        float steer = Input.GetAxisRaw("Horizontal");

        UpdateSpeed(throttle);

        Quaternion rotation = rb.rotation;
        ApplySteering(steer, ref rotation);

        float dt = Time.fixedDeltaTime;
        Vector3 forward = rotation * Vector3.forward;
        Vector3 position = rb.position + forward * currentSpeed * dt;

        AlignToGround(ref position, ref rotation, forward);

        rb.MovePosition(position);
        rb.MoveRotation(rotation);
    }

    void UpdateSpeed(float throttle)
    {
        float dt = Time.fixedDeltaTime;

        if (throttle > 0f)
        {
            if (currentSpeed < 0f)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakeStrength * dt);
            }

            float targetSpeed = maxForwardSpeed * Mathf.Clamp01(throttle);
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * dt);
            return;
        }

        if (throttle < 0f)
        {
            if (currentSpeed > 0f)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakeStrength * dt);
            }

            float targetSpeed = -maxReverseSpeed * Mathf.Clamp01(-throttle);
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * dt);
            return;
        }

        currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * dt);
    }

    void ApplySteering(float steer, ref Quaternion rotation)
    {
        if (Mathf.Approximately(steer, 0f))
        {
            return;
        }

        if (Mathf.Abs(currentSpeed) < 0.1f)
        {
            return;
        }

        float dt = Time.fixedDeltaTime;
        float direction = Mathf.Sign(currentSpeed);
        float speedFactor = Mathf.Clamp01(Mathf.Abs(currentSpeed) / maxForwardSpeed);
        float yawAngle = steer * direction * turnSpeed * speedFactor * dt;
        rotation *= Quaternion.Euler(0f, yawAngle, 0f);
    }

    void AlignToGround(ref Vector3 position, ref Quaternion rotation, Vector3 forward)
    {
        Vector3 rayOrigin = position + Vector3.up * groundCastOffset;
        float rayLength = groundCheckDistance + rideHeight + groundCastOffset;

        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hitInfo, rayLength, groundMask, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        float dt = Time.fixedDeltaTime;
        Vector3 targetPosition = hitInfo.point + hitInfo.normal * rideHeight;
        position = Vector3.Lerp(position, targetPosition, alignSpeed * dt);

        Vector3 projectedForward = Vector3.ProjectOnPlane(forward, hitInfo.normal);
        if (projectedForward.sqrMagnitude < 0.0001f)
        {
            projectedForward = Vector3.ProjectOnPlane(rotation * Vector3.forward, hitInfo.normal);
        }

        if (projectedForward.sqrMagnitude < 0.0001f)
        {
            projectedForward = Vector3.Cross(hitInfo.normal, rotation * Vector3.right);
        }

        Quaternion targetRotation = Quaternion.LookRotation(projectedForward.normalized, hitInfo.normal);
        rotation = Quaternion.Slerp(rotation, targetRotation, alignSpeed * dt);
    }

    void OnValidate()
    {
        maxForwardSpeed = Mathf.Max(0f, maxForwardSpeed);
        maxReverseSpeed = Mathf.Max(0f, maxReverseSpeed);
        acceleration = Mathf.Max(0f, acceleration);
        deceleration = Mathf.Max(0f, deceleration);
        brakeStrength = Mathf.Max(0f, brakeStrength);
        turnSpeed = Mathf.Max(0f, turnSpeed);
        rideHeight = Mathf.Max(0f, rideHeight);
        groundCheckDistance = Mathf.Max(0f, groundCheckDistance);
        groundCastOffset = Mathf.Max(0f, groundCastOffset);
        alignSpeed = Mathf.Max(0f, alignSpeed);
    }
}
