using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Splines;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    Rigidbody rb;
    Road road;
    PlayerController controller;
    public bool gameOver = false;
    float airborneTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        road = GameObject.FindGameObjectWithTag("Road").GetComponent<Road>();
        controller = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            return;
        }

        bool grounded = controller != null ? controller.isGrounded : true;

        if (controller.isGrounded)
        {
            airborneTimer = 0f;
            return;
        }

        airborneTimer += Time.deltaTime;

        if (airborneTimer >= 3f)
        {
            print("Game Over");
            gameOver = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameOver)
        {
            return;
        }
        gameOver = true;
        print("Game Over");
        rb.isKinematic = false;
        rb.AddForce(collision.contacts[0].normal * 500f);
        rb.AddTorque(transform.right * 500f);
    }
}
