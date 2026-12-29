using UnityEngine;
using UnityEngine.Events;

public class OnObjectCollision : MonoBehaviour
{
    [SerializeField] private UnityEvent onCollision;

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Suckable"))
        {
            var dino = other.gameObject.GetComponent<DinoBasics>();
            if (dino == null|| dino.launched)
                onCollision?.Invoke();
           
        }
    }
}