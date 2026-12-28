using UnityEngine;

public class Egg : MonoBehaviour
{
    [SerializeField] private GameObject[] dinoPrefab;
    [SerializeField] private int dinoNumber;
    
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
        for (int i = 0; i < dinoNumber; i++)
        {
            int index = Random.Range(0, dinoPrefab.Length);
            Instantiate(dinoPrefab[index], transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
