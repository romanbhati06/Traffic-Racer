using System.Linq.Expressions;
using UnityEngine;

public class CarMovement : MonoBehaviour
{
    // Wheel's Colliders
    [SerializeField] private WheelCollider frc;
    [SerializeField] private WheelCollider flc;
    [SerializeField] private WheelCollider brc;
    [SerializeField] private WheelCollider blc;
    // Actual Wheels
    [SerializeField] private Transform frt;
    [SerializeField] private Transform brt;
    [SerializeField] private Transform flt;
    [SerializeField] private Transform blt;
    // Rigidbody and Center of Mass
    [SerializeField] private Transform COM;
    private Transform activeCar;
    // [SerializeField] private GameObject startGame;
    private UIManager UI;
    private Rigidbody rb;
    // Car Speed and Steering
    [SerializeField] private float MotorSpeed;
    [SerializeField] private float maxSteer;
    [SerializeField] private float minSteer;
    private float SteerAngle;
    [SerializeField] private float steerSpeed;
    [SerializeField] private float maxRotation = 20f;
    [SerializeField] private float minRotation = 10f;
    private float currentSteerAngle = 0f;
    // Input Variables
    private float moveX;
    private float moveZ;
    // Brake Variables
    private float currentBrake = 0f;
    private float brakeForce;
    private float brakeSpeed = 10f;
    public bool canBrake;
    // Speed control
    public float baseSpeed;         // Base speed when no input
    public float acceleration;      // How fast car changes speed
    [SerializeField] private GameObject Headlights;
    private float targetSpeed;
    private float currentSpeed;
    private float maxSpeed;
    private float Min;
    public bool isGameover;
    public bool isStart;
    public bool isRetry;
    [Header("Finish Stop Settings")]
    [SerializeField] private float finishDecelSpeed = 2.5f;   // how fast speed reduces
    [SerializeField] private float finishBrakeForce = 6000f;
    private CarHealth car;
    public float MaxHealth = 70;
    public float CurrentHealth;

    private bool isAccelerating = false;
    private bool isBraking = false;
    private bool isTurningLeft = false;
    private bool isTurningRight = false;
    private bool isResume = false;
    public bool isgameComplete = false;
    public bool isOneBossRunning = false;
    public bool isTwoBossRunning = false;
    // public bool gameFinish = false;
    private bool hasStopped = false;
    private float downForce = 60f;
    
