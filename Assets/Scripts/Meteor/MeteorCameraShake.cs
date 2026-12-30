using UnityEngine;

[DefaultExecutionOrder(1000)]
public class MeteorCameraShake : MonoBehaviour
{
    [Header("Shake Settings")]
    [Tooltip("Last seconds of the round")]
    [SerializeField] private float shakeStartSeconds = 5f;
    [SerializeField] private float maxShakeIntensity = 0.25f;
    [SerializeField] private float shakeFrequency = 25f;
    
    private Vector3 _lastShakeOffset = Vector3.zero;
    private float _seed;
    
    private void Start()
    {
        _seed = Random.Range(0f, 100f);
    }
    
    private void LateUpdate()
    {
        transform.localPosition -= _lastShakeOffset;
        _lastShakeOffset = Vector3.zero;

        if (RoundTimer.Instance == null) return;

        float timeLeft = RoundTimer.Instance.TimeRemaining;

        if (timeLeft > 0f && timeLeft <= shakeStartSeconds)
        {
            float progress = 1f - (timeLeft / shakeStartSeconds);
            float currentIntensity = maxShakeIntensity * progress;

            float offsetX = (Mathf.PerlinNoise(_seed, Time.time * shakeFrequency) - 0.5f) * 2f * currentIntensity;
            float offsetY = (Mathf.PerlinNoise(_seed + 10f, Time.time * shakeFrequency) - 0.5f) * 2f * currentIntensity;

            _lastShakeOffset = new Vector3(offsetX, offsetY, 0f);
            
            transform.localPosition += _lastShakeOffset;
        }
    }
    
    
    
}
