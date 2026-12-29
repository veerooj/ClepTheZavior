using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PlanetZones : MonoBehaviour
{
    [SerializeField] private Mesh sourceMesh;               // Original mesh (filled automatically)
    [SerializeField] private Material[] zoneMaterials;      // One material per zone

    // Zone index of every triangle, saved in the scene
    [SerializeField, HideInInspector] private int[] triangleZones;

    private Mesh zonedMesh;                                  // Runtime copy with one submesh per zone

    public Mesh SourceMesh => sourceMesh;
    public Material[] ZoneMaterials => zoneMaterials;
    public int ZoneCount => zoneMaterials != null ? zoneMaterials.Length : 0;

    private void OnEnable()
    {
        Apply();
    }

    private void OnDestroy()
    {
        if (zonedMesh == null) return;

        if (Application.isPlaying) Destroy(zonedMesh);
        else DestroyImmediate(zonedMesh);
    }

    public int GetZone(int triangleIndex)
    {
        if (triangleZones == null || triangleIndex < 0 || triangleIndex >= triangleZones.Length)
        {
            return 0;
        }

        return triangleZones[triangleIndex];
    }

    public void SetTriangleZone(int triangleIndex, int zone)
    {
        if (triangleZones == null || triangleIndex < 0 || triangleIndex >= triangleZones.Length)
        {
            return;
        }

        triangleZones[triangleIndex] = zone;
    }

    public void FillAll(int zone)
    {
        if (!EnsureData()) return;

        for (int i = 0; i < triangleZones.Length; i++)
        {
            triangleZones[i] = zone;
        }
    }

    // Makes sure the source mesh and the triangle->zone array exist and match
    public bool EnsureData()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (sourceMesh == null && meshFilter.sharedMesh != zonedMesh)
        {
            sourceMesh = meshFilter.sharedMesh;
        }

        if (sourceMesh == null) return false;

        int triangleCount = sourceMesh.triangles.Length / 3;
        if (triangleZones == null || triangleZones.Length != triangleCount)
        {
            triangleZones = new int[triangleCount];   // Everything starts in zone 0
        }

        return true;
    }

    public void Apply()
    {
        if (!EnsureData() || ZoneCount == 0) return;

        int[] triangles = sourceMesh.triangles;

        List<int>[] trianglesPerZone = new List<int>[ZoneCount];
        for (int i = 0; i < ZoneCount; i++)
        {
            trianglesPerZone[i] = new List<int>();
        }

        for (int t = 0; t < triangleZones.Length; t++)
        {
            int zone = Mathf.Clamp(triangleZones[t], 0, ZoneCount - 1);
            trianglesPerZone[zone].Add(triangles[t * 3]);
            trianglesPerZone[zone].Add(triangles[t * 3 + 1]);
            trianglesPerZone[zone].Add(triangles[t * 3 + 2]);
        }

        if (zonedMesh == null)
        {
            zonedMesh = Instantiate(sourceMesh);
            zonedMesh.name = sourceMesh.name + " (zoned)";
            zonedMesh.hideFlags = HideFlags.HideAndDontSave;
        }

        zonedMesh.subMeshCount = ZoneCount;
        for (int i = 0; i < ZoneCount; i++)
        {
            zonedMesh.SetTriangles(trianglesPerZone[i], i);
        }

        GetComponent<MeshFilter>().sharedMesh = zonedMesh;
        GetComponent<MeshRenderer>().sharedMaterials = zoneMaterials;
    }
}