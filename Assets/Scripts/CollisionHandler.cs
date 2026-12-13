using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Movement))]
public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1.5f;
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] FlightMission mission;

    bool resolved;
    bool collisionEnabled = true;

    void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        var keyboard = Keyboard.current;
        if (resolved || PauseMenu.IsPaused || keyboard == null) return;
        if (keyboard.lKey.wasPressedThisFrame && gameObject.scene.buildIndex + 1 < SceneManager.sceneCountInBuildSettings)
            Advance();
        else if (keyboard.cKey.wasPressedThisFrame)
            collisionEnabled = !collisionEnabled;
#endif
    }

    void OnCollisionEnter(Collision collision)
    {
        if (resolved || !collisionEnabled || collision.gameObject.CompareTag("Friendly")) return;

        bool landed = collision.gameObject.CompareTag("Finish");
        Vector3 impact = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
        resolved = true;
        GetComponent<Movement>().enabled = false;

        var body = GetComponent<Rigidbody>();
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        body.detectCollisions = false;

        if (!landed)
        {
            foreach (var visible in GetComponentsInChildren<Renderer>())
                visible.enabled = false;
        }

        StartCoroutine(ResolveLevel(landed, impact));
    }

    IEnumerator ResolveLevel(bool landed, Vector3 impact)
    {
        var prefab = landed ? successParticles : crashParticles;
        var clip = landed ? successSFX : crashSFX;
        ParticleSystem particles = null;
        if (prefab != null)
        {
            particles = Instantiate(prefab, impact, prefab.transform.rotation);
            particles.Play(true);
        }

        // The engine owns the rocket's AudioSource. This independent source plays the outcome once.
        AudioSource sound = null;
        if (clip != null)
        {
            var emitter = new GameObject(landed ? "Landing Audio" : "Crash Audio");
            emitter.transform.position = impact;
            sound = emitter.AddComponent<AudioSource>();
            sound.playOnAwake = false;
            sound.clip = clip;
            sound.Play();
        }

        yield return new WaitForSeconds(levelLoadDelay);
        while (PauseMenu.IsPaused || (particles != null && particles.IsAlive(true)) || (sound != null && sound.isPlaying))
            yield return null;

        if (particles != null) Destroy(particles.gameObject);
        if (sound != null) Destroy(sound.gameObject);
        if (landed)
            Advance();
        else
            SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    void Advance()
    {
        int next = gameObject.scene.buildIndex + 1;
        if (next > 0 && next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else if (mission != null)
            mission.Complete();
    }
}
