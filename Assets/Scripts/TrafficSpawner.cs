using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrafficSpawner : MonoBehaviour
{

    [SerializeField] RoadGenerator rg;
    public float timeBetweenSpawns = 2f;

    [SerializeField] GameObject[] carPrefabs;
    public List<CarObstacle> carInstances = new List<CarObstacle>();
    public Queue<CarObstacle> carPool = new Queue<CarObstacle>();
    float nextSpawnTime = 0;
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
    
    public CarObstacle SpawnCar()
    {
        if (carPool.Count > 0)
        {
            CarObstacle car = carPool.Dequeue();
            car.p = 100;
            return car;
        }
        int choice = Random.Range(0, carPrefabs.Length);
        return Instantiate(carPrefabs[choice]).GetComponent<CarObstacle>();
    }

    public void UpdateTrafficPos(){
        float segLen = 100f/rg.numOfSegments;
        foreach (CarObstacle car in carInstances)
        {
            float ep = segLen * 0.003f/car.speed;
            car.p -= segLen + ep;
        }
    }

}
