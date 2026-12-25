using System;
using UnityEngine;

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
            Debug.Log(other.gameObject.name);
            particle.Play();
        }
    }
}
