using UnityEngine;
using UnityEngine.Events;

public class OnObjectCollision : MonoBehaviour
{
    [SerializeField] private UnityEvent onCollision;

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Suckable"))
        {
            onCollision?.Invoke();
        }
    }
}