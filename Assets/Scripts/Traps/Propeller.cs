using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(BoxCollider))]
public class Propeller : MonoBehaviour
{
    [SerializeField,Tooltip("negativo para dig to china")] private float force;
    private Coroutine coroutine;
    private Rigidbody rb;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Rigidbody>().AddForce(other.transform.up * force, ForceMode.Impulse);
        }
    }
}
