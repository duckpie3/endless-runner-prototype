using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

// Script que controla la camara.
public class CamMovement : MonoBehaviour
{
    Transform jugador;
    public float smoothTime = 0.2f;

    Vector3 relativePos;
    Vector3 velocity;
    void Awake()
    {

        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        // la posicion del jugador relativo a la camara
        relativePos = transform.position - jugador.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 targetPos = jugador.position + relativePos;
        // Suaviza el movimiento
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);
    }
}
