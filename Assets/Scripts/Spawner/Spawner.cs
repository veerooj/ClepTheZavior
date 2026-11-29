
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] prefab;
    [SerializeField] private Transform referencePosition;
    [SerializeField] private float delay;
    [SerializeField] private int num;

    public List<GameObject> myList = new List<GameObject>();

    private Coroutine coroutine;

    private void Start()
    {
        coroutine = StartCoroutine(DinoSpawn());
    }

    private IEnumerator DinoSpawn()
    {
        while (true)
        {
            myList.RemoveAll(dino => dino == null);
            if (myList.Count < num)
            {
                GameObject dino = myList.Find(d => !d.activeInHierarchy);

                if (dino == null)
                {
                    int rand = Random.Range(0, prefab.Length);

                    dino = Instantiate(
                        prefab[rand],
                        referencePosition.position,
                        Quaternion.identity
                    );

                    myList.Add(dino);
                }

                dino.transform.position = referencePosition.position;
                dino.transform.rotation = Quaternion.identity;
                dino.SetActive(true);

                int rand2 = Random.Range(2, 7);
                int randAngle = Random.Range(-5, 5);
                int randAngle2 = Random.Range(-5, 5);

                Rigidbody rb = dino.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;

                    rb.AddForce(
                        new Vector3(randAngle, rand2, randAngle2),
                        ForceMode.Impulse
                    );
                }
            }

            yield return new WaitForSeconds(delay);
        }
    }
}
