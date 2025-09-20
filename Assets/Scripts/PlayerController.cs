using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float maxForwardSpeed = 20f;
    [SerializeField] float maxReverseSpeed = 8f;
    [SerializeField] float acceleration = 30f;
    [SerializeField] float deceleration = 25f;
    [SerializeField] float brakeStrength = 60f;
    [SerializeField] float turnSpeed = 140f;
    [SerializeField] float alignSpeed = 8f;

    public bool isGrounded = true;
    Rigidbody rb;
    Player player;
    float currentSpeed;

    public float CurrentSpeed => currentSpeed;

    Light lightL, lightR;
    AudioSource audioSource;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
        lightL = transform.GetChild(0).GetComponent<Light>();
        lightR = transform.GetChild(1).GetComponent<Light>();
        audioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {   
        float throttle = isGrounded ? Input.GetAxisRaw("Throttle") : 0f;
        float @break = isGrounded ? Input.GetAxisRaw("Break"): 0f; 
        float steer = isGrounded ? Input.GetAxisRaw("Horizontal") : 0f;
        

        lightL.intensity = -@break;
        lightR.intensity = -@break;

        audioSource.volume = currentSpeed/100f;
        UpdateSpeed(0.7f + throttle*0.3f + @break*0.2f);

        Quaternion rotation = rb.rotation;
        ApplySteering(steer, ref rotation);

        float dt = Time.fixedDeltaTime;
        Vector3 forward = rotation * Vector3.forward;
        Vector3 position = rb.position + forward * currentSpeed * dt;

        AlignToGround(ref position, ref rotation, forward);

        if (!player.gameOver)
        {
            rb.MovePosition(position);
            rb.MoveRotation(rotation);
        }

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


        Ray ray = new Ray(transform.position+transform.up, -transform.up);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 2f))
        {
            if (!player.gameOver)
            {
                rb.isKinematic = true;
                isGrounded = true;
            }
        }
        else
        {
            rb.isKinematic = false;
            isGrounded = false;
            return;
        }

        Vector3 targetPosition = hitInfo.point;
        position = Vector3.Lerp(position, targetPosition, alignSpeed * Time.deltaTime);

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
        rotation = Quaternion.Slerp(rotation, targetRotation, alignSpeed * Time.deltaTime);
    }

    void OnValidate()
    {
        maxForwardSpeed = Mathf.Max(0f, maxForwardSpeed);
        maxReverseSpeed = Mathf.Max(0f, maxReverseSpeed);
        acceleration = Mathf.Max(0f, acceleration);
        deceleration = Mathf.Max(0f, deceleration);
        brakeStrength = Mathf.Max(0f, brakeStrength);
        turnSpeed = Mathf.Max(0f, turnSpeed);
        alignSpeed = Mathf.Max(0f, alignSpeed);
    }
}
