using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Difficulty : MonoBehaviour
{
    public float maxTurnAngle = 180f;
    float turnAngle = 0f;
    public float maxSlopeAngle = 15f;
    float slopeAngle = 0;
    public float distToMaxDifficulty = 4000f;
    float carSpeed = 2f;
    public float maxCarSpeed = 15f;
    float carSpawnTime = 3f;
    public float minCarSpawnTime = 0.5f;
    Road road;
    CarSpawner carSpawner;
    void Start()
    {
        // Busca los componentes que necesitan ajustes dinamicos.
        road = GameObject.FindGameObjectWithTag("Road").GetComponent<Road>();
        carSpawner = GameObject.Find("Car Spawner").GetComponent<CarSpawner>();

    }

    void Update()
    {
        // Calcula un factor 0-1 basado en la distancia recorrida para escalar los desafios.
        float percent = Mathf.Clamp01(road.traveledDistance / distToMaxDifficulty);
        turnAngle = Mathf.Lerp(0, maxTurnAngle, percent);
        slopeAngle = Mathf.Lerp(0, maxSlopeAngle, percent);
        carSpeed = Mathf.Lerp(1, maxCarSpeed, percent);
        carSpawnTime = Mathf.Lerp(minCarSpawnTime, 3f, 1-percent);

        // Aplica la dificultad progresiva a las mecanicas principales.
        road.maxTurnAngle = turnAngle;
        road.maxSlopeAngle = slopeAngle;
        carSpawner.carSpeed = carSpeed;
        carSpawner.timeBetweenSpawns = carSpawnTime;
    }
}
