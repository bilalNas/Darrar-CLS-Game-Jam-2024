using UnityEngine;

[CreateAssetMenu(menuName = "Terrain/Runtime Terrain Layer Profile")]
public class TerrainLayerProfile : ScriptableObject
{
    public TerrainLayer[] terrainLayers;
}
