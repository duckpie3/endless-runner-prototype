using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Difficulty : MonoBehaviour
{
    public float maxTurnAngle = 180f;
    float turnAngle = 0f;
    public float maxSlopeAngle = 15f;
    float slopeAngle = 0;
    public float maxDifficultyTime = 100f;
    float carSpeed = 2f;
    public float maxCarSpeed = 15f;
    float carSpawnTime = 3f;
    public float minCarSpawnTime = 0.5f;
    RoadGenerator rg;
    CarSpawner cs;
    // Start is called before the first frame update
    void Start()
    {
        rg = GameObject.FindGameObjectWithTag("Road").GetComponent<RoadGenerator>();
        cs = GameObject.Find("Car Spawner").GetComponent<CarSpawner>();

    }

    // Update is called once per frame
    void Update()
    {
        float percent = Mathf.Clamp01(Time.time / maxDifficultyTime);
        turnAngle = Mathf.Lerp(0, maxTurnAngle, percent);
        slopeAngle = Mathf.Lerp(0, maxSlopeAngle, percent);
        carSpeed = Mathf.Lerp(1, maxCarSpeed, percent);
        carSpawnTime = Mathf.Lerp(minCarSpawnTime, 3f, 1-percent);

        rg.maxTurnAngle = turnAngle;
        rg.maxSlopeAngle = slopeAngle;
        cs.carSpeed = carSpeed;
        cs.timeBetweenSpawns = carSpawnTime;
    }
}
