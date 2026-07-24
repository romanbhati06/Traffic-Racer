using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Animator))]
public class MobileControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public enum ButtonType { Accelerate, Brake, SteeringWheel, FPP, Retry, Pause , Left , Right}
    public ButtonType buttonType;

    private CarMovement car;  
    private CameraSwitch cam;
    private UIManager ui;

    public float maxSteerAngle = 360f;
    public float smoothReturn = 10f;

    private float wheelAngle = 0f;
    private float wheelPrevAngle = 0f;
    private bool isDragging = false;

    private Transform activeCar;
    private Animator anim;

    [System.Obsolete]
    void Start()
    {
        ui = FindObjectOfType<UIManager>();
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        UpdateActiveCar();

        if (buttonType == ButtonType.SteeringWheel)
        {
            HandleSteeringWheel();
        }
    }
    void UpdateActiveCar()
    {
        if (activeCar == null || !activeCar.gameObject.activeInHierarchy)
        {
            GameObject[] cars = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject c in cars)
            {
                if (c.activeInHierarchy)
                {
                    activeCar = c.transform;
                    car = activeCar.GetComponent<CarMovement>();
                    cam = activeCar.GetComponent<CameraSwitch>();
                    break;
                }
            }
        }
    }

    void HandleSteeringWheel()
    {
        if (!isDragging)
        {
            wheelAngle = Mathf.Lerp(wheelAngle, 0f, Time.deltaTime * smoothReturn);
            transform.localEulerAngles = new Vector3(0, 0, wheelAngle);
        }

        float steerNormalized = wheelAngle / maxSteerAngle;

        if (car == null) return;

        // Steering logic
        if (steerNormalized > 0.1f)
        {
            car.OnRightUp();
            car.OnLeftDown();
        }
        else if (steerNormalized < -0.1f)
        {
            car.OnLeftUp();
            car.OnRightDown();
        }
        else
        {
            car.OnLeftUp();
            car.OnRightUp();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (buttonType != ButtonType.SteeringWheel) return;

        float currentAngle = GetAngle(eventData.position);
        float delta = Mathf.DeltaAngle(wheelPrevAngle, currentAngle);

        wheelPrevAngle = currentAngle;

        wheelAngle += delta;
        wheelAngle = Mathf.Clamp(wheelAngle, -maxSteerAngle, maxSteerAngle);

        transform.localEulerAngles = new Vector3(0, 0, wheelAngle);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateActiveCar();
        if (car == null) return;

        if (buttonType == ButtonType.SteeringWheel)
        {
            isDragging = true;
            wheelPrevAngle = GetAngle(eventData.position);
            return;
        }

        if (buttonType == ButtonType.Accelerate) car.OnAccelerateDown();
        if (buttonType == ButtonType.Brake) car.OnBrakeDown();
        if (buttonType == ButtonType.Pause) ui.OnPauseDown();
        if (buttonType == ButtonType.FPP) cam.ToggleCamera();
        if (buttonType == ButtonType.Retry) ui.OnRetryDown();
        if (buttonType == ButtonType.Right) car.OnRightDown();
        if (buttonType == ButtonType.Left) car.OnLeftDown();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        UpdateActiveCar();
        if (car == null) return;

        if (buttonType == ButtonType.SteeringWheel)
        {
            isDragging = false;
            car.OnLeftUp();
            car.OnRightUp();
            return;
        }

        if (buttonType == ButtonType.Accelerate) car.OnAccelerateUp();
        if (buttonType == ButtonType.Brake) car.OnBrakeUp();
        if (buttonType == ButtonType.Pause) ui.OnPauseUp();
        if (buttonType == ButtonType.Retry) ui.OnRetryUp();
        if (buttonType == ButtonType.Right) car.OnRightUp();
        if (buttonType == ButtonType.Left) car.OnLeftUp();
    }

    float GetAngle(Vector2 pos)
    {
        Vector2 dir = pos - (Vector2)transform.position;
        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }
}
