using UnityEngine;

// Alternates biomes during a run. Every `switchEvery` metres a tunnel hill is sent down the road; obstacle, zombie and
// roadside spawning pauses while the hill passes the spawn line, and the biome changes while the camera is inside the
// tunnel (sky, fog, ambient, ground/road materials, roadside set). Every new round starts on the first biome.
public class BiomeManager : MonoBehaviour
{
    [SerializeField] BiomeDefinition[] sequence;        // e.g. Desert, Rural (loops)
    [SerializeField] float switchEvery = 1500f;          // metres between biome changes
    [SerializeField] GameObject tunnelPrefab;
    [SerializeField] RoadsideSpawner roadside;
    [SerializeField] ScrollWithWorld ground, road;
    [SerializeField] float spawnZ = 80f;                 // same spawn line as everything else

    [Header("Tunnel layout (metres from the prefab's pivot)")]
    [SerializeField] float hillNear = 100f;              // near end of the cutting/hill (towards the player): no roadside props inside it
    [SerializeField] float hillFar = 100f;               // far end of the cutting/hill
    [SerializeField] float entrance = 34f;               // tunnel entrance: no obstacles or zombies between entrance and exit
    [SerializeField] float exit = 24f;                   // tunnel exit
    [SerializeField] float blendTime = 1.2f;             // fog/ambient blend after the swap

    public static bool SpawnsBlocked { get; private set; } // read by GameManager for obstacles and zombies

    int index;
    double nextSwitchAt;
    GameObject tunnel;
    bool swapped;
    Transform cam;

    // fog/ambient blend
    float blendT = -1f;
    Color fogFrom, skyFrom, eqFrom, gndFrom;
    float startFrom, endFrom;
    BiomeDefinition blendTo;

    public BiomeDefinition Current => sequence != null && sequence.Length > 0 ? sequence[index] : null;

    void Start()
    {
        cam = Camera.main != null ? Camera.main.transform : null;
        if (tunnelPrefab != null)
        {
            tunnel = Instantiate(tunnelPrefab);
            tunnel.SetActive(false);
        }
        if (GameManager.current != null) GameManager.current.StateChanged += OnStateChanged;
        ResetToFirst();
    }

    void OnDestroy()
    {
        if (GameManager.current != null) GameManager.current.StateChanged -= OnStateChanged;
        SpawnsBlocked = false;
    }

    void OnStateChanged(GameManager.GameState s)
    {
        if (s == GameManager.GameState.Playing) ResetToFirst();
    }

    void ResetToFirst()
    {
        index = 0;
        nextSwitchAt = switchEvery;
        swapped = false;
        blendT = -1f;
        SpawnsBlocked = false;
        if (roadside != null) roadside.Blocked = false;
        if (tunnel != null) tunnel.SetActive(false);
        var b = Current;
        if (b == null) return;
        ApplyLook(b, 1f, b);
        SetMaterials(b);
        if (roadside != null && roadside.Biome != b)
        {
            roadside.SetBiome(b);
            roadside.Restart();
        }
    }

    void Update()
    {
        if (LifecycleGuard.IsPaused || GameManager.current == null || Current == null) return;

        // send the tunnel down the road
        if (tunnel != null && !tunnel.activeSelf && GameManager.current.state == GameManager.GameState.Playing
            && GameManager.current.Distance >= nextSwitchAt && sequence.Length > 1)
        {
            tunnel.transform.position = new Vector3(0f, 0f, spawnZ + hillNear);
            tunnel.SetActive(true);
            swapped = false;
        }

        if (tunnel != null && tunnel.activeSelf)
        {
            tunnel.transform.position += Vector3.forward * (GameManager.currentSpeed * Time.deltaTime);
            float z = tunnel.transform.position.z;
            float camZ = cam != null ? cam.position.z : -12f;

            // nothing may spawn inside the tunnel; roadside props also stay out of the cutting's banks
            SpawnsBlocked = z - entrance < spawnZ + 5f && z + exit + 5f > spawnZ;
            if (roadside != null) roadside.Blocked = z - hillNear < spawnZ && z + hillFar > spawnZ;

            if (!swapped && z - entrance < camZ - 3f) Swap();          // camera is inside the tunnel
            if (z + hillFar < camZ - 20f)                                // fully behind the camera
            {
                tunnel.SetActive(false);
                SpawnsBlocked = false;
                if (roadside != null) roadside.Blocked = false;
            }
        }

        if (blendT >= 0f)
        {
            blendT += Time.deltaTime / Mathf.Max(0.01f, blendTime);
            ApplyLook(blendTo, Mathf.Clamp01(blendT), null);
            if (blendT >= 1f) blendT = -1f;
        }
    }

    void Swap()
    {
        swapped = true;
        index = (index + 1) % sequence.Length;
        nextSwitchAt += switchEvery;
        var b = Current;
        if (roadside != null) roadside.SetBiome(b);
        SetMaterials(b);
        RenderSettings.skybox = b.skybox != null ? b.skybox : RenderSettings.skybox;
        fogFrom = RenderSettings.fogColor; startFrom = RenderSettings.fogStartDistance; endFrom = RenderSettings.fogEndDistance;
        skyFrom = RenderSettings.ambientSkyColor; eqFrom = RenderSettings.ambientEquatorColor; gndFrom = RenderSettings.ambientGroundColor;
        blendTo = b;
        blendT = 0f;
    }

    void SetMaterials(BiomeDefinition b)
    {
        if (ground != null && b.groundMaterial != null) ground.SetMaterial(b.groundMaterial);
        if (road != null && b.roadMaterial != null) road.SetMaterial(b.roadMaterial);
    }

    // t = 1 applies the biome's look exactly; `instant` also sets the skybox (round start).
    void ApplyLook(BiomeDefinition b, float t, BiomeDefinition instant)
    {
        if (instant != null)
        {
            if (b.skybox != null) RenderSettings.skybox = b.skybox;
            RenderSettings.fogColor = b.fogColor;
            RenderSettings.fogStartDistance = b.fogStart;
            RenderSettings.fogEndDistance = b.fogEnd;
            RenderSettings.ambientSkyColor = b.ambientSky;
            RenderSettings.ambientEquatorColor = b.ambientEquator;
            RenderSettings.ambientGroundColor = b.ambientGround;
            return;
        }
        RenderSettings.fogColor = Color.Lerp(fogFrom, b.fogColor, t);
        RenderSettings.fogStartDistance = Mathf.Lerp(startFrom, b.fogStart, t);
        RenderSettings.fogEndDistance = Mathf.Lerp(endFrom, b.fogEnd, t);
        RenderSettings.ambientSkyColor = Color.Lerp(skyFrom, b.ambientSky, t);
        RenderSettings.ambientEquatorColor = Color.Lerp(eqFrom, b.ambientEquator, t);
        RenderSettings.ambientGroundColor = Color.Lerp(gndFrom, b.ambientGround, t);
    }
}
