using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using Unity.VisualScripting;

public class CarSpawner : MonoBehaviour
{
    
    [SerializeField] RoadGenerator rg;
    public float timeBetweenSpawns = 2f;
    [SerializeField] GameObject[] carPrefabs;
    public List<Car> carInstances = new List<Car>();
    public Queue<Car> carPool = new Queue<Car>();
    float nextSpawnTime = 0;
    public float carSpeed = 1f;
    [SerializeField] float maxPOffset = 20f;
    // Update is called once per frame
    void Update()
    {
        if (Time.time > nextSpawnTime)
        {
            carInstances.Add(SpawnCar());
            nextSpawnTime = Time.time + timeBetweenSpawns;
        }


        for (int i = 0; i < carInstances.Count; i++)
        {
            if (carInstances[i].p <= 0)
            {
                carPool.Enqueue(carInstances[i]);
                carInstances.RemoveAt(i);
                i--;
            }
        }
    }
    
    public Car SpawnCar()
    {
        Car car;
        if (carPool.Count > 0)
        {
            car = carPool.Dequeue();
            car.p = 100f - UnityEngine.Random.Range(0f, maxPOffset);
            car.speed = carSpeed;
            return car;
        }
        int choice = UnityEngine.Random.Range(0, carPrefabs.Length);
        car = Instantiate(carPrefabs[choice]).GetComponent<Car>();
        car.speed = carSpeed;
        car.p = 100f - UnityEngine.Random.Range(0f, maxPOffset);
        return car;
    }

    public Vector3[] SaveCarPositions()
    {
        int count = carInstances.Count;
        Vector3[] positions = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            positions[i] = carInstances[i].gameObject.transform.position;
        }
        return positions;
    }

    public void UpdateCarPositions(Vector3[] positions)
    {
        if (positions.Length != carInstances.Count)
        {
            print("Error updating positions.");
        }

        for (int i = 0; i < positions.Length; i++)
        {
            float3 pLocal = rg.transform.InverseTransformPoint(positions[i]);
            SplineUtility.GetNearestPoint(rg.spline, pLocal, out _, out float t, resolution: 8, iterations: 3);
            carInstances[i].p = t * 100f;
            
        }
    }

}
