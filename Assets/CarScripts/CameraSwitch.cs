using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] private GameObject MainCam;

    [SerializeField] private GameObject FPPCam;
    private bool isFPP;
    private bool initialized = false;

    private const string CAMERA_PREF = "CameraMode";

    void Start()
    {
        Time.timeScale = 1f;
        isFPP = PlayerPrefs.GetInt(CAMERA_PREF, 0) == 1;
    }

    void Update()
    {
        if (!initialized)
        {
            if (Camera.main == null) return;

            // MainCam = Camera.main.gameObject;

            ApplyCamera();   
            initialized = true;
            return;
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            ToggleCamera();
        }
    }

    public void ToggleCamera()
    {
        if (!initialized) return;

        isFPP = !isFPP;

        PlayerPrefs.SetInt(CAMERA_PREF, isFPP ? 1 : 0);
        PlayerPrefs.Save();

        ApplyCamera();
    }

    private void ApplyCamera()
    {
        MainCam.SetActive(!isFPP);
        FPPCam.SetActive(isFPP);
    }
}
