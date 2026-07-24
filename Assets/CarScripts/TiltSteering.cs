using UnityEngine;

public class TiltSteering : MonoBehaviour
{
    private CarMovement car;

    [Header("Tilt Settings")]
    [SerializeField] private float tiltSensitivity = 2f;
    [SerializeField] private float deadZone = 0.2f;
    [SerializeField] private float smooth = 6f;

    private float smoothedTilt;

    void Start()
    {
        car = FindAnyObjectByType<CarMovement>();
    }

    void Update()
    {
        float sensitivity = PlayerPrefs.GetFloat("SteerSensitivity", 1f);

        float rawTilt = Input.acceleration.x * tiltSensitivity * sensitivity;

        if (Mathf.Abs(rawTilt) < deadZone)
            rawTilt = 0f;

        smoothedTilt = Mathf.Lerp(
            smoothedTilt,
            rawTilt,
            smooth * Time.deltaTime
        );

        if (smoothedTilt > 0.05f)
        {
            car.OnRightDown();
            car.OnLeftUp();
        }
        else if (smoothedTilt < -0.05f)
        {
            car.OnLeftDown();
            car.OnRightUp();
        }
        else
        {
            car.OnLeftUp();
            car.OnRightUp();
        }
    }
}
