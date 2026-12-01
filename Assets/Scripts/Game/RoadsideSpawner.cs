using System.Collections.Generic;
using UnityEngine;

// Spawns pooled scenery on both sides of the road from the current biome's bands (trees, rocks, guardrails, poles...).
// Props scroll with MoveWithWorld and switch themselves off behind the camera, so the pools refill on their own.
// Each new round clears the pools and pre-fills the visible stretch so the road never starts empty.
public class RoadsideSpawner : MonoBehaviour
{
    [SerializeField] BiomeDefinition biome;
    [SerializeField] float spawnZ = 80f;   // same spawn line as obstacles and zombies (inside the fog)
    [SerializeField] float despawnZ = -10f; // MoveWithWorld switches objects off behind this

    class BandState
    {
        public RoadsideBand band;
        public Pool pool;
        public float untilNext; // metres until the next spawn
    }

    readonly List<BandState> bands = new();

    public BiomeDefinition Biome => biome;

    void Start()
    {
        SetBiome(biome);
        if (GameManager.current != null) GameManager.current.StateChanged += OnStateChanged;
    }

    void OnDestroy()
    {
        if (GameManager.current != null) GameManager.current.StateChanged -= OnStateChanged;
    }

    void OnStateChanged(GameManager.GameState s)
    {
        if (s == GameManager.GameState.Playing) Restart(); // NewGame: fresh road
    }

    // Swap the dressing set. Props already on the road just scroll away; new ones come from the new biome.
    public void SetBiome(BiomeDefinition next)
    {
        biome = next;
        bands.Clear();
        if (biome == null || biome.roadside == null) return;
        foreach (var b in biome.roadside)
        {
            if (b.prefabs == null || b.prefabs.Length == 0) continue;
            var pool = new Pool(b.prefabs);
            pool.CreatePool(b.poolSize);
            bands.Add(new BandState { band = b, pool = pool, untilNext = Random.Range(0f, b.spacing.y) });
        }
        Prefill();
    }

    void Restart()
    {
        foreach (var s in bands) s.pool.Reset();
        Prefill();
    }

    // Fill the stretch between the camera and the spawn line, as if the props had been spawning all along.
    void Prefill()
    {
        foreach (var s in bands)
        {
            for (float z = despawnZ + Random.Range(0f, s.band.spacing.x); z < spawnZ; z += Random.Range(s.band.spacing.x, s.band.spacing.y))
                SpawnPair(s, z);
            s.untilNext = Random.Range(s.band.spacing.x, s.band.spacing.y);
        }
    }

    void Update()
    {
        if (LifecycleGuard.IsPaused) return;
        float dist = -GameManager.currentSpeed * Time.deltaTime; // currentSpeed is negative
        if (dist <= 0f) return;
        foreach (var s in bands)
        {
            s.untilNext -= dist;
            if (s.untilNext > 0f) continue;
            SpawnPair(s, spawnZ);
            s.untilNext += Random.Range(s.band.spacing.x, s.band.spacing.y);
        }
    }

    void SpawnPair(BandState s, float z)
    {
        var b = s.band;
        float edge = GameManager.roadWidth * 0.5f;
        for (int side = -1; side <= 1; side += 2)
        {
            if (!b.bothSides && side == 1) continue;
            if (Random.value > b.chance) continue;
            float x = side * (edge + Random.Range(b.offset.x, b.offset.y));
            Quaternion rot = b.alignToRoad
                ? Quaternion.Euler(0f, side > 0 ? 180f : 0f, 0f)
                : Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            var go = s.pool.spawn(new Vector3(x, 0f, z), rot);
            if (go == null) continue;
            go.transform.localScale = Vector3.one * Random.Range(b.scale.x, b.scale.y);
        }
    }
}
