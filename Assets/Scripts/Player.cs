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
    public bool gameOver = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        road = GameObject.FindGameObjectWithTag("Road").GetComponent<Road>();
    }

    // Update is called once per frame
    void Update()
    {   
    }

    void OnCollisionEnter(Collision collision)
    {
        gameOver = true;
        rb.isKinematic = false;
        rb.AddForce(collision.contacts[0].normal * 500f);
        rb.AddTorque(transform.right * 500f);
    }
}
