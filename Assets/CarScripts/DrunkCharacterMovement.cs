using UnityEngine;

public class DrunkCharacterMovement : MonoBehaviour
{
    private float Speed = 4f;
    private Rigidbody rb;
    private Animator animator;

    private Transform activeCar;
    private CarMovement car;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        animator.SetBool("isWalking", false);
    }

    void UpdateActiveCar()
    {
        if (activeCar != null && activeCar.gameObject.activeInHierarchy)
            return;

        GameObject[] cars = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject c in cars)
        {
            if (c.activeInHierarchy)
            {
                activeCar = c.transform;
                car = activeCar.GetComponent<CarMovement>();
                break;
            }
        }
    }

    void Update()
    {
        UpdateActiveCar();

        if (car != null && car.isOneBossRunning)
            animator.SetBool("isWalking", true);
        else
            animator.SetBool("isWalking", false);
    }

    void FixedUpdate()
    {
        if (animator.GetBool("isWalking"))
        {
            rb.linearVelocity = new Vector3(-Speed, rb.linearVelocity.y, 0f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TheBossDestroyer"))
        {
            Destroy(gameObject);
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("PlayerCar"))
        {
            animator.enabled = false;
        }
        else
        {
            animator.enabled = true;
        }
    }
}
