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
        // Cachea las referencias clave del jugador y el camino actual.
        rb = GetComponent<Rigidbody>();
        road = GameObject.FindGameObjectWithTag("Road").GetComponent<Road>();
        controller = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        // Al tocar el suelo se reinicia el temporizador de caida prolongada.
        if (controller.isGrounded)
        {
            airborneTimer = 0f;
            return;
        }

        airborneTimer += Time.deltaTime;

        // Si pasa demasiado tiempo en el aire se considera derrota.
        if (airborneTimer >= 3f)
        {
            gameOver = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameOver)
        {
            return;
        }
        // Marca el choque como fin de partida y aplica una reaccion fisica.
        gameOver = true;
        gameObject.layer = 6;
        rb.isKinematic = false;
        Vector3 dir = rb.velocity.normalized;
        rb.velocity = Vector3.zero;
        rb.AddForce(dir * 5000f);
        rb.AddTorque(Vector3.right * 5000f);
    }
}
