using UnityEngine;

public class CarFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public float offset = -5f;

    [Header("Speed Based Finish Camera Push")]
    [SerializeField] private float maxPushDistance = 20f;      // FAR distance
    [SerializeField] private float maxSpeedForPush = 120f;     // Speed reference
    [SerializeField] private float pushSpeed = 3f;             // HOW FAST camera moves

    private Transform activeCar;
    private CarMovement carMovement;

    private bool doPush = false;
    private float targetZ;
    void Start()
    {
        Time.timeScale = 1f;
    }
    void LateUpdate()
    {
        UpdateActiveCar();
        if (activeCar == null || carMovement == null) return;

        if (carMovement.isGameover)
        {
            if (!doPush)
            {
                doPush = true;

                float speed = carMovement.Speed(); // mph
                float t = Mathf.InverseLerp(0f, maxSpeedForPush, speed);
                float dynamicPush = Mathf.Lerp(0f, maxPushDistance, t);

                targetZ = transform.position.z + dynamicPush;
            }

            Vector3 pos = transform.position;
            pos.z = Mathf.Lerp(
                transform.position.z,
                targetZ,
                pushSpeed * Time.unscaledDeltaTime
            );
            transform.position = pos;

            return;
        }
        
        Follow();    
    }

    void UpdateActiveCar()
    {
        if (activeCar != null && activeCar.gameObject.activeInHierarchy)
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        activeCar = player.transform;
        carMovement = player.GetComponent<CarMovement>();
    }

    void Follow()
    {
        Vector3 pos = transform.position;
        pos.z = activeCar.position.z + offset;
        transform.position = pos;
    }
}
