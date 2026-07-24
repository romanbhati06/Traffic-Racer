using UnityEngine;
using System.Collections;

public class FinishLine : MonoBehaviour
{
    private float stopDelay = 1f;

    private CarMovement car;
    private Camera mainCam;
    private Camera fppCam;
    [SerializeField] private CarFollow mainCamFollow;
    [SerializeField] private CarFollow fppCamFollow;

    void Awake()
    {
        car = FindFirstObjectByType<CarMovement>();
    }
    void Start()
    {
        Time.timeScale = 1f;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mainCamFollow.enabled = false;
            fppCamFollow.enabled = false;
        }
    }
}
