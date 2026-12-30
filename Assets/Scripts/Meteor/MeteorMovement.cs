using UnityEngine;
using UnityEngine.Events;

public class MeteorMovement : MonoBehaviour
{
    [SerializeField] private Transform planetCenter;
    [SerializeField] private Vector3 approachDirection = Vector3.up;
    [SerializeField] private float startDistance = 900f;
    [SerializeField] private float impactDistance = 20f;
    
    
    [Header("Scale Progression")]
    [SerializeField] private Vector3 initialScale = new Vector3(15f, 15f, 15f);
    [SerializeField] private Vector3 finalScale = new Vector3(350f, 350f, 350f);
    
    
    [Tooltip("1 = linear grow; 1.5 - 2 = grows and accelerates rapidly on final time")]
    [SerializeField] private float approachExponent = 2.2f;
    
    [Header("Rotation")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(30f, 45f, 15f);
    
    public UnityEvent OnMeteorArrived;
    private bool _arrivedTriggered = false;
    
    
    private Vector3 GetStartPos()
    {
        Vector3 center = planetCenter != null ? planetCenter.position : Vector3.zero;
        return center + approachDirection.normalized * startDistance;
    }

    private Vector3 GetEndPos()
    {
        Vector3 center = planetCenter != null ? planetCenter.position : Vector3.zero;
        return center + approachDirection.normalized * impactDistance;
    }
    
    private void Start()
    {
        transform.position = GetStartPos();
        transform.localScale = initialScale;
    }
    
    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);

        if (RoundTimer.Instance == null) return;

        float rawProgress = RoundTimer.Instance.RoundProgress;
        float curvedProgress = Mathf.Pow(rawProgress, approachExponent);

        transform.position = Vector3.Lerp(GetStartPos(), GetEndPos(), curvedProgress);
        transform.localScale = Vector3.Lerp(initialScale, finalScale, curvedProgress);

        if (rawProgress >= 1f && !_arrivedTriggered)
        {
            _arrivedTriggered = true;
            OnMeteorArrived?.Invoke();
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Vector3 start = GetStartPos();
        Vector3 end = GetEndPos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(start, initialScale.x * 0.5f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(end, finalScale.x * 0.5f);

        Gizmos.color = Color.white;
        Gizmos.DrawLine(start, end);
    }
}
