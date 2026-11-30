using System;
using UnityEngine;

public class OnObjectCollision : MonoBehaviour
{
    [SerializeField] private DinoTrap coScript;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Suckable"))
        {
            coScript.Release();
        }
    }
}
