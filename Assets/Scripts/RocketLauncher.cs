using UnityEngine;

public class RocketLauncher : MonoBehaviour
{
    public float launchForce = 10f;

    private Rigidbody rb;
    private bool hasLaunched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Keep the rocket still before launching
        rb.isKinematic = true;
    }

    void Update()
    {
        // Check if Space is pressed
        if (Input.GetKeyDown(KeyCode.Space) && !hasLaunched)
        {
            hasLaunched = true;

            // Enable physics
            rb.isKinematic = false;

            // Launch the rocket upwards
            rb.AddForce(Vector3.up * launchForce, ForceMode.Impulse);
        }
    }
}
