using UnityEngine;
using UnityEngine.UI;

public class ControlSettings : MonoBehaviour
{
    // ================= UI =================
    [Header("Sensitivity")]
    public Slider sensitivitySlider;
    public Text sensitivityText;

    [Header("Control Toggles")]
    public Toggle steerWheelToggle;
    public Toggle buttonToggle;
    public Toggle tiltToggle;

    // ================= DATA =================
    public enum ControlType
    {  
        SteerWheel = 0,
        Button = 1,
        Tilt = 2
    }

    public static ControlSettings Instance;

    public float Sensitivity { get; private set; }
    public ControlType CurrentControl { get; private set; }

    private const string SENS_KEY = "SteerSensitivity";
    private const string CONTROL_KEY = "ControlType";

    // ================= INIT =================
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // ---------- LOAD ----------
        Sensitivity = PlayerPrefs.GetFloat(SENS_KEY, 1f);
        CurrentControl = (ControlType)PlayerPrefs.GetInt(CONTROL_KEY, 0);

        // ---------- SLIDER ----------
        sensitivitySlider.minValue = 1f;
        sensitivitySlider.maxValue = 5f;
        sensitivitySlider.value = Sensitivity;
        sensitivityText.text = Sensitivity.ToString("0.0");
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);

        // ---------- TOGGLE GROUP ----------
        ToggleGroup group = GetOrCreateToggleGroup();

        buttonToggle.group = group;
        steerWheelToggle.group = group;
        tiltToggle.group = group;

        group.allowSwitchOff = false;

        // ---------- APPLY SAVED STATE ----------
        ApplyToggleUI(CurrentControl);

        // ---------- LISTENERS ----------
        steerWheelToggle.onValueChanged.AddListener(v =>
        {
            if (v) SetControl(ControlType.SteerWheel);
        });
        buttonToggle.onValueChanged.AddListener(v =>
        {
            if (v) SetControl(ControlType.Button);
        });
        tiltToggle.onValueChanged.AddListener(v =>
        {
            if (v) SetControl(ControlType.Tilt);
        });
    }

    // ================= UI LOGIC =================
    void OnSensitivityChanged(float value)
    {
        Sensitivity = value;
        sensitivityText.text = value.ToString("0.0");
        PlayerPrefs.SetFloat(SENS_KEY, value);
        PlayerPrefs.Save();
    }

    void SetControl(ControlType type)
    {
        CurrentControl = type;
        PlayerPrefs.SetInt(CONTROL_KEY, (int)type);
        PlayerPrefs.Save();
    }

    void ApplyToggleUI(ControlType type)
    {
        buttonToggle.SetIsOnWithoutNotify(type == ControlType.Button);
        steerWheelToggle.SetIsOnWithoutNotify(type == ControlType.SteerWheel);
        tiltToggle.SetIsOnWithoutNotify(type == ControlType.Tilt);
    }

    ToggleGroup GetOrCreateToggleGroup()
    {
        ToggleGroup group = buttonToggle.transform.parent.GetComponent<ToggleGroup>();
        if (group == null)
            group = buttonToggle.transform.parent.gameObject.AddComponent<ToggleGroup>();
        return group;
    }

    // ================= INPUT PROVIDER =================
    public float GetHorizontalInput(bool leftPressed, bool rightPressed, float wheelValue = 0f)
    {
        switch (CurrentControl)
        {
            case ControlType.Button:
                if (leftPressed) return -1f;
                if (rightPressed) return 1f;
                return 0f;

            case ControlType.SteerWheel:
                return Mathf.Clamp(wheelValue * Sensitivity, -1f, 1f);

            case ControlType.Tilt:
                return Mathf.Clamp(Input.acceleration.x * Sensitivity, -1f, 1f);
        }
        return 0f;
    }

    public float GetVerticalInput(bool accelPressed, bool brakePressed)
    {
        if (accelPressed) return 1f;
        if (brakePressed) return -1f;
        return 0f;
    }
}
