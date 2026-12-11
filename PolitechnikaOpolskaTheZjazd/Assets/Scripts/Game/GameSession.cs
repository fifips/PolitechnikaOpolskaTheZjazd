using UnityEngine;

namespace TheZjazd.Game
{
    /// <summary>
    /// The one object that lives for the whole game: it holds the ECTS counter, the game clock and the HUD.
    /// Unity runs <see cref="SpawnOnGameStart"/> by itself before the first scene loads (RuntimeInitializeOnLoadMethod),
    /// and DontDestroyOnLoad keeps the object alive when scenes change, so nobody has to place it in a scene.
    /// Other code reaches it through <see cref="Instance"/>.
    /// </summary>
    public class GameSession : MonoBehaviour
    {
        /// <summary>The prefab's name inside Assets/Resources (Resources.Load can only load from there).</summary>
        public const string PrefabResourceName = "GameSession";

        [SerializeField] Hud hud;
        // Serialized (not just created in code) so Unity keeps them if scripts are recompiled during Play mode.
        [SerializeField] EctsWallet wallet = new EctsWallet();
        [SerializeField] GameClock clock = new GameClock();

        public static GameSession Instance { get; private set; }

        public IEctsWallet Wallet => wallet;
        public GameClock Clock => clock;
        public Hud Hud => hud;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void SpawnOnGameStart()
        {
            if (Instance != null) return;

            var prefab = Resources.Load<GameSession>(PrefabResourceName);
            if (prefab == null)
            {
                Debug.LogError("GameSession prefab missing: run Zjazd/Build GameSession Prefab");
                return;
            }
            Instantiate(prefab).name = PrefabResourceName;
        }

        void Awake()
        {
            // Only one may exist, e.g. if someone also dropped the prefab into a scene.
            if (Instance != null && Instance != this)
            {
                // Destroy only happens at the end of the frame: switch it off now so its Update and HUD don't run once.
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            hud.HideTask();
            // Health and energy don't exist yet, so both bars start (and stay) full.
            hud.ShowHealth(1f);
            hud.ShowEnergy(1f);
        }

        // Runs after Awake, and again after scripts are recompiled during Play mode (which clears static
        // fields and event subscriptions but keeps serialized ones), so the connection to the HUD is made here.
        void OnEnable()
        {
            if (Instance == null) Instance = this;
            if (Instance != this) return;

            wallet.Changed += hud.ShowEcts;
            hud.ShowEcts(wallet.Total);
            hud.ShowGameTime(clock.ElapsedSeconds);
        }

        void OnDisable()
        {
            if (Instance == this) wallet.Changed -= hud.ShowEcts;
        }

        void Update()
        {
            // Time.deltaTime is scaled time, so the clock stops while the game is frozen (Time.timeScale = 0).
            clock.Advance(Time.deltaTime);
            hud.ShowGameTime(clock.ElapsedSeconds);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
