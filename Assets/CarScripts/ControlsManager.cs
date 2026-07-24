using System.Runtime.CompilerServices;
using UnityEngine;

public class ControlsManager : MonoBehaviour
{
    [SerializeField] private GameObject SteeringWheel;
    [SerializeField] private GameObject Buttons;
    [SerializeField] private GameObject Tilt;
    void Awake()
    {
        Buttons.SetActive(false);    
        SteeringWheel.SetActive(false);    
        Tilt.SetActive(false);  
    }
    void Start()
    {
        int control = PlayerPrefs.GetInt("ControlType", 0);
        if(control == 0)
        {
            SteeringWheel.SetActive(true);    
            Buttons.SetActive(false);    
            Tilt.SetActive(false);    
        }
        else if(control == 1)
        {
            SteeringWheel.SetActive(false);    
            Buttons.SetActive(true);    
            Tilt.SetActive(false);    
        }
        else if(control == 2)
        {
            Buttons.SetActive(false);    
            SteeringWheel.SetActive(false);    
            Tilt.SetActive(true);
        }
        else
        {
            SteeringWheel.SetActive(false);    
            Buttons.SetActive(false);    
            Tilt.SetActive(false);    
        }
    }
}
