using UnityEngine;

public class CarReset : MonoBehaviour
{
    public void onReset()
    {
        PlayerPrefs.DeleteAll();
    }
}
