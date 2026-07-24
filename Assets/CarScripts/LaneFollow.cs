using System.Security.Cryptography;
using Unity.Mathematics;
using UnityEngine;

public class LaneFollow : MonoBehaviour
{
    private Transform activeCar;
    // private CarMovement PlayerCar;
    [SerializeField] float offset = 25f;
    void Start()
    {
        // PlayerCar = CarReference.Instance.car;
    }
    void FixedUpdate()
    {
        UpdateActiveCar();
        Follow();
    }
    void UpdateActiveCar()
    {
        // If current car is null OR it became inactive
        if (activeCar == null || !activeCar.gameObject.activeInHierarchy)
        {
            // Find all cars with tag
            GameObject[] cars = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject car in cars)
            {
                if (car.activeInHierarchy)
                {
                    activeCar = car.transform; // Set new active car
                    break;
                }
            }
        }
    }
    void Follow()
    {
            Vector3 CameraPos = transform.position;
            CameraPos.z = activeCar.transform.position.z + offset;
            transform.position = CameraPos;
    }
}