    void Awake()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);

        if (currentLevel == 2)    Headlights.SetActive(true);
        else                      Headlights.SetActive(false);

        rb = GetComponent<Rigidbody>();
        UI = FindFirstObjectByType<UIManager>();
        car = FindFirstObjectByType<CarHealth>();
        // Debug.Log("ControlType = " + PlayerPrefs.GetInt("ControlType", 0));
    }

    void Start()
    {
        rb.centerOfMass = COM.localPosition;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        car.SetMaxHealth(MaxHealth);
        CurrentHealth = MaxHealth;
        maxSpeed = 0f;
        Min = 5f; 
        isGameover = false;
        isRetry = false;
        Time.timeScale = 1f;
        COM.localPosition = new Vector3(0, -0.15f, 0);
        canBrake = false;
        brakeForce = 15000f;
        isgameComplete = false;
        isOneBossRunning = false;
        isTwoBossRunning = false;
    }
    void FixedUpdate()
    {
        if (isgameComplete)
        {
            StopCar();
            return;
        }
        UpdateActiveCar();
        PreventFlying();
        GetInput();
        Motor();
        Steering();
        WheelUpdate();
        CanBrake();
        ApplyBrake();
        PowerSteering();
        Damage();
        rb.angularVelocity = Vector3.zero;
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
    void PreventFlying()
    {
         rb.AddForce(downForce * rb.linearVelocity.magnitude * -transform.up);
    }
    void GetInput()
    {
        if (isgameComplete)
        {
            moveX = 0f;
            moveZ = 0f;
            return;
        }
    #if UNITY_EDITOR || UNITY_STANDALONE
        // For PC / Editor Testing
        moveX = Input.GetAxisRaw("Horizontal");
        moveZ = Input.GetAxisRaw("Vertical");
    #else
        // For Mobile Controls
        moveX = 0;
        moveZ = 0;

        if (isAccelerating) moveZ = 1;
        if (isBraking) moveZ = -1;
        if (isTurningLeft) moveX = -1;
        if (isTurningRight) moveX = 1;
    #endif
    }
    // void Motor()
    // {
    //     float speed = rb.linearVelocity.magnitude * 3.6f;

    //     float targetTorque = 0f;

    //     if (moveZ > 0)
    //         targetTorque = MotorSpeed;
    //     else
    //         targetTorque = baseSpeed;

    //     currentSpeed = Mathf.Lerp(
    //         currentSpeed,
    //         targetTorque,
    //         acceleration * Time.fixedDeltaTime
    //     );

    //     if (speed > 180f)
    //         currentSpeed *= 0.98f;

    //     float steerFactor = 1f - Mathf.Abs(moveX) * 0.2f;
    //     steerFactor = Mathf.Clamp(steerFactor, 0.85f, 1f);

    //     brc.motorTorque = currentSpeed / steerFactor;
    //     // brc.motorTorque = currentSpeed;
    //     blc.motorTorque = currentSpeed / steerFactor;
    //     // blc.motorTorque = currentSpeed;
    // // }
    void Motor()
    {
        float speed = rb.linearVelocity.magnitude * 3.6f;

        float targetTorque;

        if (moveZ > 0)  targetTorque = MotorSpeed;
        else            targetTorque = baseSpeed;

        currentSpeed = Mathf.Lerp(currentSpeed , targetTorque , acceleration * Time.fixedDeltaTime);

        if (speed > 180f)   currentSpeed *= 0.98f;

        float steerFactor = 1f - Mathf.Abs(moveX) * 0.2f;
        steerFactor = Mathf.Clamp(steerFactor, 0.8f, 1f);

        brc.motorTorque = currentSpeed / steerFactor;
        blc.motorTorque = currentSpeed / steerFactor;
    }


    void Steering()
    {
        float maxSteerAngle = Mathf.Lerp(maxSteer, minSteer, rb.linearVelocity.magnitude / MotorSpeed);

        float targetSteerAngle = maxSteerAngle * moveX;
        currentSteerAngle = Mathf.Lerp(currentSteerAngle , targetSteerAngle , steerSpeed * Time.fixedDeltaTime);

        frc.steerAngle = currentSteerAngle;
        flc.steerAngle = currentSteerAngle;

        float turnStrength = moveX * maxSteerAngle * maxSteerAngle * 0.025f;
        Quaternion turnRotation = Quaternion.Euler(0f, turnStrength, 0f);

        Quaternion targetRot = rb.rotation * turnRotation;

        Vector3 euler = targetRot.eulerAngles;
        float y = euler.y > 180 ? euler.y - 360 : euler.y;
        y = Mathf.Clamp(y, -30f, 30f);
        euler.y = y < 0 ? y + 360 : y;

        // rotationSmooth = 100f;
        float targetrotation = Mathf.Lerp(maxRotation, minRotation, (rb.linearVelocity.magnitude * 3.6f) / 150f);
        Quaternion smoothRot = Quaternion.Lerp(
            rb.rotation,
            Quaternion.Euler(euler),
            Mathf.Abs(targetrotation) * Time.fixedDeltaTime
        );

        rb.MoveRotation(smoothRot);
    }
    void WheelUpdate()
    {
        RotateWheel(frc, frt);
        RotateWheel(brc, brt);
        RotateWheel(flc, flt);
        RotateWheel(blc, blt);
    }

    void RotateWheel(WheelCollider wc, Transform tr)
    {
        Vector3 pos;
        Quaternion rot;
        wc.GetWorldPose(out pos, out rot);
        tr.position = pos;
        tr.rotation = rot;
    }

    void CanBrake()
    {
        canBrake = Input.GetKey(KeyCode.Space) || moveZ == -1;
    }

    void ApplyBrake()
    {
        float targetBrake = canBrake ? brakeForce : 0f;
        currentBrake = Mathf.Lerp(currentBrake, targetBrake, brakeSpeed * Time.deltaTime);

        if (canBrake)
        {
            brc.brakeTorque = currentBrake;
            blc.brakeTorque = currentBrake;

            brc.motorTorque = 0f;
            blc.motorTorque = 0f;
        }
        else
        {
            brc.brakeTorque = 0f;
            blc.brakeTorque = 0f;
        }
    }

    void PowerSteering()
    {
        float sensitivity = PlayerPrefs.GetFloat("SteerSensitivity", 1f);
        if (moveX == 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, 0f), 10f * Time.deltaTime);
        }
    }

    public float Speed()
    {
        return rb.linearVelocity.magnitude * 2.23694f; // Convert from m/s to mph
    }


    void Damage()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            TakeDamage(100);
            Time.timeScale = 0f;
            isGameover = true;
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            TakeDamage(10);
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Barriers"))
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), 100f * Time.deltaTime);
        }
        
        if (Speed() >= Min)
        {
            if (other.gameObject.CompareTag("CarObstacle"))
            {
                float maxDamage = 100f;
                TakeDamage(maxDamage);
                MoneySystem.SubtractMoney(10);
                // Time.timeScale = 0f;
            }
            // if(other.gameObject.CompareTag("CarObstacle") && Speed() <= 10)
            // {
                // Destroy(other.gameObject);
            // }
            if (other.gameObject.CompareTag("Obstacle"))
            {
                TakeDamage(1);
            }
        }
        if (CurrentHealth <= 0)
        {
            isGameover = true;
            // Time.timeScale = 0f;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RepairPickup"))
        {
            float healAmount = Random.Range(5,20);

            TakeDamage(-healAmount); 
            Destroy(other.gameObject);
        }   
        if (other.CompareTag("Finish"))
        {
            isgameComplete = true;
        }
        if (other.CompareTag("RoadBoss"))
        {
            isGameover = true;
            // Destroy(other.gameObject);
        }
        if (other.CompareTag("OneBoss"))
        {
            isOneBossRunning = true;
        }
        if (other.CompareTag("TwoBoss"))
        {
            isTwoBossRunning = true;
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CarObstacle") && Speed() > 30f)
        {
            MoneySystem.AddMoney(10);
            UI.Addmoney();
        }
    }
    void StopCar()
    {
        moveX = 0f;
        moveZ = 0f;

    // Smoothly reduce motor torque
        currentSpeed = Mathf.Lerp(
            currentSpeed,
            0f,
            finishDecelSpeed * Time.fixedDeltaTime
        );

        brc.motorTorque = currentSpeed;
        blc.motorTorque = currentSpeed;

        // Soft brake to slow roll
        brc.brakeTorque = finishBrakeForce;
        blc.brakeTorque = finishBrakeForce;

        // Let steering return to center smoothly
        currentSteerAngle = Mathf.Lerp(
            currentSteerAngle,
            0f,
            5f * Time.fixedDeltaTime
        );

        frc.steerAngle = currentSteerAngle;
        flc.steerAngle = currentSteerAngle;

        // When almost stopped → lock
        if (rb.linearVelocity.magnitude < 0.2f)
        {
            brc.motorTorque = 0f;
            blc.motorTorque = 0f;
            brc.brakeTorque = brakeForce;
            blc.brakeTorque = brakeForce;
            Time.timeScale = 0f;
        }
    }
    public float MaxSpeed()
    {
        if (Speed() > maxSpeed)
        {
            maxSpeed = Speed();
        }
        return maxSpeed;
    }
    
    public void OnAccelerateDown() => isAccelerating = true;
    public void OnAccelerateUp() => isAccelerating = false;

    public void OnBrakeDown() => isBraking = true;
    public void OnBrakeUp() => isBraking = false;

    public void OnLeftDown() => isTurningLeft = true;
    public void OnLeftUp() => isTurningLeft = false;

    public void OnRightDown() => isTurningRight = true;
    public void OnRightUp()  => isTurningRight = false;

    public void OnResumeDown() => isResume = true;
    public void OnResumeUp() => isResume = false;

    public void TakeDamage(float Damage)
    {
        CurrentHealth -= Damage;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, 100f);
        car.SetCurrentHealth(CurrentHealth);
    }
}