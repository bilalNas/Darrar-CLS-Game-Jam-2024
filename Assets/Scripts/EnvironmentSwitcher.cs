using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_POST_PROCESSING_STACK_V2
using UnityEngine.Rendering.PostProcessing;
#endif

public class EnvironmentSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class EnvProfile
    {
        [Header("Terrain")]
        public Terrain terrain;
        public Material terrainMaterial;      // e.g. your custom terrain shader material

        [Header("Sky & Lighting")]
        public Material skyboxMaterial;       // assign your skybox here
        public Color ambientLightColor;
        public Color fogColor;
        public bool enableFog;
        public FogMode fogMode;
        public float fogDensity;
        public float fogStartDistance;
        public float fogEndDistance;

        [Header("Post-Processing (Built-in PPSv2)")]
        public PostProcessProfile ppProfile;  // if using Post Processing Stack v2

        [Header("URP / HDRP Volumes")]
        public VolumeProfile volumeProfile;   // if you're on URP/HDRP

        [Header("Optional GameObjects")]
        public GameObject[] enableOnThisProfile;
        public GameObject[] disableOnThisProfile;
    }

    public EnvProfile profileA;
    public EnvProfile profileB;

    private bool _usingA = true;

    private void Start()
    {
        // initialize to Profile A
        ApplyProfile(profileA);
    }

    /// <summary>
    /// Call this to switch between A and B
    /// </summary>
    public void ToggleEnvironment()
    {
        _usingA = !_usingA;
        ApplyProfile(_usingA ? profileA : profileB);
    }

    private void ApplyProfile(EnvProfile p)
    {
        // --- TERRAIN MATERIAL ---
        if (p.terrain != null && p.terrainMaterial != null)
            p.terrain.materialTemplate = p.terrainMaterial;

        // --- SKYBOX & AMBIENT ---
        if (p.skyboxMaterial != null)
            RenderSettings.skybox = p.skyboxMaterial;

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = p.ambientLightColor;

        // --- FOG ---
        RenderSettings.fog = p.enableFog;
        RenderSettings.fogColor = p.fogColor;
        RenderSettings.fogMode = p.fogMode;
        RenderSettings.fogDensity = p.fogDensity;
        RenderSettings.fogStartDistance = p.fogStartDistance;
        RenderSettings.fogEndDistance = p.fogEndDistance;

        // --- POST-PROCESSING STACK V2 ---
        #if UNITY_POST_PROCESSING_STACK_V2
        var volume = FindFirstObjectByType<PostProcessVolume>();
        if (volume != null && p.ppProfile != null)
            volume.profile = p.ppProfile;
        #endif

        // --- URP / HDRP VOLUMES ---
        var globalVolume = FindFirstObjectByType<Volume>();
        if (globalVolume != null && p.volumeProfile != null)
            globalVolume.profile = p.volumeProfile;

        // --- TOGGLE ASSETS ---
        SetActiveList(p.enableOnThisProfile, true);
        SetActiveList(p.disableOnThisProfile, false);
    }

    private void SetActiveList(GameObject[] list, bool active)
    {
        if (list == null) return;
        foreach (var go in list)
            if (go != null)
                go.SetActive(active);
    }
}
