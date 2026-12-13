using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength;
    [SerializeField] float rotationStrength;
    [SerializeField] ParticleSystem jetParticles;

    Rigidbody body;
    AudioSource engine;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        engine = GetComponent<AudioSource>();
        engine.loop = true;
    }

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    void OnDisable()
    {
        thrust.Disable();
        rotation.Disable();
        SetEngineRunning(false);
    }

    void Update() => SetEngineRunning(!PauseMenu.IsPaused && IsThrusting);

    bool IsThrusting => thrust.IsPressed() || MobileControls.ThrustHeld;

    void FixedUpdate()
    {
        if (IsThrusting)
            body.AddRelativeForce(Vector3.up * (Time.fixedDeltaTime * thrustStrength));

        float rotationInput = rotation.ReadValue<float>() + MobileControls.Rotation;
        if (rotationInput != 0f)
        {
            body.angularVelocity = Vector3.zero;
            body.MoveRotation(body.rotation * Quaternion.AngleAxis(
                Mathf.Sign(rotationInput) * rotationStrength * Time.fixedDeltaTime, Vector3.forward));
        }
    }

    void SetEngineRunning(bool running)
    {
        if (running && engine.clip != null && !engine.isPlaying)
            engine.Play();
        else if (!running && engine.isPlaying)
            engine.Stop();

        if (jetParticles == null) return;
        if (running && !jetParticles.isEmitting)
            jetParticles.Play();
        else if (!running && jetParticles.isEmitting)
            jetParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}
