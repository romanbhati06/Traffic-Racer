using System.Collections;
using UnityEngine;

public class SpawnTrain : MonoBehaviour
{
    [SerializeField] GameObject Coaches;

    void Start()
    {
        StartCoroutine(TrainSpawner());
    }

    IEnumerator TrainSpawner()
    {
        yield return new WaitForSeconds(1f);
        float dynamicTimer = Random.Range(7f, 20f);
        while (true)
        {
            spawnTrain();
            yield return new WaitForSeconds(dynamicTimer);
        }
    }

    private void spawnTrain()
    {
        Vector3 pos = new Vector3(-13f, 0f, 0f);
        GameObject gm = Instantiate(Coaches, pos, Quaternion.identity);
    }
}