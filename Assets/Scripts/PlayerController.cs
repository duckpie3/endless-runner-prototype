using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float turnSpeed = 140f;
    [SerializeField] float maxForwardSpeed = 20f;
    float maxReverseSpeed = 8f;
    float acceleration = 30f;
    float deceleration = 25f;
    float brakeStrength = 60f;
    float alignSpeed = 8f;

    public bool isGrounded = true;
    Rigidbody rb;
    Player player;
    public float CurrentSpeed;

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
        // Lee entradas y solo permite control cuando el vehiculo esta sobre el suelo.
        float throttle = isGrounded ? Input.GetAxisRaw("Throttle") : 0f;
        float @break = isGrounded ? Input.GetAxisRaw("Break"): 0f; 
        float steer = isGrounded ? Input.GetAxisRaw("Horizontal") : 0f;
        
        lightL.intensity = -@break;
        lightR.intensity = -@break;

        audioSource.volume = CurrentSpeed/100f;

        UpdateSpeed(0.7f + throttle*0.3f + @break*0.2f);

        Quaternion rotation = rb.rotation;
        ApplySteering(steer, ref rotation);

        float dt = Time.fixedDeltaTime;
        Vector3 forward = rotation * Vector3.forward;
        Vector3 position = rb.position + forward * CurrentSpeed * dt;

        AlignToGround(ref position, ref rotation, forward);

        if (!player.gameOver)
        {
            rb.MovePosition(position);
            rb.MoveRotation(rotation);
        }

    }

    // Ajusta la velocidad actual aplicando aceleracion, frenado y desaceleracion natural.
    void UpdateSpeed(float throttle)
    {
        float dt = Time.fixedDeltaTime;

        if (throttle > 0f)
        {
            if (CurrentSpeed < 0f)
            {
                CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, brakeStrength * dt);
            }

            float targetSpeed = maxForwardSpeed * Mathf.Clamp01(throttle);
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * dt);
            return;
        }

        if (throttle < 0f)
        {
            if (CurrentSpeed > 0f)
            {
                CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, brakeStrength * dt);
            }

            float targetSpeed = -maxReverseSpeed * Mathf.Clamp01(-throttle);
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * dt);
            return;
        }

        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, deceleration * dt);
    }

    void ApplySteering(float steer, ref Quaternion rotation)
    {
        if (Mathf.Approximately(steer, 0f))
        {
            return;
        }

        if (Mathf.Abs(CurrentSpeed) < 0.1f)
        {
            return;
        }

        // Gira segun la direccion del movimiento para evitar derrapes al detenerse.
        float dt = Time.fixedDeltaTime;
        float direction = Mathf.Sign(CurrentSpeed);
        float speedFactor = Mathf.Clamp01(Mathf.Abs(CurrentSpeed) / maxForwardSpeed);
        float yawAngle = steer * direction * turnSpeed * speedFactor * dt;
        rotation *= Quaternion.Euler(0f, yawAngle, 0f);
    }

    // Mantiene el vehiculo adherido y alineado con la carretera generada.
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

        // Suaviza la posicion y rotacion para que el coche siga la superficie del terreno.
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
}
