using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 30f;
    Vector3 velocity;
    public float maxTilt = 30f;
    float currentTilt = 0f;
    // Start is called before the first frame update
    // void Start()
    // {

    // }

    void Update()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");

        Vector3 direction = inputY * Vector3.forward;
        velocity = direction * speed;

        float targetY = inputX * maxTilt;
        currentTilt = Mathf.Lerp(currentTilt, targetY, Time.deltaTime * speed);

        Quaternion steeringRotation = Quaternion.Euler(0f, currentTilt, 0f);
        Quaternion targetRotation = steeringRotation;

        Ray ray = new Ray(transform.position, -transform.up);
        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo))
        {
            Debug.DrawLine(ray.origin, hitInfo.point, Color.red);
            transform.position = hitInfo.point + transform.up;
            Vector3 steeringUp = steeringRotation * Vector3.up;
            Quaternion alignRotation = Quaternion.FromToRotation(steeringUp, hitInfo.normal);
            targetRotation = alignRotation * steeringRotation;
        }
        else
        {
            Debug.DrawLine(ray.origin, ray.origin + ray.direction * 100, Color.green);
        }

        transform.rotation = targetRotation;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Translate(velocity * Time.fixedDeltaTime);
    }
}
