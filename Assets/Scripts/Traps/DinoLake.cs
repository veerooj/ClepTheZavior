
using System.Collections.Generic;
using UnityEngine;

public class DinoFusionLake : MonoBehaviour
{
    [Header("Fusion Settings")]
    [SerializeField] private int dinosRequired = 5;

    [Header("Dinosaur Prefabs")]
    [SerializeField] private List<GameObject> speciesPrefabs;

    [Header("Launch Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float launchForce = 12f;

    private Dictionary<Rarities, int> counters = new Dictionary<Rarities, int>();

    private HashSet<DinoBasics> processedDinos = new HashSet<DinoBasics>();

    private void OnTriggerEnter(Collider other)
    {
        DinoBasics dino = other.GetComponentInParent<DinoBasics>();

        if (dino == null)
            return;
        if (!dino.launched)
            return;
        if (processedDinos.Contains(dino))
            return;
        if (dino._rarity == Rarities.Galactical)
            return;
        processedDinos.Add(dino);
        AddDino(dino._rarity);
        Destroy(dino.gameObject);
    }

    private void AddDino(Rarities rarity)
    {
        counters.TryAdd(rarity, 0);

        counters[rarity]++;

        Debug.Log(rarity + ": " + counters[rarity] + "/" + dinosRequired);

        if (counters[rarity] >= dinosRequired)
        {
            counters[rarity] -= dinosRequired;

            CreateDino(rarity);
        }
    }

    private void CreateDino(Rarities rarity)
    {
        int nextIndex = (int)rarity + 1;

        if (nextIndex >= System.Enum.GetValues(typeof(Rarities)).Length)
        {
            Debug.Log("max rarity!!!!");
            return;
        }
        int randomSpecies = Random.Range(0, speciesPrefabs.Count);
        GameObject prefab = speciesPrefabs[randomSpecies];
        GameObject newDino = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        DinoBasics basics = newDino.GetComponent<DinoBasics>();
        basics.shouldAssemble = false;
        DinoAssembler.Instance.AssembleSpecific(basics, (Rarities)nextIndex, newDino.transform.GetChild(0).GetComponent<MeshRenderer>(), newDino.transform.GetChild(1));
        Rigidbody rb = newDino.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(spawnPoint.up * launchForce, ForceMode.Impulse);
        }

        Debug.Log("FUSION: " + rarity + ":" + (Rarities)nextIndex);
    }
}
