using UnityEngine;
using UnityEngine.UI;

public class SpeedoMeter : MonoBehaviour
{
    [SerializeField] private RectTransform needle;

    private Transform activeCar;
    private Rigidbody carRb;

    public float maxSpeed = 100f;

    public float minAngle = 0f;
    public float maxAngle = 300f;

    void Update()
    {
        UpdateActiveCar();
        UpdateNeedle();
    }

    void UpdateActiveCar()
    {
        // If current car is null OR it became inactive
        if (activeCar == null || !activeCar.gameObject.activeInHierarchy)
        {
            GameObject[] cars = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject c in cars)
            {
                if (c.activeInHierarchy)
                {
                    activeCar = c.transform;
                    carRb = activeCar.GetComponent<Rigidbody>();   // assign rb here
                    break;
                }
            }
        }
    }

    void UpdateNeedle()
    {
        if (carRb == null) return;

        float speed = carRb.linearVelocity.magnitude * 2.23694f; 

        float angle = Mathf.Lerp(minAngle, maxAngle, speed / maxSpeed);

        needle.localRotation = Quaternion.Euler(0, 0, -angle);
    }
}
