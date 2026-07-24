using UnityEngine;

public class LevelPanel : MonoBehaviour
{
    [SerializeField] private GameObject Levels;
    [SerializeField] private GameObject Lanes;
    void Update()
    {
        Lanes.SetActive(true);
        Levels.SetActive(false);
    }
    
}
