using UnityEngine;

public class CarLoader : MonoBehaviour
{
    [Header("Car Prefabs")]
    public GameObject[] carPrefabs;

    [Header("Spawn Point")]
    public Transform spawnPoint;

    private GameObject currentCar;

    void Start()
    {
        int selected = PlayerPrefs.GetInt("SelectedCar", 0);
        selected = Mathf.Clamp(selected, 0, carPrefabs.Length - 1);

        SpawnCar(selected);
    }

    void SpawnCar(int index)
    {
        if (currentCar != null)
            Destroy(currentCar);

        currentCar = Instantiate(
            carPrefabs[index],
            spawnPoint.position,
            spawnPoint.rotation
        );
    }
}