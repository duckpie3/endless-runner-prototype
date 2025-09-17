using UnityEngine;

// Script que controla la camara.
public class CamMovement : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] PlayerController playerController;
    [SerializeField] Vector3 followOffset = new Vector3(0f, 4.5f, -7f);
    [SerializeField] float followSmoothTime = 0.2f;
    [SerializeField] float rotationSmoothTime = 0.15f;
    [SerializeField] float baseLookAhead = 6f;
    [SerializeField] float lookAheadSpeedFactor = 0.35f;
    [SerializeField] float maxLookAhead = 15f;

    Vector3 positionVelocity;
    Vector3 lastTargetPosition;
    bool hasLastTargetPosition;

    void LateUpdate()
    {
        if (!target)
        {
            return;
        }

        float dt = Time.deltaTime;

        Vector3 desiredOffset = target.TransformDirection(followOffset);
        Vector3 desiredPosition = target.position + desiredOffset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref positionVelocity, followSmoothTime, Mathf.Infinity, dt);

        Vector3 focusPoint = CalculateFocusPoint(dt);
        Vector3 lookDirection = (focusPoint - transform.position).normalized;
        if (lookDirection.sqrMagnitude < 0.0001f)
        {
            lookDirection = target.forward;
        }

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1f - Mathf.Exp(-rotationSmoothTime * Mathf.Max(dt, 0.0001f)));

        lastTargetPosition = target.position;
        hasLastTargetPosition = true;
    }

    Vector3 CalculateFocusPoint(float deltaTime)
    {
        Vector3 forward = target.forward;
        Vector3 velocity = Vector3.zero;

        if (playerController != null)
        {
            float speed = Mathf.Abs(playerController.CurrentSpeed);
            velocity = forward * speed;
        }
        else if (hasLastTargetPosition && deltaTime > Mathf.Epsilon)
        {
            velocity = (target.position - lastTargetPosition) / deltaTime;
        }

        if (velocity.sqrMagnitude > 0.01f)
        {
            forward = velocity.normalized;
        }

        float lookAheadDistance = baseLookAhead + velocity.magnitude * lookAheadSpeedFactor;
        lookAheadDistance = Mathf.Clamp(lookAheadDistance, 0f, maxLookAhead);

        return target.position + forward * lookAheadDistance;
    }

    void OnValidate()
    {
        followSmoothTime = Mathf.Max(0f, followSmoothTime);
        rotationSmoothTime = Mathf.Max(0f, rotationSmoothTime);
        baseLookAhead = Mathf.Max(0f, baseLookAhead);
        lookAheadSpeedFactor = Mathf.Max(0f, lookAheadSpeedFactor);
        maxLookAhead = Mathf.Max(baseLookAhead, maxLookAhead);
    }
}
