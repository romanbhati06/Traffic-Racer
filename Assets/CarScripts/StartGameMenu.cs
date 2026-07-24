using UnityEngine;
public class StartGameMenu : MonoBehaviour
{
    [SerializeField] Transform otherCity;   
    [SerializeField] float moveSpeed = 10f; 
    [SerializeField] float offset = 30f;   

    void Update()
    {
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        if (transform.position.x <= -50f)
        {
            transform.position = new Vector3(
                otherCity.position.x + offset,
                transform.position.y,
                transform.position.z
            );
        }
    }
}