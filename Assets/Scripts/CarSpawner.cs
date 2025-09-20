using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] Road road;
    public float timeBetweenSpawns = 2f;
    [SerializeField] GameObject[] carPrefabs;
    public List<Car> carInstances = new List<Car>();
    public Queue<Car> carPool = new Queue<Car>();
    float nextSpawnTime = 0;
    public float carSpeed = 1f;
    [SerializeField] float maxPOffset = 20f;
    void Update()
    {
        // Genera vehiculos periodicamente reutilizando instancias cuando es posible.
        if (Time.time > nextSpawnTime)
        {
            carInstances.Add(SpawnCar());
            nextSpawnTime = Time.time + timeBetweenSpawns;
        }

        for (int i = 0; i < carInstances.Count; i++)
        {
            if (carInstances[i].p <= 0)
            {
                // Devuelve el coche a la cola cuando termina su recorrido.
                carPool.Enqueue(carInstances[i]);
                carInstances.RemoveAt(i);
                i--;
            }
        }
    }
    
    // Obtiene un coche listo para aparecer y lo inicializa con velocidad y progreso.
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

    // Guarda las posiciones actuales para reubicarlas tras regenerar el camino.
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

    // Reproyecta las posiciones guardadas al nuevo spline para conservar el trafico.
    public void UpdateCarPositions(Vector3[] positions)
    {
        if (positions.Length != carInstances.Count)
        {
            print("Error updating positions.");
        }

        for (int i = 0; i < positions.Length; i++)
        {
            float3 pLocal = road.transform.InverseTransformPoint(positions[i]);
            SplineUtility.GetNearestPoint(road.spline, pLocal, out _, out float t, resolution: 8, iterations: 3);
            carInstances[i].p = t * 100f;
            
        }
    }

}
