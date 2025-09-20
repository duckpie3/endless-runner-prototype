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
    // Start is called before the first frame update
    void Start()
    {
        road = GameObject.FindGameObjectWithTag("Road").GetComponent<Road>();
        carSpawner = GameObject.Find("Car Spawner").GetComponent<CarSpawner>();

    }

    // Update is called once per frame
    void Update()
    {
        float percent = Mathf.Clamp01(road.traveledDistance / distToMaxDifficulty);
        turnAngle = Mathf.Lerp(0, maxTurnAngle, percent);
        slopeAngle = Mathf.Lerp(0, maxSlopeAngle, percent);
        carSpeed = Mathf.Lerp(1, maxCarSpeed, percent);
        carSpawnTime = Mathf.Lerp(minCarSpawnTime, 3f, 1-percent);

        road.maxTurnAngle = turnAngle;
        road.maxSlopeAngle = slopeAngle;
        carSpawner.carSpeed = carSpeed;
        carSpawner.timeBetweenSpawns = carSpawnTime;
    }
}
