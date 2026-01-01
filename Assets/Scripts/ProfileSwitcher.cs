using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ProfileSwitcher : MonoBehaviour
{
    [Header("Scene Switch Settings")]
    public string targetSceneName;

    [Header("Runtime Terrain Layer Switch")]
    public TerrainLayer[] targetTerrainLayers;

    public bool triggered = false;

    void Update()
    {
        if (triggered)
        {
            triggered = false;
            StartCoroutine(SwitchSceneAndApplyTerrainLayers());
        }
    }

    IEnumerator SwitchSceneAndApplyTerrainLayers()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(targetSceneName);
        while (!load.isDone)
            yield return null;

        // Wait a few frames to ensure terrain is fully initialized
        yield return null;
        yield return null;
        yield return null;

        Terrain terrain = FindAnyObjectByType<Terrain>();
        if (terrain != null && targetTerrainLayers != null && targetTerrainLayers.Length > 0)
        {
            TerrainData clonedData = Instantiate(terrain.terrainData);
            clonedData.terrainLayers = targetTerrainLayers;
            terrain.terrainData = clonedData;

            Debug.Log("✅ Successfully applied new terrain layers at runtime.");
        }
        else
        {
            Debug.LogWarning("⚠️ Terrain or layer array missing.");
        }
    }
}
