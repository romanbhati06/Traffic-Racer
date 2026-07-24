using Unity.VisualScripting;
using UnityEngine;

public class EndlessCity : MonoBehaviour
{
    private Transform activeCar;
    // private CarMovement PlayerCar;
    [SerializeField] Transform otherCity;
    [SerializeField] float HalfLength = 253F;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //  PlayerCar = CarReference.Instance.car;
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
    // Update is called once per frame
    void Update()
    {
        UpdateActiveCar();
        if (activeCar.position.z > transform.position.z + HalfLength * 2) {
            transform.position = new Vector3(0,0,otherCity.position.z + HalfLength * 2);
        }
    }
}
