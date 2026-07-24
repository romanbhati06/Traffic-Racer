using System.Collections;
using UnityEngine;

public class Traffic : MonoBehaviour
{
    [SerializeField] private Transform[] Lane;
    [SerializeField] private GameObject[] Vehicle;
    [SerializeField] private GameObject RepairPickup;

    private Transform activeCar;
    private CarMovement playerCar;
    private Rigidbody carRb;

    void Start()
    {
        StartCoroutine(TrafficSpawner());
    }

    void UpdateActiveCar()
    {
        if (activeCar == null || !activeCar.gameObject.activeInHierarchy)
        {
            GameObject[] cars = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject c in cars)
            {
                if (c.activeInHierarchy)
                {
                    activeCar = c.transform;
                    playerCar = activeCar.GetComponent<CarMovement>();
                    carRb = activeCar.GetComponent<Rigidbody>();
                    break;
                }
            }
        }
    }

    IEnumerator TrafficSpawner()
    {
        yield return new WaitForSeconds(2f);

        while (true)
        {
            UpdateActiveCar();

            if (playerCar == null)
            {
                yield return null;
                continue;
            }

            float speed = carRb.linearVelocity.magnitude * 3.6f; // Real km/h

            if (speed > 20f)
            {
                int currentLane = PlayerPrefs.GetInt("Lanes", 0);
                float safeSpeed = Mathf.Max(speed, 1f);
                float dynamicTimer = Random.Range(30f, 50f) / safeSpeed;

                if (currentLane == 0)  SpawnTrafficOneLane();
                else if(currentLane == 1)  SpawnTrafficTwoLane();

                yield return new WaitForSeconds(dynamicTimer);
            }
            else
            {
                yield return new WaitForSeconds(2f);
            }
        }
    }

    void SpawnTrafficOneLane()
    {
        int randomVeh = Random.Range(0, Vehicle.Length);
        int randomLane = Random.Range(0, Lane.Length);

        GameObject gm = Instantiate(Vehicle[randomVeh], Lane[randomLane].position,Quaternion.identity);
        Destroy(gm, 200f);
    }
    void SpawnTrafficTwoLane()
    {
        int randomVeh = Random.Range(0, Vehicle.Length);
        int randomLane = Random.Range(0, Lane.Length);

        Quaternion spawnRot = Quaternion.identity;

        if (randomLane == 0  || randomLane == 1)
        {
            spawnRot = Quaternion.Euler(0f, 180f, 0f);
        }
        
        GameObject gm = Instantiate(Vehicle[randomVeh], Lane[randomLane].position,spawnRot);
        Destroy(gm, 200f);
    }

    // void SpawnRepairPickup()
    // {
    //     if (activeCar == null) return;

    //     int randomLane = Random.Range(0, Lane.Length);

    //     Vector3 spawnPos = new Vector3(
    //         Lane[randomLane].position.x,
    //         Lane[randomLane].position.y,
    //         activeCar.position.z + Random.Range(60f, 120f)
    //     );

    //     Instantiate(RepairPickup, spawnPos, Quaternion.identity);
    //     Debug.Log("Repair Spawned Successfully!");
    // }
}
