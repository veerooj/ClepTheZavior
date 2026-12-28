using System;
using System.Collections;
using UnityEngine;

public class Muncher : MonoBehaviour
{
    private ParticleSystem blood;
    private GameObject dino;
    [SerializeField]private Transform referencepoint;

    private void Start()
    {
        blood = GetComponent<ParticleSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (dino != null) return;
        var dinobasic = other.GetComponentInParent<DinoBasics>();
        if (dinobasic != null)
        {
            dino = other.gameObject;
            dino.GetComponent<Collider>().enabled = false;
            dinobasic.DinoSleep();
            dino.transform.position = referencepoint.position;
            dino.transform.parent = transform;
            StartCoroutine(Munch());
        }
    }

    private IEnumerator Munch()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(dino);
        dino = null;
        blood.Play();
    }

  
}
