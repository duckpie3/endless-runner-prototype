using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.Splines;

public class Car : MonoBehaviour
{
    [SerializeField] SplineContainer container;
    [SerializeField] CarSpawner carSpawner;
    
    public float p = 100f;
    public float speed = 1f;

    float3 position, tangent, upVector;
    float hOffset = 0f;
    [SerializeField] float maxhOffset = 6.5f;

    void Start()
    {
        // Obtiene el spline de la carretera para seguirlo cada cuadro.
        container = GameObject.FindGameObjectWithTag("Road").GetComponent<SplineContainer>();
        // Give the car a random offset from the center of the road
        hOffset = UnityEngine.Random.Range(-maxhOffset, maxhOffset);
    }

    void FixedUpdate()
    {

        // Move the car through the road
        container.Evaluate(p/100, out position, out tangent, out upVector);
        Vector3 forward = new Vector3(tangent.x, tangent.y, tangent.z);
        Vector3 up = new Vector3(upVector.x, upVector.y, -1);
        float3 right = Vector3.Cross(forward, upVector).normalized;
        position += right * hOffset;
        transform.position = position;
        // Asegura que el coche mire hacia la direccion del trafico.
        transform.LookAt(transform.position + -forward);
        p -= Time.deltaTime * speed;
    }
}
