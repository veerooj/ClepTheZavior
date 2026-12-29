using System;
using UnityEngine;

public class Mud : MonoBehaviour
{
    [SerializeField, Range(0.1f, 1f)]
    private float speedMultiplier = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.SetSpeedMultiplier(speedMultiplier);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.SetSpeedMultiplier(1f);
        }
    }
}
