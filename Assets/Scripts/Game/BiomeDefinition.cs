using System;
using UnityEngine;

// One biome's look and roadside dressing. RoadsideSpawner reads the bands; the look fields (sky, fog, ambient,
// ground/road materials) are applied when the biome switch arrives (graphics pass phase 4).
[CreateAssetMenu(menuName = "Ride or Die/Biome", fileName = "Biome")]
public class BiomeDefinition : ScriptableObject
{
    [Header("Look")]
    public Material skybox;
    public Color fogColor = Color.gray;
    public float fogStart = 30f, fogEnd = 110f;
    public Color ambientSky = Color.white, ambientEquator = Color.gray, ambientGround = Color.gray;
    public Material groundMaterial, roadMaterial;

    [Header("Roadside dressing")]
    public RoadsideBand[] roadside;
}

// A strip of props beside the road, e.g. "trees 3-10 m from the edge, one every 8-15 m".
[Serializable]
public class RoadsideBand
{
    public string name;
    public GameObject[] prefabs;            // picked at random; each root needs MoveWithWorld so it scrolls and despawns
    public int poolSize = 10;
    public Vector2 offset = new(1f, 4f);    // metres beyond the road edge (min, max)
    public Vector2 spacing = new(10f, 20f); // metres between spawns along the road (min, max)
    [Range(0f, 1f)] public float chance = 1f; // chance per side per spawn, so bands can be sparse or one-sided
    public bool bothSides = true;
    public bool alignToRoad;                // guardrails/poles: face along the road, mirrored on the right; otherwise random yaw
    public Vector2 scale = Vector2.one;     // uniform scale range
}
