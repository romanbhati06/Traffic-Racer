using UnityEngine;

public class MoveTraffic : MonoBehaviour
{
    public float speed = 5f;     
    private Rigidbody rb;
    private Traffic traffic;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // traffic = FindObjectsByType<MoveTraffic>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = transform.forward * speed;
        // transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime);
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Barriers"))
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), 10 * Time.deltaTime);
        }
    }
}