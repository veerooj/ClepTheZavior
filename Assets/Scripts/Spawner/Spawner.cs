
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    private enum Types
    {
        Tree,
        Volcano,
        Egg
    }
    [SerializeField] private Types type;
    [SerializeField] private GameObject[] prefab;
    [SerializeField] private float delay;
    [SerializeField] private int num;
    [Header("Volcano")]
    [SerializeField] private Transform referencePosition;
    [Header("Tree")]
    [SerializeField] private Transform[] treeSprouts;
    [SerializeField] private float delayTree;
    [SerializeField] private float growDuration;
    [SerializeField] private float growDelay;
    public List<GameObject> activeDinos = new List<GameObject>();

    private Coroutine coroutine;

    private void Start()
    {
        switch (type)
        {
            case Types.Tree:
                coroutine = StartCoroutine(TreeDinoSpawn());
                break;
            case Types.Volcano:
                coroutine = StartCoroutine(VolcanoDinoSpawn());
                break;
            case Types.Egg:
                
                break;
        }
    }
    private IEnumerator GrowDino(GameObject dino, Transform spawnPoint)
    {
        dino.transform.position = spawnPoint.position;
        dino.transform.rotation = spawnPoint.rotation;

        dino.SetActive(true);

        Rigidbody rb = dino.GetComponent<Rigidbody>();
        Vector3 finalScale = dino.transform.localScale;

        dino.transform.localScale = Vector3.zero;

        float time = 0f;

        while (time < growDuration)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / growDuration);

            dino.transform.localScale = Vector3.Lerp(Vector3.zero, finalScale, t);

            yield return null;
        }

        dino.transform.localScale = finalScale;
        dino.GetComponent<DinoBasics>()?.DinoWake();
        dino.GetComponent<DinoBasics>().enabled = true;

    }
    private IEnumerator TreeDinoSpawn()
    {
        while (true)
        {
            activeDinos.RemoveAll(dino => dino == null);

            if (activeDinos.Count < num)
            {
                for (int i = 0; i < treeSprouts.Length; i++)
                {
                    if (activeDinos.Count >= num)
                        break;

                    GameObject dino = activeDinos.Find(d => d != null &&!d.activeInHierarchy);

                    if (dino == null)
                    {
                        int rand = Random.Range(0, prefab.Length);

                        dino.GetComponent<DinoBasics>()?.DinoSleep();
                        activeDinos.Add(dino);
                    }

                    yield return StartCoroutine(GrowDino(dino, treeSprouts[i]));

                    yield return new WaitForSeconds(growDelay);
                }
            }

            yield return new WaitForSeconds(delay);
        }
    }

    private IEnumerator VolcanoDinoSpawn()
    {
        while (true)
        {
            activeDinos.RemoveAll(dino => dino == null);
            if (activeDinos.Count < num)
            {
                GameObject dino = activeDinos.Find(d => !d.activeInHierarchy);

                if (dino == null)
                {
                    int rand = Random.Range(0, prefab.Length);

                    dino = Instantiate(prefab[rand], referencePosition.position, Quaternion.identity);
                    dino.GetComponent<DinoBasics>().enabled=false;
                    activeDinos.Add(dino);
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

                    rb.AddForce(new Vector3(randAngle, rand2, randAngle2), ForceMode.Impulse);
                }
            }

            yield return new WaitForSeconds(delay);
        }
    }
}
