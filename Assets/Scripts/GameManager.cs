using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager current; // singleton
    public enum GameState { Playing, Paused, GameOver }
    public enum DeathCause { Unknown, Crashed, Flipped, OutOfBounds, Overrun }
    public DeathCause LastCause { get; private set; }
    public double Distance => currentDistance;
    public bool LastRoundNewBest { get; private set; }
    public GameState state;
    public event System.Action<GameState> StateChanged;
    private CancellationTokenSource _cts; // the game-over slow-down; cancelled on pause and on a new round
    private bool slowing;                 // slow-down started but not finished (restarted on resume)
    private float slowRate;               // kept across pauses so a restart decelerates at the same rate
    private bool pausedFlag;              // last pause state seen, so repeated PausedChanged calls are ignored
    private LifecycleGuard _lifecycleGuard;

    public TextMeshProUGUI scoreText;
    public PlayerCarController playerCar; // Player will assign itself at start.
    [SerializeField] private float startSpeed;
    [SerializeField] private float startWidth;
    [SerializeField] private Vector2 spawnDistanceRange;
    
    public static float currentSpeed; // what the world actually scrolls at (negative)
    private float baseSpeed;          // the difficulty ramp; currentSpeed recovers toward this after penalties

    [Header("Speed penalties")]
    [SerializeField] private float speedRampPerMinute = 3f;
    [SerializeField] private float speedRecoveryPerSecond = 2f; // how fast currentSpeed climbs back to baseSpeed
    [SerializeField, Range(0f, 1f)] private float minSpeedFraction = 0.35f; // penalties can't drop below this share of baseSpeed
    private static double currentDistance;
    public static float roadWidth;
    
    float zombieDistance; // distance until next zombie spawn
    float obstacleDistance; // 
    
    private float roundStartTime;
    private int roundCoinsEarned;
    private int attempt;

    private Pool zombiePool, obstaclePool; // roadside scenery and telephone poles: RoadsideSpawner
    [SerializeField] GameObject zombiePrefab;
    [SerializeField] GameObject[] obstaclePrefabs; // todo perhaps convert to multiple small pools later, one for each specific obstacle type, and one large pool for basic props

    // public ObjectPool<item>
    // public ObjectPool<Obstacle> // 2 of each variant should be good
    
    void OnEnable()  { LifecycleGuard.PausedChanged += OnPausedChanged; }
    void OnDisable() { LifecycleGuard.PausedChanged -= OnPausedChanged; CancelSlowDown(); }

    // Lab 11A Part C: Home, calls, Back and the notification shade all raise PausedChanged (the pause menu).
    // On pause: cancel every running Awaitable and save. On resume: restart only what hadn't finished.
    void OnPausedChanged(bool paused)
    {
        if (paused == pausedFlag) return; // a repeat, or the launch-time "false"
        pausedFlag = paused;
        if (paused)
        {
            CancelSlowDown();
            if (Wallet.wallet != null) WalletSave.Save(Wallet.wallet); // Back/shade never reach OnApplicationPause(true)
            PlayerPrefs.Save();
            return;
        }
        if (slowing) StartSlowDown(); // the game-over slow-down was interrupted: carry on from the current speed
    }

    void Awake() // Called before Start
    {
        if(current != null) Destroy((this));
        current = this;
        _lifecycleGuard = FindAnyObjectByType<LifecycleGuard>();
        
        // initialise pools
        zombiePool = new Pool(zombiePrefab);
        zombiePool.CreatePool(10);
        obstaclePool = new Pool(obstaclePrefabs);
        obstaclePool.CreatePool(10);

        NewGame();
    }

    // Update is called once per frame
    void Update()
    {
        if (LifecycleGuard.IsPaused) return;
        float dist = Time.deltaTime * currentSpeed; // negative
        // if in play
        // loop timers for spawning stuff
        // if spawn,
        // randomise spawning type/num based on difficulty
        
        zombieDistance += dist;
        if(zombieDistance <= 0 && !BiomeManager.SpawnsBlocked) SpawnZombie(); // no spawns inside the biome-switch tunnel
        obstacleDistance += dist;
        if(obstacleDistance <= 0 && !BiomeManager.SpawnsBlocked) SpawnObstacle();

        if (state == GameState.Playing) currentDistance -= dist; // the coast after a crash doesn't count, so the score matches the saved best
        if (state == GameState.Playing) // during GameOver the SlowDown routine owns currentSpeed
        {
            baseSpeed -= speedRampPerMinute * Time.deltaTime / 60f;
            currentSpeed = Mathf.MoveTowards(currentSpeed, baseSpeed, speedRecoveryPerSecond * Time.deltaTime);
        }
        scoreText.SetText("{0:2}m", (float)currentDistance); // TMP formats into its own buffer: no string allocation per frame
    }

    public void NewGame()
    {
        // Initialise Pools
        zombiePool.Reset();
        obstaclePool.Reset();
        // repair pickups are children of obstacles (ObstaclePickups), so the obstacle pool resets them too
        
        // reset values & difficulty
        CancelSlowDown(); // completely reset the cancel token
        slowing = false;

        currentSpeed = baseSpeed = startSpeed;
        roadWidth = startWidth;
        currentDistance = 0;
        roundStartTime = Time.time;
        roundCoinsEarned = 0;
        
        // Check playerCar exists
        // playerCar.reset
        playerCar.ResetCar();
        
        // place starting obstacles / zombies
        // start obstacle interval timer
        
        // play
        state = GameState.Playing;
        StateChanged?.Invoke(GameState.Playing);
        _lifecycleGuard.SetPaused(false);
        
        Telemetry.Log("level_start",
            ("level_id", "Game"),
            ("attempt", ++attempt),
            ("coins", Wallet.wallet.Coins));
    }

    // Knock a share of the current speed off (scrapes, slow areas, zombie hits). It recovers back to baseSpeed over time.
    public void ApplySpeedPenalty(float fraction)
    {
        if (state != GameState.Playing) return;
        float floor = baseSpeed * minSpeedFraction; // speeds are negative, so the floor is the value closest to 0
        currentSpeed = Mathf.Min(currentSpeed * (1f - fraction), floor);
    }

    public void Pause() // can be called by LifeCycleGuard to trigger pause state. 
    {
        state = GameState.Paused;
        StateChanged?.Invoke(GameState.Paused); // todo check if this state will be used by anything
    }

    // Coins earned during play go through here so the round total reaches telemetry (coins_earned was always 0).
    public void EarnCoins(int amount)
    {
        if (Wallet.wallet != null) Wallet.wallet.Earn(amount);
        roundCoinsEarned += amount;
        AudioManager.Play(Sfx.CoinEarned);
    }

    public void GameOver(DeathCause cause = DeathCause.Unknown)
    {
        if (state == GameState.GameOver)  return;
        LastCause = cause;
        LastRoundNewBest = HighScore.Submit((float)currentDistance);

        // immediately slow down scrolling
        slowRate = currentSpeed / 5;
        slowing = true;
        if (!LifecycleGuard.IsPaused) StartSlowDown(); // if paused right now, OnPausedChanged(false) starts it
        
        // stop object spawning (might be dependent on scrolling anyway, TBD)
        
        
        // play death animation/scene (allowing the camera to move if needed)
        
        state = GameState.GameOver;
        StateChanged?.Invoke(GameState.GameOver);
        Telemetry.Log("level_gameOver",
            ("level_id", "Game"),
            ("time_s", Time.time - roundStartTime),
            ("coins_earned", roundCoinsEarned),
            ("score", currentDistance),
            ("cause", cause.ToString()),
            ("new_best", LastRoundNewBest));

        // the results panel (UI_ResultsMenu) listens to StateChanged and appears after a short delay

        Debug.Log("Game Over: " + cause);
    }
    void StartSlowDown()
    {
        CancelSlowDown();
        // linked to the app's exit token, so the loop also stops on quit
        _cts = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
        _ = SlowDown(_cts.Token); // assigns awaitable to var so the following code can continue
    }

    void CancelSlowDown()
    {
        if (_cts == null) return;
        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }

    private async Awaitable SlowDown(CancellationToken cancellationToken)
    {
        try
        {
            while (currentSpeed < 0) // remember speed is stored in negatives
            {
                currentSpeed -= slowRate * Time.deltaTime;
                if (currentSpeed > 0) currentSpeed = 0;

                // Pauses *only* this method until the next frame
                await Awaitable.NextFrameAsync(cancellationToken);
            }
            slowing = false; // finished: never restarted by a later resume
        }
        catch (System.OperationCanceledException) { } // paused, new round, or quit: the expected path
    }
    

    void SpawnZombie()
    {
        zombiePool.spawn(new Vector3(Random.Range(-roadWidth/2, roadWidth/2), 1, 80), Quaternion.identity);
        
        // reset timer
        zombieDistance = Random.Range(spawnDistanceRange.x, spawnDistanceRange.y);
    }

    public void SpawnTen()
    {
        for (int i = 0; i < 10; i++)
        {
            zombiePool.spawn(new Vector3(Random.Range(-roadWidth/2, roadWidth/2), 1, 80), Quaternion.identity);
        }
    }

    void SpawnObstacle()
    {
        obstaclePool.spawn(new Vector3(Random.Range(-roadWidth/2, roadWidth/2), 0, 80), Quaternion.identity);

        // reset timer
        obstacleDistance = Random.Range(spawnDistanceRange.x, spawnDistanceRange.y);
    }
}

// TODO s
/* 
 * Reset the wallet (PlayerPrefs.DeleteAll() from a debug button or the editor menu Edit > Clear All PlayerPrefs), then play on the phone for three minutes with a stopwatch.
 * Note: time of the first upgrade, coins at three minutes, upgrades bought.
 * Target: first upgrade inside 2 minutes, roughly the fifth by the end of a 10-minute session on the 100 * 1.5^level curve (100, 150, 225, 337, 506). Tune the earn amount, not the curve, until the first target holds.
 * Journal: earn amount before and after, the numbers above, and one sentence on why the upgrade you chose is felt by the player. Lab B replaces the stopwatch with telemetry.
 * switch off Adaptive performance logging before the CA2 build).
 */
//