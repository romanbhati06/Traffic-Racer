using UnityEngine;
public class MoveTrain : MonoBehaviour
{
    private Rigidbody rb;
    private float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        speed = Random.Range(50f,120f);
    }
    void FixedUpdate()
    {
         rb.linearVelocity = transform.forward * speed;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TrainDestroyer"))
        {
            Destroy(gameObject);
        }
    }
}
