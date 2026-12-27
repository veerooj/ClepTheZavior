using UnityEngine;

public class Egg : MonoBehaviour
{
    [SerializeField] private GameObject[] dinoPrefab;
    
    public void Break()
    {
        GetComponent<Collider>().enabled = false;
        foreach (Transform child in transform)
        {
            var rb = child.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.AddExplosionForce(500, transform.position, 100);
            child.gameObject.transform.parent = null;
        }
        Destroy(gameObject);
        
    }
}
