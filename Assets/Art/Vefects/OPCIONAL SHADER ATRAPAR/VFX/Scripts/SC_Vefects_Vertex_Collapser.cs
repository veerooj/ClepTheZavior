using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Vefects
{
    /// <summary>
    /// Unity version of BP_Collapser + MPC_Vefects_Vertex_Collapse_01.
    /// Sends the collapse values to every Vertex Collapse material as global shader properties.
    /// As in Unreal, the values are global: use one active collapser at a time.
    /// </summary>
    [ExecuteAlways]
    [AddComponentMenu("Vefects/Vertex Collapser")]
    public class SC_Vefects_Vertex_Collapser : MonoBehaviour
    {
        [Header("Collapse")]
        [Tooltip("World space offset added to this object's position.")]
        public Vector3 positionOffset = Vector3.zero;
        [Min(0f)] public float radius = 1f;
        [Range(0f, 1f)] public float hardness = 0.5f;
        public float collapseIntensity = 1f;

        [Header("Emission")]
        public Color emissionColor = new Color(1f, 0.2706f, 0f, 1f);
        public float emissionIntensity = 100f;

        [Header("Radius Demo (Edit Mode and Play Mode)")]
        [Tooltip("Loops the radius from Radius to Radius x Radius Demo Max and back, like the Unreal timeline.")]
        public bool animateRadius = true;
        public float radiusDemoMax = 0f;
        public float demoSpeed = 1f;

        [Header("Debug")]
        [Tooltip("Shows the collapse radius as a sphere, like SphereDebug in BP_Collapser.")]
        public bool activeDebug = true;
        public Mesh debugSphereMesh;
        public Material debugSphereMaterial;

        // Same keys as the RadiusDemo timeline: 0 -> 1 -> 0 in 2 seconds, flat tangents.
        static readonly AnimationCurve RadiusCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(1f, 1f, 0f, 0f),
            new Keyframe(2f, 0f, 0f, 0f));

        static readonly int PositionId = Shader.PropertyToID("_VertexCollapsePosition");
        static readonly int RadiusId = Shader.PropertyToID("_VertexCollapseRadius");
        static readonly int HardnessId = Shader.PropertyToID("_VertexCollapseHardness");
        static readonly int IntensityId = Shader.PropertyToID("_VertexCollapseIntensity");
        static readonly int EmissionColorId = Shader.PropertyToID("_VertexCollapseEmissionColor");
        static readonly int EmissionIntensityId = Shader.PropertyToID("_VertexCollapseEmissionIntensity");

        float demoTime;
        GameObject debugSphere;
#if UNITY_EDITOR
        double lastEditorTime;
#endif

        public Vector3 CollapsePosition => transform.position + positionOffset;
        public float CurrentRadius { get; private set; }

        void OnEnable()
        {
            demoTime = 0f;
#if UNITY_EDITOR
            lastEditorTime = EditorApplication.timeSinceStartup;
            EditorApplication.update += EditorTick;
#endif
            Apply();
        }

        void OnDisable()
        {
            // A radius of 0 leaves every mesh untouched.
            Shader.SetGlobalFloat(RadiusId, 0f);
#if UNITY_EDITOR
            EditorApplication.update -= EditorTick;
#endif
            DestroyDebugSphere();
        }

        void LateUpdate()
        {
            if (Application.isPlaying)
                Advance(Time.deltaTime);

            Apply();
        }

#if UNITY_EDITOR
        // Edit Mode has no continuous Update, so the demo is driven by the editor loop.
        void EditorTick()
        {
            double now = EditorApplication.timeSinceStartup;
            float deltaTime = Mathf.Min((float)(now - lastEditorTime), 0.1f);
            lastEditorTime = now;

            if (Application.isPlaying || !animateRadius)
                return;

            Advance(deltaTime);
            Apply();
            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();
        }
#endif

        void Advance(float deltaTime)
        {
            if (animateRadius)
                demoTime = Mathf.Repeat(demoTime + deltaTime * demoSpeed, 2f);
        }

        void Apply()
        {
            CurrentRadius = animateRadius
                ? Mathf.Lerp(radius, radius * radiusDemoMax, RadiusCurve.Evaluate(demoTime))
                : radius;

            Shader.SetGlobalVector(PositionId, CollapsePosition);
            Shader.SetGlobalFloat(RadiusId, CurrentRadius);
            Shader.SetGlobalFloat(HardnessId, hardness);
            Shader.SetGlobalFloat(IntensityId, collapseIntensity);
            // Sent as a vector in linear space, so it matches the Unreal LinearColor.
            Shader.SetGlobalVector(EmissionColorId, emissionColor.linear);
            Shader.SetGlobalFloat(EmissionIntensityId, emissionIntensity);

            UpdateDebugSphere();
        }

        // The sphere is a temporary object: it is never saved in the scene or in the prefab.
        void UpdateDebugSphere()
        {
            if (!activeDebug || debugSphereMesh == null || debugSphereMaterial == null)
            {
                DestroyDebugSphere();
                return;
            }

            if (debugSphere == null)
            {
                debugSphere = new GameObject("SphereDebug", typeof(MeshFilter), typeof(MeshRenderer));
                debugSphere.hideFlags = HideFlags.HideAndDontSave;
                var newRenderer = debugSphere.GetComponent<MeshRenderer>();
                newRenderer.shadowCastingMode = ShadowCastingMode.Off;
                newRenderer.receiveShadows = false;
#if UNITY_EDITOR
                SceneVisibilityManager.instance.DisablePicking(debugSphere, false);
#endif
            }

            debugSphere.layer = gameObject.layer;
            debugSphere.GetComponent<MeshFilter>().sharedMesh = debugSphereMesh;
            debugSphere.GetComponent<MeshRenderer>().sharedMaterial = debugSphereMaterial;
            debugSphere.transform.position = CollapsePosition;
            // The Unity sphere has a radius of 0.5.
            debugSphere.transform.localScale = Vector3.one * (CurrentRadius * 2f);
        }

        void DestroyDebugSphere()
        {
            if (debugSphere == null)
                return;

            if (Application.isPlaying)
                Destroy(debugSphere);
            else
                DestroyImmediate(debugSphere);
            debugSphere = null;
        }
    }
}
