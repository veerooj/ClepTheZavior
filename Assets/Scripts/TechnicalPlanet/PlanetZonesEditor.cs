using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlanetZones))]
public class PlanetZonesEditor : Editor
{
    private bool paintMode;
    private int selectedZone;
    private float brushRadius = 0.2f;   // World units

    // Cached mesh data so we don't reallocate it on every mouse move
    private Mesh cachedMesh;
    private Vector3[] cachedVertices;
    private int[] cachedTriangles;

    private void OnEnable()
    {
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    private void OnDisable()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
    }

    private void OnUndoRedo()
    {
        if (target != null)
        {
            ((PlanetZones)target).Apply();
        }
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PlanetZones planet = (PlanetZones)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Zone painter", EditorStyles.boldLabel);

        if (planet.ZoneCount == 0)
        {
            EditorGUILayout.HelpBox("Add at least one material to Zone Materials.", MessageType.Info);
            return;
        }

        paintMode = GUILayout.Toggle(paintMode, paintMode ? "Painting (click to stop)" : "Start painting", "Button");

        string[] zoneNames = new string[planet.ZoneCount];
        for (int i = 0; i < zoneNames.Length; i++)
        {
            Material material = planet.ZoneMaterials[i];
            zoneNames[i] = i + " - " + (material != null ? material.name : "None");
        }

        selectedZone = Mathf.Clamp(selectedZone, 0, planet.ZoneCount - 1);
        selectedZone = EditorGUILayout.Popup("Active zone", selectedZone, zoneNames);
        brushRadius = EditorGUILayout.Slider("Brush radius", brushRadius, 0.01f, 5f);

        if (GUILayout.Button("Fill everything with active zone"))
        {
            Undo.RecordObject(planet, "Fill planet zones");
            planet.FillAll(selectedZone);
            EditorUtility.SetDirty(planet);
            planet.Apply();
        }

        SceneView.RepaintAll();
    }

    private void OnSceneGUI()
    {
        if (!paintMode) return;

        PlanetZones planet = (PlanetZones)target;
        if (planet.ZoneCount == 0 || !planet.EnsureData()) return;

        Event e = Event.current;

        // Stops the Scene view from changing the selection while painting
        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        if (!RaycastMesh(planet, ray, out Vector3 localHit, out Vector3 localNormal))
        {
            return;
        }

        Transform planetTransform = planet.transform;
        Vector3 worldHit = planetTransform.TransformPoint(localHit);
        Vector3 worldNormal = planetTransform.TransformDirection(localNormal);

        // Brush preview
        Handles.color = Color.white;
        Handles.DrawWireDisc(worldHit, worldNormal, brushRadius);

        if (e.type == EventType.MouseMove)
        {
            SceneView.RepaintAll();
        }

        bool isPaintEvent = (e.type == EventType.MouseDown || e.type == EventType.MouseDrag)
                            && e.button == 0 && !e.alt;   // Alt is kept free for orbiting the camera

        if (isPaintEvent)
        {
            Paint(planet, worldHit, localNormal);
            e.Use();
        }
    }

    private void Paint(PlanetZones planet, Vector3 worldHit, Vector3 localHitNormal)
    {
        Transform planetTransform = planet.transform;
        Undo.RecordObject(planet, "Paint planet zone");

        float sqrRadius = brushRadius * brushRadius;
        int triangleCount = cachedTriangles.Length / 3;

        for (int i = 0; i < triangleCount; i++)
        {
            Vector3 v0 = cachedVertices[cachedTriangles[i * 3]];
            Vector3 v1 = cachedVertices[cachedTriangles[i * 3 + 1]];
            Vector3 v2 = cachedVertices[cachedTriangles[i * 3 + 2]];

            // Only paint triangles facing the same way as the surface under the cursor,
            // so the brush doesn't leak through to the other side of the planet
            Vector3 triangleNormal = Vector3.Cross(v1 - v0, v2 - v0);
            if (Vector3.Dot(triangleNormal, localHitNormal) <= 0f) continue;

            Vector3 centroidWorld = planetTransform.TransformPoint((v0 + v1 + v2) / 3f);
            if ((centroidWorld - worldHit).sqrMagnitude <= sqrRadius)
            {
                planet.SetTriangleZone(i, selectedZone);
            }
        }

        EditorUtility.SetDirty(planet);
        planet.Apply();
    }

    // Moller-Trumbore ray/triangle test against the source mesh (no collider needed)
    private bool RaycastMesh(PlanetZones planet, Ray worldRay, out Vector3 localHit, out Vector3 localNormal)
    {
        localHit = Vector3.zero;
        localNormal = Vector3.up;

        if (planet.SourceMesh != cachedMesh || cachedVertices == null)
        {
            cachedMesh = planet.SourceMesh;
            cachedVertices = cachedMesh.vertices;
            cachedTriangles = cachedMesh.triangles;
        }

        Transform planetTransform = planet.transform;
        Vector3 origin = planetTransform.InverseTransformPoint(worldRay.origin);
        Vector3 direction = planetTransform.InverseTransformVector(worldRay.direction);

        float bestDistance = float.MaxValue;
        bool found = false;

        for (int i = 0; i < cachedTriangles.Length; i += 3)
        {
            Vector3 v0 = cachedVertices[cachedTriangles[i]];
            Vector3 v1 = cachedVertices[cachedTriangles[i + 1]];
            Vector3 v2 = cachedVertices[cachedTriangles[i + 2]];

            Vector3 edge1 = v1 - v0;
            Vector3 edge2 = v2 - v0;
            Vector3 p = Vector3.Cross(direction, edge2);
            float determinant = Vector3.Dot(edge1, p);
            if (Mathf.Abs(determinant) < 1e-8f) continue;

            float inverseDeterminant = 1f / determinant;
            Vector3 s = origin - v0;
            float u = Vector3.Dot(s, p) * inverseDeterminant;
            if (u < 0f || u > 1f) continue;

            Vector3 q = Vector3.Cross(s, edge1);
            float v = Vector3.Dot(direction, q) * inverseDeterminant;
            if (v < 0f || u + v > 1f) continue;

            float distance = Vector3.Dot(edge2, q) * inverseDeterminant;
            if (distance > 0f && distance < bestDistance)
            {
                bestDistance = distance;
                localNormal = Vector3.Cross(edge1, edge2).normalized;
                found = true;
            }
        }

        if (found)
        {
            localHit = origin + direction * bestDistance;
        }

        return found;
    }
}