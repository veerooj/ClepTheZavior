using UnityEngine;

public class OrbitAndPulse : MonoBehaviour
{
    [Header("Orbit")]
    [SerializeField] private Transform target;
    [SerializeField] private float orbitSpeed = 60f;      // Degrees per second
    [SerializeField] private float orbitRadius = 3f;
    [SerializeField] private Vector3 orbitAxis = Vector3.up;
    [SerializeField] private bool keepFacingTarget = false;

    [Header("Pulse (scale)")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 1.5f;
    [SerializeField] private float pulseSpeed = 1f;       // Full cycles per second

    private float angle;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("OrbitAndPulse: no target assigned.", this);
            enabled = false;
            return;
        }

        orbitAxis = orbitAxis.normalized;

        // Start from the current angle relative to the target
        Vector3 offset = transform.position - target.position;
        if (offset.sqrMagnitude > 0.0001f)
        {
            orbitRadius = offset.magnitude;
        }
        else
        {
            offset = Vector3.right * orbitRadius;
        }

        // Reference direction used to compute the orbit position
        startDirection = offset.normalized;
    }

    private Vector3 startDirection;

    private void Update()
    {
        Orbit();
        Pulse();
    }

    private void Orbit()
    {
        angle += orbitSpeed * Time.deltaTime;

        Quaternion rotation = Quaternion.AngleAxis(angle, orbitAxis);
        transform.position = target.position + rotation * (startDirection * orbitRadius);

        if (keepFacingTarget)
        {
            transform.LookAt(target);
        }
    }

    private void Pulse()
    {
        // Sine wave remapped from [-1, 1] to [0, 1] for a smooth in/out
        float t = (Mathf.Sin(Time.time * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
        float scale = Mathf.Lerp(minScale, maxScale, t);
        transform.localScale = Vector3.one * scale;
    }
}