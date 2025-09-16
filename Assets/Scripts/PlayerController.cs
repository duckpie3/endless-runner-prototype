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
        transform.rotation = Quaternion.identity;
        transform.Rotate(transform.up, currentTilt);

    }
    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Translate(velocity * Time.fixedDeltaTime);
    }
}
