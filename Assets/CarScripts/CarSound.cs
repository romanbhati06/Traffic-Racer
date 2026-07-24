using UnityEngine;

public class CarEngineSound : MonoBehaviour
{
    [Header("Speed Settings")]
    [SerializeField] private float maxSpeed = 120f;
    [SerializeField] private float minPitch = 0.6f;
    [SerializeField] private float maxPitch = 1.6f;
    [SerializeField] private float pitchSmooth = 5f;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource interiorSource;
    [SerializeField] private AudioSource exteriorSource;

    [Header("Interior Clips")]
    [SerializeField] private AudioClip interiorLoop01;
    [SerializeField] private AudioClip interiorLoop02;
    [SerializeField] private AudioClip interiorLoop03;
    [SerializeField] private AudioClip interiorLoop04;

    [Header("Exterior Clips")]
    [SerializeField] private AudioClip exteriorLoop;

    [Header("Car Reference")]
    [SerializeField] private CarMovement car;

    private float currentPitch;
    private float speed01;

    void Start()
    {
        SetupAudio(interiorSource, interiorLoop01);
        SetupAudio(exteriorSource, exteriorLoop);

        interiorSource.Play();
        exteriorSource.Play();
    }

    void Update()
    {
        UpdateEngineSound();
    }

    void UpdateEngineSound()
    {
        float speed = Mathf.Abs(car.Speed());
        speed01 = Mathf.Clamp01(speed / maxSpeed);

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speed01);
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, Time.deltaTime * pitchSmooth);

        interiorSource.pitch = currentPitch;
        exteriorSource.pitch = currentPitch;

        HandleInteriorClipBlend(speed01);
    }

    void HandleInteriorClipBlend(float speed01)
    {
        AudioClip targetClip = interiorLoop01;

        if (speed01 > 0.75f) targetClip = interiorLoop04;
        else if (speed01 > 0.5f) targetClip = interiorLoop03;
        else if (speed01 > 0.25f) targetClip = interiorLoop02;

        if (interiorSource.clip != targetClip)
        {
            interiorSource.clip = targetClip;
            interiorSource.Play();
        }
    }

    void SetupAudio(AudioSource source, AudioClip clip)
    {
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 1f;
    }
}
