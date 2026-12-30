using UnityEngine;

public class MinimapCamera : MonoBehaviour
{
    [Header("Refs")] public Transform planetCenter;
    public Transform player;

    [Header("Camera Settings")] public float heightAbovePlayer = 25f;
    public bool rotateWithPlayer = true;

    void LateUpdate()
    {
        if (planetCenter == null || player == null) return;
        Vector3 surfaceNormal = (player.position - planetCenter.position).normalized;
        transform.position = player.position + surfaceNormal * heightAbovePlayer;
        Vector3 mapUpDirection;
        
        if (rotateWithPlayer)
        {
            mapUpDirection = Vector3.ProjectOnPlane(player.forward, surfaceNormal).normalized;
            
            if (mapUpDirection.sqrMagnitude < 0.001f)
                mapUpDirection = Vector3.ProjectOnPlane(player.up, surfaceNormal).normalized;
        }
        else
        {
            mapUpDirection = Vector3.ProjectOnPlane(Vector3.up, surfaceNormal).normalized;
            if (mapUpDirection.sqrMagnitude < 0.001f)
                mapUpDirection = Vector3.ProjectOnPlane(Vector3.forward, surfaceNormal).normalized;
        }
        
        transform.rotation = Quaternion.LookRotation(-surfaceNormal, mapUpDirection);
    }

}
