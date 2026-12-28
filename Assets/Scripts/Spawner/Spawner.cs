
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

    [SerializeField, Range(0,5)] private float spawnAngle;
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
            if (treeSprouts == null || treeSprouts.Length == 0)
                yield break;

            int randomSprout = Random.Range(0, treeSprouts.Length);
            Transform sprout = treeSprouts[randomSprout];

            Vector3 minScale = Vector3.one * 0.1f;
            Vector3 maxScale = Vector3.one;

            sprout.localScale = minScale;

            float time = 0f;

            while (time < growDuration)
            {
                time += Time.deltaTime;

                float t = Mathf.Clamp01(time / growDuration);

                sprout.localScale = Vector3.Lerp(minScale, maxScale, t);

                yield return null;
            }

            sprout.localScale = maxScale;

            int rand = Random.Range(0, prefab.Length);

            GameObject dino = Instantiate(prefab[rand], sprout.position, sprout.rotation);

            Rigidbody rb = dino.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddForce(sprout.forward * 5f + Vector3.up * 3f, ForceMode.Impulse);
            }

            time = 0f;

            while (time < growDuration)
            {
                time += Time.deltaTime;

                float t = Mathf.Clamp01(time / growDuration);

                sprout.localScale = Vector3.Lerp(maxScale, minScale, t * 5);

                yield return null;
            }

            sprout.localScale = minScale;

            yield return new WaitForSeconds(delayTree);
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
                    //dino.GetComponent<DinoBasics>().enabled=false;
                    activeDinos.Add(dino);
                }

                dino.transform.position = referencePosition.position;
                dino.transform.rotation = Quaternion.identity;
                dino.SetActive(true);

                int rand2 = Random.Range(2, 7);
                float randAngle = Random.Range(-spawnAngle, spawnAngle);
                float randAngle2 = Random.Range(-spawnAngle, spawnAngle);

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
