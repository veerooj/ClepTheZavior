using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class MushRoom : MonoBehaviour
{
    private ParticleSystem particle;

    private void Start()
    {
        particle = GetComponentInChildren<ParticleSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name + "layer " + other.gameObject.layer);

        if (other.CompareTag("Player"))
        {
            int randRotation = Random.Range(0, 2) == 0
                ? Random.Range(-90, -45)
                : Random.Range(45, 91);
            other.gameObject.transform.Rotate(new Vector3(transform.rotation.x, transform.rotation.y + randRotation, transform.rotation.z));
            particle.Play();
        }
    }
}
