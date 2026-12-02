using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum WeekBoothMode
{
    MamaElevator = 1,
    PigletRopePulley = 2,
    MamaArrowPool = 3,
    MeatParabolicCombo = 4,
    BasketArmorShield = 5,
    ArrowDeflectStick = 6,
    Week03ParticlesZoom = 7,
    WolfPatterns4Wave = 8,
    OddEvenParityDemo = 9,
    WolfTrackerLifecycle = 10,
    Week04ParticlesZoom = 11,
    MultiHpBalloonShrink = 12,
    WolfThrowRockIntercept = 13,
    LadderClimbHoldBite = 14,
    BoulderPushHoldDrop = 15,
    OddVsEvenBalloonTough = 16,
    Week05ParticlesZoom = 17,
    BossShield5Hits = 18,
    BossMeatBypassEscape = 19,
    TreeTopBossFruit = 20,
    LevelScalingStages = 21,
    Week06ParticlesZoom = 22,
    BonusFamicomNakamoto = 23,
    BonusMeatBalloonBounce = 24,
    BonusMeatBonusStage = 25,
    BonusFruitsThreeTypes = 26,
    Week07ParticlesZoom = 27,
    StageThemesGallery = 28,
    CutscenesGallery = 29,
    UiMainMenuAttract = 30,
    UiGameplayHudLive = 31,
    ScoreAndComboSystem = 32,
    UiStageClearBonus = 33,
    UiGameOverFlow = 34,
    UiNameEntryAndBoard = 35
}

[System.Serializable]
public class ShowcaseUiHudRefs
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI livesText;
    public Transform livesContainer;
    public GameObject lifeIconPrefab;
    public List<GameObject> lifeIcons = new();
    public TextMeshProUGUI stageText;
    public GameObject wolfIcon;
    public TextMeshProUGUI remainingWolvesText;
    public GameObject cliffCounterPanel;
    public TextMeshProUGUI cliffCounterText;
}

[System.Serializable]
public class ShowcaseUiScreenRefs
{
    public GameObject titlePanel;
    public TextMeshProUGUI player1Text;
    public TextMeshProUGUI player2Text;
    public RectTransform balloonCursor;
    public Color selectedColor = Color.yellow;
    public Color unselectedColor = Color.white;
    public float balloonXOffset = -45f;

    public GameObject stageClearScreen;
    public GameObject gameOverScreen;
    public GameObject bonusResultPanel;
    public GameObject bonusTransitionOverlay;
    public TextMeshProUGUI bonusTransitionLineText;
    public TextMeshProUGUI bonusDetailText;
    public TextMeshProUGUI gameOverFlowHintText;

    public GameObject nameEntryScreen;
    public TextMeshProUGUI[] nameCharTexts;
    public TextMeshProUGUI namePromptText;

    public GameObject leaderboardScreen;
    public TextMeshProUGUI[] rankTexts;
    public TextMeshProUGUI[] scoreTexts;
    public TextMeshProUGUI[] nameTexts;
    public TextMeshProUGUI[] stageTexts;
}

[System.Serializable]
public class ShowcaseCutsceneSlot
{
    public string cutsceneTitle;
    public string detailSummary;
    public Color themeAccent = new Color(0.26f, 0.56f, 0.84f, 1f);
    public GameObject stageRoot;
    public StageCutsceneController cutsceneController;
    public ShowcaseCutsceneKind cutsceneKind = ShowcaseCutsceneKind.MainMenuAttract;
    public int stageNumber = 1;
    public PlayerController playerRef;
    public ElevatorRope elevatorRope;
    public MainMenuController mainMenuRef;
    public int audioThemeIndex = 0;
}

[System.Serializable]
public class ShowcaseStageThemeSlot
{
    public string stageTitle;
    public string skinSummary;
    public Color themeAccent = new Color(0.84f, 0.44f, 0.16f, 1f);
    public GameObject stageRoot;
    public Transform playerTransform;
    public Animator mamaAnimator;
    public ElevatorRope elevatorRope;
    public float minLocalY = -3.3f;
    public float maxLocalY = 3.3f;
    public float moveSpeed = 2.6f;
    public Wolf wolfTemplate;
    public int audioThemeIndex;
    public bool isDescendingStage = true;
    public Vector2 wolfSpawnLocalPos = new Vector2(-8.2f, 3.35f);
    public float[] wolfLaneLocalX;
    public float wolfGroundLocalY = -3.65f;
    public float wolfCliffLocalY = 3.35f;
}

/// <summary>
/// ตัวขับเคลื่อนแต่ละ "ช่องระบบ" (Booth) โดยใช้ GameObject, Animator และ Script จริงที่ Clone มาจาก Scene เกมจริง
/// รองรับทั้ง Week 02 และ Week 03 รวมถึงช่อง Particle Zoom 1:1 สำหรับโชว์เอฟเฟกต์ชิ้นเล็กให้เห็นชัดเจน
/// </summary>
public class WeekBoothDriver : MonoBehaviour
{
    [Header("Booth Info (Cartoon Card)")]
    public int boothIndex;
    public string channelTitle = "ช่อง 1";
    public Color accentColor = new Color(0.24f, 0.58f, 0.88f, 1f);
    [TextArea(2, 4)] public string programmerText;
    [TextArea(2, 4)] public string soundText;
    [TextArea(2, 4)] public string vfxText;

    [Header("Camera Focus")]
    public Vector3 focusCameraPos = new Vector3(0f, 0.65f, -10f);
    public float focusOrthoSize = 3.85f;

    [Header("Booth System References")]
    public WeekBoothMode mode = WeekBoothMode.MamaElevator;
    public Transform actorTransform;
    public Animator mamaAnimator;
    public PlayerController playerControllerRef;
    public ElevatorRope elevatorRope;
    public LineRenderer simpleVerticalRope;
    public ArrowShooter arrowShooter;
    public Transform boothViewportRoot;
    public Transform stageContentTransform;

    [Header("Week 03 Extra References")]
    public GameObject meatPrefab;
    public Transform meatSpawnPoint;
    public GameObject heldMeatVisual;
    public GameObject rockPrefab;
    public GameObject arrowPrefab;
    public Wolf wolfTemplate;
    public Wolf wolfTemplateAlt;
    public LadderSystem ladderSystemRef;
    public BoulderSystem boulderSystemRef;
    public TreeTopBossWolf treeTopBossRef;
    public BonusBossWolf bonusBossWolfRef;
    public BonusWolfThrower[] bonusThrowersRef;
    public GameObject fruitPrefab;
    public GameObject standaloneBalloonPrefab;
    public Animator throwerWolfAnimator;
    public Collider2D topArmorCollider;
    public Collider2D bottomArmorCollider;

    [Header("Particle Microscope References (Booth 4)")]
    public Transform microscopeMeatTransform;
    public MeatAuraEffect microscopeMeatAura;
    public Transform fxSpotA;
    public Transform fxSpotB;
    public Transform fxSpotC;
    public Material parryRingMaterial;

    [Header("Metrics from Real Scene")]
    public float stageScale = 0.40f;
    public float minLocalY = -3.3f;
    public float maxLocalY = 3.3f;
    public float moveSpeed = 2.5f;
    public float pulleyLocalY = 4.5f;
    public float gondolaLocalOffset = 0.5f;
    public float groundLocalY = -3.8f;
    public float arrowLeftBoundWorldX = -6f;
    public float arrowRightBoundWorldX = 6f;
    public float arrowBottomBoundWorldY = -5f;
    public int fixedPatternIndex = -1; // -1 = วนทั้ง 4, 0..3 = ฟิกเฉพาะ Pattern
    public string shootAnimName = "Shoot";
    public string idleAnimName = "Idle";
    public string deadAnimName = "Fall";
    public float shootSpriteTime = 0.15f;

    [Header("Week 08: All Stage Themes & Skins Gallery")]
    public ShowcaseStageThemeSlot[] themeSlots;
    public float themeSwitchInterval = 3.4f;

    [Header("Week 09: Complete Cutscenes Gallery")]
    public ShowcaseCutsceneSlot[] cutsceneSlots;
    public float cutsceneInterludeDelay = 0.65f;

    [Header("Week 10: UI, Scoring & End Screens")]
    public ShowcaseUiHudRefs uiHud;
    public ShowcaseUiScreenRefs uiScreens;
    public TMP_FontAsset uiPopupFont;
    public Material uiPopupFontMaterial;
    public Canvas worldUiCanvas;

    public bool SoundEnabled { get; private set; }
    public bool IsFocused { get; private set; }
    public string LiveStatus { get; private set; } = "กำลังทำงาน";
    public string ActiveThemeBannerText { get; private set; }
    public Color ActiveThemeBannerAccent { get; private set; } = new Color(0.84f, 0.44f, 0.16f, 1f);

    // Common runtime state
    private float direction = 1f;
    private float pauseTimer = 0f;
    private float speedMultiplier = 1f;
    private bool autoPlaying = true;
    private bool showingFallPose = false;
    private float shootResetTimer = -1f;
    private float autoBurstCooldown = 0.7f;
    private int pendingBurstShots = 2;
    private bool autoFireLoop = true;

    // Week 03 runtime state
    private float demoCycleTimer = 0.4f;
    private float groundDropCycleTimer = 0.25f;
    private bool nextArmorTargetTop = true;
    private bool meatPreparingThrow = false;
    private int particleStepIndex = 0;
    private int patternIndex = 0;
    private int simulatedTrackerRemaining = 4;
    private GameObject cachedPopFxPrefab;
    private Vector3 microscopeMeatBaseLocalPos;
    private bool hasCachedMeatBasePos = false;

    private readonly List<Arrow> trackedBoothArrows = new();
    private readonly List<GameObject> trackedTempObjects = new();
    private readonly List<Wolf> activeDemoWolves = new();
    private readonly List<WolfProjectile> trackedBoothFruits = new();
    private readonly List<BonusFruit> trackedBonusFruits = new();
    private int bonusChainIndex = 0;
    private static readonly int[] FamicomChainTable = { 100, 200, 400, 800, 1000, 2000, 4000, 8000 };
    private int scalingStageCursor = 0;
    private static readonly int[] ShowcaseScalingStages = { 1, 2, 4, 6, 8 };
    private int themeCursor = 0;
    private int cutsceneCursor = 0;
    private bool cutsceneWaitingAdvance = false;
    private float? wolfCliffLocalYOverride = null;
    private string escapeStatusOverride = null;
    private float escapeStatusTimer = 0f;

    // Week 10: UI & Scoring runtime state
    private int uiDemoPhase = 0;
    private int uiDemoSubStep = 0;
    private int demoScore = 0;
    private int demoHighScore = 20000;
    private int demoLives = GameConstants.StartingLives;
    private int demoExtraLifeIdx = 0;
    private int demoStage = 1;
    private int demoRemainingWolves = 12;
    private int demoCliffCount = 0;
    private int scoreComboChain = 0;
    private bool scoreLastWasMeat = false;
    private float scorePhaseTimer = 0f;
    private readonly List<bool> trackedWolfWasTarget = new();
    private readonly List<Vector3> trackedWolfLastPos = new();
    private readonly List<FloatingPopupEntry> activeFloatingPopups = new();

    private struct FloatingPopupEntry
    {
        public GameObject obj;
        public TextMeshProUGUI tmp;
        public RectTransform rt;
        public Vector3 startLocalPos;
        public float elapsed;
        public float duration;
        public Color baseColor;
    }

    private const string NameEntryAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789. ";
    private int nameSlotCursor = 0;
    private int nameLetterSelection = 0;
    private readonly char[] nameCharsBuffer = { 'P', 'I', 'G' };
    private readonly string[] samplePresetNames = { "PIG", "NES", "WIN", "ACE" };
    private int samplePresetIndex = 0;
    private int mainMenuSelectedOpt = 0;
    private bool mainMenuShowingBoard = false;
    private readonly List<HighScoreEntry> demoLeaderboardEntries = new();

    private void Start()
    {
        SetSoundEnabled(false);

        if (elevatorRope != null)
            elevatorRope.SetShowcaseAudioEnabled(false);

        if (arrowShooter != null)
        {
            arrowShooter.emitFireAudio = false;
            arrowShooter.SetCanShoot(true);
        }

        if (heldMeatVisual != null)
            heldMeatVisual.SetActive(false);

        if (mamaAnimator != null && !string.IsNullOrEmpty(idleAnimName))
            mamaAnimator.Play(idleAnimName, 0, 0f);

        if (mode == WeekBoothMode.MeatParabolicCombo)
        {
            SpawnMeatComboWolves();
            demoCycleTimer = 0.65f;
        }
        else if (mode == WeekBoothMode.ArrowDeflectStick)
        {
            SpawnDeflectTargetWolf(withShield: true);
            demoCycleTimer = 0.9f;
        }
        else if (mode == WeekBoothMode.BasketArmorShield)
        {
            demoCycleTimer = 0.75f;
        }
        else if (mode == WeekBoothMode.Week03ParticlesZoom)
        {
            if (microscopeMeatTransform != null)
            {
                microscopeMeatBaseLocalPos = microscopeMeatTransform.localPosition;
                hasCachedMeatBasePos = true;
            }
            demoCycleTimer = 0.35f;
            groundDropCycleTimer = 0.20f;
        }
        else if (mode == WeekBoothMode.WolfPatterns4Wave)
        {
            if (fixedPatternIndex >= 0) patternIndex = fixedPatternIndex;
            StartCoroutine(SpawnNextPatternWaveRoutine());
            demoCycleTimer = 5.4f;
        }
        else if (mode == WeekBoothMode.OddEvenParityDemo)
        {
            SpawnOddEvenParityPair();
            demoCycleTimer = 4.6f;
        }
        else if (mode == WeekBoothMode.WolfTrackerLifecycle)
        {
            StartCoroutine(SpawnLifecycleWaveRoutine());
            demoCycleTimer = 5.2f;
        }
        else if (mode == WeekBoothMode.Week04ParticlesZoom)
        {
            demoCycleTimer = 0.15f;
            groundDropCycleTimer = 0.15f;
        }
        else if (mode == WeekBoothMode.MultiHpBalloonShrink)
        {
            SpawnToughBalloonTargetWolf();
            demoCycleTimer = 1.0f;
        }
        else if (mode == WeekBoothMode.WolfThrowRockIntercept)
        {
            SpawnRockThrowerWolf();
            demoCycleTimer = 0.9f;
        }
        else if (mode == WeekBoothMode.LadderClimbHoldBite)
        {
            if (ladderSystemRef != null)
                ladderSystemRef.ConfigureForShowcaseBooth(stageContentTransform, stageScale);
            StartCoroutine(SpawnLadderWolvesWaveRoutine());
            demoCycleTimer = 10.5f;
        }
        else if (mode == WeekBoothMode.BoulderPushHoldDrop)
        {
            if (boulderSystemRef != null)
                boulderSystemRef.ConfigureForShowcaseBooth(stageScale, actorTransform, SoundEnabled, GetGroundWorldY());
            // เริ่มต้นให้มีหมาป่าอยู่บนหน้าผาแล้ว 2 ตัว เพื่อให้เห็นท่า Push / PushIdle และหินถล่มเร็วทันใจ
            SpawnBoulderPushWolf(startOffset: 0.45f);
            SpawnBoulderPushWolf(startOffset: 1.05f);
            demoCycleTimer = 0.60f;
        }
        else if (mode == WeekBoothMode.OddVsEvenBalloonTough)
        {
            SpawnOddEvenBalloonTargets();
            demoCycleTimer = 0.85f;
        }
        else if (mode == WeekBoothMode.Week05ParticlesZoom)
        {
            SpawnWeek05FxToughWolf();
            demoCycleTimer = 0.65f;
            groundDropCycleTimer = 1.15f;
        }
        else if (mode == WeekBoothMode.BossShield5Hits)
        {
            SpawnBossShieldTarget();
            demoCycleTimer = 0.70f;
        }
        else if (mode == WeekBoothMode.BossMeatBypassEscape)
        {
            TriggerBossMeatOrEscapeCycle();
            demoCycleTimer = 3.2f;
        }
        else if (mode == WeekBoothMode.TreeTopBossFruit)
        {
            if (treeTopBossRef != null)
            {
                treeTopBossRef.onShowcaseFruitSpawned = OnShowcaseFruitSpawned;
                treeTopBossRef.ConfigureForShowcaseBooth(
                    stageScale,
                    stageContentTransform,
                    interval: 2.3f,
                    fruitSpeedScale: 0.65f * stageScale,
                    destroyWorldY: GetGroundWorldY(),
                    fruitContainer: boothViewportRoot,
                    audioEnabled: SoundEnabled);
            }
            demoCycleTimer = 0.6f;
        }
        else if (mode == WeekBoothMode.LevelScalingStages)
        {
            SpawnScaledStageWave(ShowcaseScalingStages[0]);
            demoCycleTimer = 3.6f;
        }
        else if (mode == WeekBoothMode.Week06ParticlesZoom)
        {
            SpawnWeek06FxBossWolf();
            demoCycleTimer = 0.70f;
            groundDropCycleTimer = 1.0f;
        }
        else if (mode == WeekBoothMode.BonusFamicomNakamoto)
        {
            if (bonusBossWolfRef != null)
                bonusBossWolfRef.ConfigureForShowcaseBooth(stageScale, stageContentTransform);
            bonusChainIndex = 0;
            demoCycleTimer = 0.75f;
        }
        else if (mode == WeekBoothMode.BonusMeatBalloonBounce)
        {
            SpawnMeatBounceDemoPair();
            StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
            demoCycleTimer = 2.85f;
        }
        else if (mode == WeekBoothMode.BonusMeatBonusStage)
        {
            SpawnBonusMeatStagePair();
            demoCycleTimer = 0.85f;
        }
        else if (mode == WeekBoothMode.BonusFruitsThreeTypes)
        {
            SpawnThreeBonusFruitsDemo();
            demoCycleTimer = 2.6f;
        }
        else if (mode == WeekBoothMode.Week07ParticlesZoom)
        {
            SpawnWeek07BonusFruitMicro();
            SpawnWeek07MeatBounceMicro();
            demoCycleTimer = 1.8f;
            groundDropCycleTimer = 2.2f;
        }
        else if (mode == WeekBoothMode.StageThemesGallery)
        {
            themeCursor = 0;
            ActivateThemeSlot(0);
            demoCycleTimer = themeSwitchInterval;
        }
        else if (mode == WeekBoothMode.CutscenesGallery)
        {
            cutsceneCursor = 0;
            ActivateCutsceneSlot(0);
        }
        else if (mode == WeekBoothMode.UiMainMenuAttract)
        {
            InitDemoLeaderboardData();
            ApplyMainMenuShowcaseState(selectedOpt: 0, showBoard: false);
            demoCycleTimer = 1.85f;
        }
        else if (mode == WeekBoothMode.UiGameplayHudLive)
        {
            demoScore = 1200;
            demoHighScore = 20000;
            demoLives = GameConstants.StartingLives;
            demoExtraLifeIdx = 0;
            demoStage = 1;
            demoRemainingWolves = 12;
            demoCliffCount = 0;
            RefreshUiHudDisplay();
            demoCycleTimer = 1.15f;
        }
        else if (mode == WeekBoothMode.ScoreAndComboSystem)
        {
            demoScore = 28600;
            demoHighScore = 30000;
            demoLives = GameConstants.StartingLives;
            demoExtraLifeIdx = 0;
            scoreComboChain = 0;
            scoreLastWasMeat = false;
            RefreshUiHudDisplay();
            SpawnScoreDemoWolves(withMeatComboFormation: false);
            demoCycleTimer = 0.85f;
        }
        else if (mode == WeekBoothMode.UiStageClearBonus)
        {
            uiDemoPhase = 0;
            ApplyStageClearBonusPhase(0);
            demoCycleTimer = 2.1f;
        }
        else if (mode == WeekBoothMode.UiGameOverFlow)
        {
            uiDemoPhase = 0;
            ApplyGameOverPhase(0);
            demoCycleTimer = 1.3f;
        }
        else if (mode == WeekBoothMode.UiNameEntryAndBoard)
        {
            InitDemoLeaderboardData();
            StartNameEntryPhase(resetPreset: true);
        }
    }

    public void SetFocused(bool focused) => IsFocused = focused;

    public void SetSoundEnabled(bool enabled)
    {
        SoundEnabled = enabled;
        if (elevatorRope != null) elevatorRope.SetShowcaseAudioEnabled(enabled);
        if (arrowShooter != null) arrowShooter.emitFireAudio = enabled;
        if (playerControllerRef != null) playerControllerRef.emitShowcaseAudio = enabled;
        if (boulderSystemRef != null) boulderSystemRef.SetShowcaseAudioEnabled(enabled);
        if (treeTopBossRef != null) treeTopBossRef.emitShowcaseAudio = enabled;

        for (int i = 0; i < trackedBoothFruits.Count; i++)
        {
            if (trackedBoothFruits[i] != null) trackedBoothFruits[i].emitShowcaseAudio = enabled;
        }
        for (int i = 0; i < trackedBonusFruits.Count; i++)
        {
            if (trackedBonusFruits[i] != null) trackedBonusFruits[i].emitShowcaseAudio = enabled;
        }

        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            if (activeDemoWolves[i] != null)
                activeDemoWolves[i].SetShowcaseAudioEnabled(enabled);
        }

        if (mode == WeekBoothMode.StageThemesGallery && AudioManager.Instance != null)
        {
            if (enabled && themeSlots != null && themeCursor >= 0 && themeCursor < themeSlots.Length && themeSlots[themeCursor] != null)
                AudioManager.Instance.PlayShowcaseSeasonPreviewBgm(themeSlots[themeCursor].audioThemeIndex);
            else if (!enabled)
                AudioManager.Instance.StopAllAudioForShowcase();
        }
        else if (mode == WeekBoothMode.CutscenesGallery)
        {
            if (cutsceneSlots != null)
            {
                for (int i = 0; i < cutsceneSlots.Length; i++)
                {
                    if (cutsceneSlots[i] != null && cutsceneSlots[i].cutsceneController != null)
                        cutsceneSlots[i].cutsceneController.emitShowcaseAudio = (i == cutsceneCursor && enabled);
                }
            }
            if (!enabled && AudioManager.Instance != null)
            {
                AudioManager.Instance.StopAllAudioForShowcase();
            }
        }
    }

    public void ToggleAutoPlay()
    {
        if (mode == WeekBoothMode.MamaArrowPool ||
            mode == WeekBoothMode.MeatParabolicCombo ||
            mode == WeekBoothMode.BasketArmorShield ||
            mode == WeekBoothMode.ArrowDeflectStick ||
            mode == WeekBoothMode.Week03ParticlesZoom ||
            mode == WeekBoothMode.WolfPatterns4Wave ||
            mode == WeekBoothMode.OddEvenParityDemo ||
            mode == WeekBoothMode.WolfTrackerLifecycle ||
            mode == WeekBoothMode.Week04ParticlesZoom ||
            mode == WeekBoothMode.MultiHpBalloonShrink ||
            mode == WeekBoothMode.WolfThrowRockIntercept ||
            mode == WeekBoothMode.LadderClimbHoldBite ||
            mode == WeekBoothMode.BoulderPushHoldDrop ||
            mode == WeekBoothMode.OddVsEvenBalloonTough ||
            mode == WeekBoothMode.Week05ParticlesZoom ||
            mode == WeekBoothMode.BossShield5Hits ||
            mode == WeekBoothMode.BossMeatBypassEscape ||
            mode == WeekBoothMode.TreeTopBossFruit ||
            mode == WeekBoothMode.LevelScalingStages ||
            mode == WeekBoothMode.Week06ParticlesZoom ||
            mode == WeekBoothMode.BonusFamicomNakamoto ||
            mode == WeekBoothMode.BonusMeatBalloonBounce ||
            mode == WeekBoothMode.BonusMeatBonusStage ||
            mode == WeekBoothMode.BonusFruitsThreeTypes ||
            mode == WeekBoothMode.Week07ParticlesZoom ||
            mode == WeekBoothMode.StageThemesGallery ||
            mode == WeekBoothMode.CutscenesGallery ||
            mode == WeekBoothMode.UiMainMenuAttract ||
            mode == WeekBoothMode.UiGameplayHudLive ||
            mode == WeekBoothMode.ScoreAndComboSystem ||
            mode == WeekBoothMode.UiStageClearBonus ||
            mode == WeekBoothMode.UiGameOverFlow ||
            mode == WeekBoothMode.UiNameEntryAndBoard)
        {
            autoFireLoop = !autoFireLoop;
            return;
        }

        autoPlaying = !autoPlaying;
        if (showingFallPose && autoPlaying)
            SetFallPreview(false);
    }

    public void TriggerPrimaryAction()
    {
        switch (mode)
        {
            case WeekBoothMode.MamaElevator:
                SetFallPreview(!showingFallPose);
                break;

            case WeekBoothMode.PigletRopePulley:
                speedMultiplier = Mathf.Approximately(speedMultiplier, 1f) ? 2f : 1f;
                break;

            case WeekBoothMode.MamaArrowPool:
                pendingBurstShots = 2;
                autoBurstCooldown = 0f;
                TryShootDemoArrow(float.NaN);
                break;

            case WeekBoothMode.MeatParabolicCombo:
                LaunchMeatThrowImmediate();
                break;

            case WeekBoothMode.BasketArmorShield:
                LaunchShieldRockImmediate();
                break;

            case WeekBoothMode.ArrowDeflectStick:
                FireDeflectArrowCycle(toggleType: true);
                break;

            case WeekBoothMode.Week03ParticlesZoom:
                TriggerAllMicroscopeParticles();
                break;

            case WeekBoothMode.WolfPatterns4Wave:
                if (fixedPatternIndex < 0)
                    patternIndex = (patternIndex + 1) % 4;
                StopAllCoroutines();
                StartCoroutine(SpawnNextPatternWaveRoutine(advanceIndex: false));
                demoCycleTimer = 5.4f;
                break;

            case WeekBoothMode.OddEvenParityDemo:
                SpawnOddEvenParityPair();
                demoCycleTimer = 4.6f;
                break;

            case WeekBoothMode.WolfTrackerLifecycle:
                PopAllFloatingWolvesForLifecycle();
                break;

            case WeekBoothMode.Week04ParticlesZoom:
                SpawnWeek04BlowBalloonMicro();
                SpawnWeek04GroundImpactMicro();
                demoCycleTimer = 3.1f;
                groundDropCycleTimer = 2.0f;
                break;

            case WeekBoothMode.MultiHpBalloonShrink:
                TryShootDemoArrow(float.NaN);
                break;

            case WeekBoothMode.WolfThrowRockIntercept:
                TriggerRockThrowVsArrowEvent();
                break;

            case WeekBoothMode.LadderClimbHoldBite:
                StopAllCoroutines();
                if (ladderSystemRef != null) ladderSystemRef.ResetLadder();
                StartCoroutine(SpawnLadderWolvesWaveRoutine());
                demoCycleTimer = 10.5f;
                break;

            case WeekBoothMode.BoulderPushHoldDrop:
                SpawnBoulderPushWolf();
                break;

            case WeekBoothMode.OddVsEvenBalloonTough:
                TryShootDemoArrow(float.NaN);
                break;

            case WeekBoothMode.Week05ParticlesZoom:
                SpawnWeek05MidAirRockBreakMicro();
                TryShootDemoArrow(float.NaN);
                break;

            case WeekBoothMode.BossShield5Hits:
                TryShootDemoArrow(float.NaN);
                break;

            case WeekBoothMode.BossMeatBypassEscape:
                TriggerBossMeatOrEscapeCycle();
                demoCycleTimer = 3.2f;
                break;

            case WeekBoothMode.TreeTopBossFruit:
                if (treeTopBossRef != null) treeTopBossRef.ForceThrowFruitNow();
                break;

            case WeekBoothMode.LevelScalingStages:
                scalingStageCursor = (scalingStageCursor + 1) % ShowcaseScalingStages.Length;
                SpawnScaledStageWave(ShowcaseScalingStages[scalingStageCursor]);
                demoCycleTimer = 3.6f;
                break;

            case WeekBoothMode.Week06ParticlesZoom:
                SpawnWeek06GlowFruitMicro();
                TryShootDemoArrow(float.NaN);
                break;

            case WeekBoothMode.BonusFamicomNakamoto:
                TriggerFamicomBossDropFruit();
                break;

            case WeekBoothMode.BonusMeatBalloonBounce:
                SpawnMeatBounceDemoPair();
                StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
                break;

            case WeekBoothMode.BonusMeatBonusStage:
                SpawnBonusMeatStagePair();
                StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
                break;

            case WeekBoothMode.BonusFruitsThreeTypes:
                SpawnThreeBonusFruitsDemo();
                break;

            case WeekBoothMode.Week07ParticlesZoom:
                SpawnWeek07BonusFruitMicro();
                SpawnWeek07MeatBounceMicro();
                break;

            case WeekBoothMode.StageThemesGallery:
                AdvanceThemeSlot(1);
                break;

            case WeekBoothMode.CutscenesGallery:
                AdvanceCutsceneSlot(1);
                break;

            case WeekBoothMode.UiMainMenuAttract:
                if (mainMenuShowingBoard) ApplyMainMenuShowcaseState(0, false);
                else if (mainMenuSelectedOpt == 0) ApplyMainMenuShowcaseState(1, false);
                else ApplyMainMenuShowcaseState(0, true);
                demoCycleTimer = 2.2f;
                break;

            case WeekBoothMode.UiGameplayHudLive:
                TriggerHudExtraLifeOrStageToggle();
                break;

            case WeekBoothMode.ScoreAndComboSystem:
                TriggerScoreComboWave();
                break;

            case WeekBoothMode.UiStageClearBonus:
                uiDemoPhase = (uiDemoPhase + 1) % 4;
                ApplyStageClearBonusPhase(uiDemoPhase);
                demoCycleTimer = 2.3f;
                break;

            case WeekBoothMode.UiGameOverFlow:
                uiDemoPhase = (uiDemoPhase + 1) % 3;
                ApplyGameOverPhase(uiDemoPhase);
                demoCycleTimer = 1.8f;
                break;

            case WeekBoothMode.UiNameEntryAndBoard:
                if (uiDemoPhase == 0) ConfirmNameEntrySlotManual();
                else StartNameEntryPhase(resetPreset: true);
                break;
        }
    }

    public string GetPlayPauseButtonLabel()
    {
        switch (mode)
        {
            case WeekBoothMode.MamaArrowPool: return autoFireLoop ? "Auto ยิง: เปิด" : "Auto ยิง: ปิด";
            case WeekBoothMode.MeatParabolicCombo: return autoFireLoop ? "Auto ปา: เปิด" : "Auto ปา: ปิด";
            case WeekBoothMode.BasketArmorShield: return autoFireLoop ? "Auto หิน: เปิด" : "Auto หิน: ปิด";
            case WeekBoothMode.ArrowDeflectStick: return autoFireLoop ? "Auto ยิง: เปิด" : "Auto ยิง: ปิด";
            case WeekBoothMode.Week03ParticlesZoom: return autoFireLoop ? "วน Effect: เปิด" : "วน Effect: ปิด";
            case WeekBoothMode.WolfPatterns4Wave: return autoFireLoop ? "Auto แพตเทิร์น: เปิด" : "Auto แพตเทิร์น: ปิด";
            case WeekBoothMode.OddEvenParityDemo: return autoFireLoop ? "Auto เทียบ: เปิด" : "Auto เทียบ: ปิด";
            case WeekBoothMode.WolfTrackerLifecycle: return autoFireLoop ? "Auto Loop: เปิด" : "Auto Loop: ปิด";
            case WeekBoothMode.Week04ParticlesZoom: return autoFireLoop ? "วน Effect: เปิด" : "วน Effect: ปิด";
            case WeekBoothMode.MultiHpBalloonShrink: return autoFireLoop ? "Auto ยิง: เปิด" : "Auto ยิง: ปิด";
            case WeekBoothMode.WolfThrowRockIntercept: return autoFireLoop ? "Auto ปาหิน: เปิด" : "Auto ปาหิน: ปิด";
            case WeekBoothMode.LadderClimbHoldBite: return autoFireLoop ? "Auto ปีน: เปิด" : "Auto ปีน: ปิด";
            case WeekBoothMode.BoulderPushHoldDrop: return autoFireLoop ? "Auto ดันหิน: เปิด" : "Auto ดันหิน: ปิด";
            case WeekBoothMode.OddVsEvenBalloonTough: return autoFireLoop ? "Auto ยิงเทียบ: เปิด" : "Auto ยิงเทียบ: ปิด";
            case WeekBoothMode.Week05ParticlesZoom: return autoFireLoop ? "วน FX: เปิด" : "วน FX: ปิด";
            case WeekBoothMode.BossShield5Hits: return autoFireLoop ? "Auto ยิงบอส: เปิด" : "Auto ยิงบอส: ปิด";
            case WeekBoothMode.BossMeatBypassEscape: return autoFireLoop ? "Auto สลับรอบ: เปิด" : "Auto สลับรอบ: ปิด";
            case WeekBoothMode.TreeTopBossFruit: return autoFireLoop ? "Auto สอยผลไม้: เปิด" : "Auto สอยผลไม้: ปิด";
            case WeekBoothMode.LevelScalingStages: return autoFireLoop ? "Auto สเกล: เปิด" : "Auto สเกล: ปิด";
            case WeekBoothMode.Week06ParticlesZoom: return autoFireLoop ? "วน FX: เปิด" : "วน FX: ปิด";
            case WeekBoothMode.BonusFamicomNakamoto: return autoFireLoop ? "Auto Chain: เปิด" : "Auto Chain: ปิด";
            case WeekBoothMode.BonusMeatBalloonBounce: return autoFireLoop ? "Auto เด้ง: เปิด" : "Auto เด้ง: ปิด";
            case WeekBoothMode.BonusMeatBonusStage: return autoFireLoop ? "Auto เนื้อ: เปิด" : "Auto เนื้อ: ปิด";
            case WeekBoothMode.BonusFruitsThreeTypes: return autoFireLoop ? "วน 3 ผลไม้: เปิด" : "วน 3 ผลไม้: ปิด";
            case WeekBoothMode.Week07ParticlesZoom: return autoFireLoop ? "วน FX: เปิด" : "วน FX: ปิด";
            case WeekBoothMode.StageThemesGallery: return autoFireLoop ? "Auto สลับ: เปิด" : "Auto สลับ: ปิด";
            case WeekBoothMode.CutscenesGallery: return autoFireLoop ? "Auto คัทซีน: เปิด" : "Auto คัทซีน: ปิด";
            case WeekBoothMode.UiMainMenuAttract:
            case WeekBoothMode.UiGameplayHudLive:
            case WeekBoothMode.ScoreAndComboSystem:
            case WeekBoothMode.UiStageClearBonus:
            case WeekBoothMode.UiGameOverFlow:
            case WeekBoothMode.UiNameEntryAndBoard:
                return autoFireLoop ? "Auto เล่น: เปิด" : "Auto เล่น: ปิด";
            default: return autoPlaying ? "พักหยุด (Idle)" : "ขยับ Auto";
        }
    }

    public string GetSecondaryButtonLabel()
    {
        switch (mode)
        {
            case WeekBoothMode.MamaElevator: return showingFallPose ? "กลับ Idle" : "เทสท่าตก (Fall)";
            case WeekBoothMode.PigletRopePulley: return Mathf.Approximately(speedMultiplier, 1f) ? "เร่งรอก x2" : "สปีด x1";
            case WeekBoothMode.MamaArrowPool: return "ยิง 1 ชุด (2 ดอก)";
            case WeekBoothMode.MeatParabolicCombo: return "ปาเนื้อทันที";
            case WeekBoothMode.BasketArmorShield: return "ปาหินใส่เกราะ";
            case WeekBoothMode.ArrowDeflectStick: return "ยิงโชว์งับ+ปักพื้น";
            case WeekBoothMode.Week03ParticlesZoom: return "ปล่อยทุก FX";
            case WeekBoothMode.WolfPatterns4Wave: return fixedPatternIndex >= 0 ? "ปล่อย Wave ซ้ำ" : "สลับ Pattern ถัดไป";
            case WeekBoothMode.OddEvenParityDemo: return "เล่นคู่เทียบใหม่";
            case WeekBoothMode.WolfTrackerLifecycle: return "แตกโพล๊ะ! ร่วงพื้น";
            case WeekBoothMode.Week04ParticlesZoom: return "รีเซ็ตท่า & ฝุ่น";
            case WeekBoothMode.MultiHpBalloonShrink: return "ยิงตอดลูกโป่ง";
            case WeekBoothMode.WolfThrowRockIntercept: return "ปาหิน / ยิงสกัด";
            case WeekBoothMode.LadderClimbHoldBite: return "เริ่มปีนบันไดใหม่";
            case WeekBoothMode.BoulderPushHoldDrop: return "เรียกหมาเพิ่ม +1";
            case WeekBoothMode.OddVsEvenBalloonTough: return "ยิงเทียบ HP";
            case WeekBoothMode.Week05ParticlesZoom: return "ปล่อย FX ระยะใกล้";
            case WeekBoothMode.BossShield5Hits: return "ยิงเจาะโล่บอส";
            case WeekBoothMode.BossMeatBypassEscape: return "สลับ ปาเนื้อ / หลุดผา";
            case WeekBoothMode.TreeTopBossFruit: return "ปล่อยผลไม้ทันที";
            case WeekBoothMode.LevelScalingStages: return "สเกล Stage ถัดไป";
            case WeekBoothMode.Week06ParticlesZoom: return "ปล่อย FX บอส+ผลไม้";
            case WeekBoothMode.BonusFamicomNakamoto: return "ปล่อยผลไม้ Chain";
            case WeekBoothMode.BonusMeatBalloonBounce: return "ปาเนื้อเด้งลูกโป่ง";
            case WeekBoothMode.BonusMeatBonusStage: return "ปาเนื้อโบนัส Spring";
            case WeekBoothMode.BonusFruitsThreeTypes: return "โชว์ 3 ผลไม้อีกครั้ง";
            case WeekBoothMode.Week07ParticlesZoom: return "ปล่อย Bonus FX";
            case WeekBoothMode.StageThemesGallery: return "สลับด่านถัดไป [Space]";
            case WeekBoothMode.CutscenesGallery: return "คัทซีนถัดไป [Space]";
            case WeekBoothMode.UiMainMenuAttract: return "สลับ 1P / Top 5";
            case WeekBoothMode.UiGameplayHudLive: return "สลับด่าน & +1-Up";
            case WeekBoothMode.ScoreAndComboSystem: return "ปาเนื้อคอมโบ!";
            case WeekBoothMode.UiStageClearBonus: return "สลับหน้า Clear/Bonus";
            case WeekBoothMode.UiGameOverFlow: return "เทส GameOver รอบใหม่";
            case WeekBoothMode.UiNameEntryAndBoard: return uiDemoPhase == 0 ? "ยืนยันตัวอักษร [Space]" : "เริ่มกรอกชื่อใหม่";
            default: return "ทดสอบ";
        }
    }

    private void SetFallPreview(bool fall)
    {
        showingFallPose = fall;
        if (mamaAnimator == null) return;

        if (fall)
        {
            if (!string.IsNullOrEmpty(deadAnimName))
                mamaAnimator.Play(deadAnimName, 0, 0f);
            if (SoundEnabled)
                AudioManager.Instance?.PlayPlayerFall();
        }
        else if (!string.IsNullOrEmpty(idleAnimName))
        {
            mamaAnimator.Play(idleAnimName, 0, 0f);
        }
    }

    private void Update()
    {
        switch (mode)
        {
            case WeekBoothMode.MamaElevator:
                if (actorTransform != null) UpdateMamaElevatorBooth();
                break;
            case WeekBoothMode.PigletRopePulley:
                if (actorTransform != null) UpdatePigletRopeBooth();
                break;
            case WeekBoothMode.MamaArrowPool:
                if (actorTransform != null) UpdateArrowPoolBooth();
                break;
            case WeekBoothMode.MeatParabolicCombo:
                if (actorTransform != null) UpdateMeatParabolicBooth();
                break;
            case WeekBoothMode.BasketArmorShield:
                if (actorTransform != null) UpdateBasketArmorBooth();
                break;
            case WeekBoothMode.ArrowDeflectStick:
                if (actorTransform != null) UpdateArrowDeflectBooth();
                break;
            case WeekBoothMode.Week03ParticlesZoom:
                UpdateParticlesZoomBooth();
                break;
            case WeekBoothMode.WolfPatterns4Wave:
                UpdateWolfPatternsBooth();
                break;
            case WeekBoothMode.OddEvenParityDemo:
                UpdateOddEvenParityBooth();
                break;
            case WeekBoothMode.WolfTrackerLifecycle:
                UpdateWolfTrackerLifecycleBooth();
                break;
            case WeekBoothMode.Week04ParticlesZoom:
                UpdateWeek04ParticlesZoomBooth();
                break;
            case WeekBoothMode.MultiHpBalloonShrink:
                UpdateMultiHpBalloonBooth();
                break;
            case WeekBoothMode.WolfThrowRockIntercept:
                UpdateWolfThrowRockBooth();
                break;
            case WeekBoothMode.LadderClimbHoldBite:
                UpdateLadderClimbBooth();
                break;
            case WeekBoothMode.BoulderPushHoldDrop:
                UpdateBoulderPushBooth();
                break;
            case WeekBoothMode.OddVsEvenBalloonTough:
                UpdateOddVsEvenBalloonToughBooth();
                break;
            case WeekBoothMode.Week05ParticlesZoom:
                UpdateWeek05ParticlesZoomBooth();
                break;
            case WeekBoothMode.BossShield5Hits:
                UpdateBossShield5HitsBooth();
                break;
            case WeekBoothMode.BossMeatBypassEscape:
                UpdateBossMeatBypassEscapeBooth();
                break;
            case WeekBoothMode.TreeTopBossFruit:
                UpdateTreeTopBossFruitBooth();
                break;
            case WeekBoothMode.LevelScalingStages:
                UpdateLevelScalingStagesBooth();
                break;
            case WeekBoothMode.Week06ParticlesZoom:
                UpdateWeek06ParticlesZoomBooth();
                break;
            case WeekBoothMode.BonusFamicomNakamoto:
                UpdateBonusFamicomNakamotoBooth();
                break;
            case WeekBoothMode.BonusMeatBalloonBounce:
                UpdateBonusMeatBalloonBounceBooth();
                break;
            case WeekBoothMode.BonusMeatBonusStage:
                UpdateBonusMeatBonusStageBooth();
                break;
            case WeekBoothMode.BonusFruitsThreeTypes:
                UpdateBonusFruitsThreeTypesBooth();
                break;
            case WeekBoothMode.Week07ParticlesZoom:
                UpdateWeek07ParticlesZoomBooth();
                break;
            case WeekBoothMode.StageThemesGallery:
                UpdateStageThemesGalleryBooth();
                break;
            case WeekBoothMode.CutscenesGallery:
                UpdateCutscenesGalleryBooth();
                break;
            case WeekBoothMode.UiMainMenuAttract:
                UpdateUiMainMenuAttractBooth();
                break;
            case WeekBoothMode.UiGameplayHudLive:
                UpdateUiGameplayHudLiveBooth();
                break;
            case WeekBoothMode.ScoreAndComboSystem:
                UpdateScoreAndComboSystemBooth();
                break;
            case WeekBoothMode.UiStageClearBonus:
                UpdateUiStageClearBonusBooth();
                break;
            case WeekBoothMode.UiGameOverFlow:
                UpdateUiGameOverFlowBooth();
                break;
            case WeekBoothMode.UiNameEntryAndBoard:
                UpdateUiNameEntryAndBoardBooth();
                break;
        }
    }

    private void LateUpdate()
    {
        if (simpleVerticalRope != null && actorTransform != null &&
            (mode == WeekBoothMode.MamaElevator || mode == WeekBoothMode.MeatParabolicCombo ||
             mode == WeekBoothMode.BasketArmorShield || mode == WeekBoothMode.ArrowDeflectStick ||
             mode == WeekBoothMode.MultiHpBalloonShrink || mode == WeekBoothMode.WolfThrowRockIntercept ||
             mode == WeekBoothMode.LadderClimbHoldBite || mode == WeekBoothMode.BoulderPushHoldDrop ||
             mode == WeekBoothMode.OddVsEvenBalloonTough ||
             mode == WeekBoothMode.BossShield5Hits || mode == WeekBoothMode.BossMeatBypassEscape ||
             mode == WeekBoothMode.TreeTopBossFruit || mode == WeekBoothMode.LevelScalingStages ||
             mode == WeekBoothMode.BonusFamicomNakamoto || mode == WeekBoothMode.BonusMeatBalloonBounce ||
             mode == WeekBoothMode.BonusMeatBonusStage || mode == WeekBoothMode.BonusFruitsThreeTypes ||
             mode == WeekBoothMode.ScoreAndComboSystem || mode == WeekBoothMode.UiGameOverFlow))
        {
            float topWorldY = actorTransform.parent != null
                ? actorTransform.parent.TransformPoint(new Vector3(0f, pulleyLocalY, 0f)).y
                : actorTransform.position.y + 3f;
            Vector3 topPt = new Vector3(actorTransform.position.x, topWorldY, 0f);
            Vector3 bottomPt = new Vector3(actorTransform.position.x, actorTransform.position.y + gondolaLocalOffset * stageScale, 0f);

            if (simpleVerticalRope.positionCount != 2)
                simpleVerticalRope.positionCount = 2;
            simpleVerticalRope.SetPosition(0, topPt);
            simpleVerticalRope.SetPosition(1, bottomPt);
        }
    }

    // =========================================================================
    // WEEK 02 BOOTHS
    // =========================================================================
    private void UpdateMamaElevatorBooth()
    {
        float inputY = Input.GetAxisRaw("Vertical");
        if (IsFocused && Mathf.Abs(inputY) > 0.05f)
        {
            if (showingFallPose) SetFallPreview(false);
            MoveActorLocalY(inputY * moveSpeed * Time.deltaTime, minLocalY, maxLocalY);
            LiveStatus = $"บังคับมือ (Y={actorTransform.localPosition.y:F1})";
            return;
        }

        if (showingFallPose)
        {
            LiveStatus = "Animation: Fall + sePlayerFall";
            return;
        }

        if (!autoPlaying)
        {
            LiveStatus = $"หยุดพัก Idle (Y={actorTransform.localPosition.y:F1})";
            return;
        }

        StepPingPongElevator(minLocalY * 0.86f, maxLocalY * 0.86f, moveSpeed * 0.82f, 0.45f);
        LiveStatus = pauseTimer > 0f
            ? $"หยุดหัว/ท้าย (Y={actorTransform.localPosition.y:F1})"
            : (direction > 0f ? $"เลื่อนขึ้น ↑ (Y={actorTransform.localPosition.y:F1})" : $"เลื่อนลง ↓ (Y={actorTransform.localPosition.y:F1})");
    }

    private void UpdatePigletRopeBooth()
    {
        if (!autoPlaying)
        {
            LiveStatus = "สถานะ: หยุด (Piglet_Idle)";
            return;
        }

        StepPingPongElevator(minLocalY * 0.85f, maxLocalY * 0.85f, moveSpeed * speedMultiplier, 0.85f);
        LiveStatus = pauseTimer > 0f
            ? "สถานะ: พักดึง (Piglet_Idle)"
            : $"กำลังดึงรอก x{speedMultiplier:0} (UV + Dust)";
    }

    private void UpdateArrowPoolBooth()
    {
        TickShootAnimReset();

        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
            TryShootDemoArrow(float.NaN);

        float verticalInput = IsFocused ? Input.GetAxisRaw("Vertical") : 0f;
        if (Mathf.Abs(verticalInput) > 0.05f)
            MoveActorLocalY(verticalInput * moveSpeed * Time.deltaTime, minLocalY * 0.72f, maxLocalY * 0.72f);
        else
            StepPingPongElevator(minLocalY * 0.60f, maxLocalY * 0.60f, moveSpeed * 0.45f, 0.25f);

        if (autoFireLoop && arrowShooter != null)
        {
            autoBurstCooldown -= Time.deltaTime;
            if (autoBurstCooldown <= 0f)
            {
                if (TryShootDemoArrow(float.NaN))
                {
                    pendingBurstShots--;
                    autoBurstCooldown = pendingBurstShots > 0 ? 0.20f : 1.45f;
                    if (pendingBurstShots <= 0) pendingBurstShots = 2;
                }
                else
                {
                    autoBurstCooldown = 0.15f;
                }
            }
        }

        int activeCount = arrowShooter != null && arrowShooter.ActiveArrows != null ? arrowShooter.ActiveArrows.Count : 0;
        LiveStatus = $"ธนูในช่อง: {activeCount} / {GameConstants.MaxArrowsOnScreen} (Pool 4)";
    }

    // =========================================================================
    // WEEK 03 BOOTH 1 : MEAT WEAPON PARABOLIC & SOFT HOMING COMBO
    // =========================================================================
    private void UpdateMeatParabolicBooth()
    {
        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            LaunchMeatThrowImmediate();
            return;
        }

        if (!autoFireLoop)
        {
            LiveStatus = "พัก (กดปาเนื้อทันที / เปิด Auto)";
            return;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            if (!meatPreparingThrow)
            {
                meatPreparingThrow = true;
                EnsureTwoComboWolvesAlive();
                if (heldMeatVisual != null) heldMeatVisual.SetActive(true);
                if (SoundEnabled) AudioManager.Instance?.PlayMeatPickup();
                demoCycleTimer = 0.55f;
                LiveStatus = "ถือเนื้อ (HoldingMeat)";
            }
            else
            {
                meatPreparingThrow = false;
                LaunchMeatThrowImmediate();
                demoCycleTimer = 2.70f;
            }
        }
        else if (!meatPreparingThrow)
        {
            LiveStatus = "วิถี 2-Phase + Soft Homing";
        }
    }

    private void LaunchMeatThrowImmediate()
    {
        if (heldMeatVisual != null) heldMeatVisual.SetActive(false);
        EnsureTwoComboWolvesAlive();

        if (meatPrefab == null) return;

        Vector3 spawnPos = meatSpawnPoint != null ? meatSpawnPoint.position : actorTransform.position;
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject meatObj = Instantiate(meatPrefab, spawnPos, Quaternion.identity, parentTarget);
        if (!meatObj.activeSelf) meatObj.SetActive(true);

        var mw = meatObj.GetComponent<MeatWeapon>();
        if (mw != null)
        {
            mw.ConfigureForShowcaseBooth(stageScale, GetGroundWorldY(), arrowLeftBoundWorldX, arrowBottomBoundWorldY, SoundEnabled);
        }
        RegisterTempObject(meatObj);

        if (SoundEnabled) AudioManager.Instance?.PlayMeatThrow();
        LiveStatus = "ปาเนื้อคอมโบ (Parabolic)";
    }

    private void SpawnMeatComboWolves()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;

        float baseX = actorTransform.localPosition.x;
        float baseY = actorTransform.localPosition.y;
        SpawnWolfAtLocal(new Vector3(baseX - 2.65f, baseY - 0.85f, 0f), withShield: false);
        SpawnWolfAtLocal(new Vector3(baseX - 4.75f, baseY - 2.45f, 0f), withShield: false);
    }

    private void EnsureTwoComboWolvesAlive()
    {
        ClearDeadOrNullWolves(clearAll: false);
        int floatingCount = 0;
        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            if (activeDemoWolves[i] != null && activeDemoWolves[i].IsActiveTarget)
                floatingCount++;
        }

        if (floatingCount == 0)
            SpawnMeatComboWolves();
    }

    // =========================================================================
    // WEEK 03 BOOTH 2 : BASKET ARMOR SHIELD (TOP / BOTTOM ARMOR)
    // =========================================================================
    private void UpdateBasketArmorBooth()
    {
        StepPingPongElevator(-0.55f, +0.65f, moveSpeed * 0.35f, 0.25f);

        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
            LaunchShieldRockImmediate();

        if (!autoFireLoop)
        {
            LiveStatus = "พัก (กดปาหินเพื่อเทสเกราะ)";
            return;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            LaunchShieldRockImmediate();
            demoCycleTimer = 1.60f;
        }
    }

    private void LaunchShieldRockImmediate()
    {
        if (rockPrefab == null) return;

        Collider2D targetCol = nextArmorTargetTop ? topArmorCollider : bottomArmorCollider;
        if (targetCol == null) targetCol = topArmorCollider ?? bottomArmorCollider;
        bool aimedTop = targetCol == topArmorCollider;
        nextArmorTargetTop = !nextArmorTargetTop;

        Vector3 aimWorld = targetCol != null
            ? targetCol.bounds.center
            : actorTransform.position + new Vector3(0f, aimedTop ? 0.55f * stageScale : -0.55f * stageScale, 0f);

        Vector3 originWorld = throwerWolfAnimator != null
            ? throwerWolfAnimator.transform.position + new Vector3(0.18f, 0.05f, 0f)
            : new Vector3(aimWorld.x - 2.25f, aimWorld.y + (aimedTop ? 0.65f : 0.15f), 0f);

        if (throwerWolfAnimator != null)
            throwerWolfAnimator.Play("ThrowRock", 0, 0f);

        const float travelT = 0.55f;
        float scaledGravity = 2.6f * stageScale;
        float vx = (aimWorld.x - originWorld.x) / travelT;
        float vy = (aimWorld.y - originWorld.y + 0.5f * scaledGravity * travelT * travelT) / travelT;

        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject rockObj = Instantiate(rockPrefab, originWorld, Quaternion.identity, parentTarget);
        if (!rockObj.activeSelf) rockObj.SetActive(true);

        var proj = rockObj.GetComponent<WolfProjectile>();
        if (proj != null)
        {
            proj.ConfigureForShowcaseBooth(new Vector2(vx, vy), stageScale, scaledGravity, arrowBottomBoundWorldY, SoundEnabled, GetGroundWorldY());
        }
        RegisterTempObject(rockObj);

        if (SoundEnabled) AudioManager.Instance?.PlayRockThrow();
        LiveStatus = aimedTop ? "ปาใส่ TopArmor (บน)" : "ปาใส่ BottomArmor (ล่าง)";
    }

    // =========================================================================
    // WEEK 03 BOOTH 3 : ARROW DEFLECT & STICK INTO GROUND
    // =========================================================================
    private void UpdateArrowDeflectBooth()
    {
        TickShootAnimReset();

        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
            FireDeflectArrowCycle(toggleType: true);

        if (!autoFireLoop)
        {
            LiveStatus = "พัก (กดยิงเพื่อดูธนูโดนปัด)";
            return;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            FireDeflectArrowCycle(toggleType: true);
            demoCycleTimer = 2.45f;
        }
    }

    private void FireDeflectArrowCycle(bool toggleType)
    {
        SpawnDeflectTargetWolf(withShield: false);
        TryShootDemoArrow(GetGroundWorldY());
        LiveStatus = "BiteArrow → ปักพื้น (GroundDust)";
    }

    private void SpawnDeflectTargetWolf(bool withShield)
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;

        float baseX = actorTransform.localPosition.x;
        float baseY = actorTransform.localPosition.y;
        SpawnWolfAtLocal(new Vector3(baseX - 3.65f, baseY - 0.15f, 0f), withShield: withShield);
    }

    // =========================================================================
    // WEEK 03 BOOTH 4 : PARTICLE FX + REAL ACTORS ZOOM CLOSE-UP
    // =========================================================================
    private void UpdateParticlesZoomBooth()
    {
        if (microscopeMeatTransform != null && hasCachedMeatBasePos)
        {
            float t = Time.time * 2.4f;
            microscopeMeatTransform.localPosition = microscopeMeatBaseLocalPos + new Vector3(Mathf.Sin(t) * 0.22f, Mathf.Sin(t * 2f) * 0.12f, 0f);
        }

        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            TriggerAllMicroscopeParticles();
            return;
        }

        if (!autoFireLoop) return;

        groundDropCycleTimer -= Time.deltaTime;
        if (groundDropCycleTimer <= 0f)
        {
            SpawnCloseUpFallingArrowToGroundDust();
            groundDropCycleTimer = 2.05f;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            PlayMicroscopeActorEvent(particleStepIndex);
            particleStepIndex = (particleStepIndex + 1) % 2;
            demoCycleTimer = 1.75f;
        }
    }

    private void PlayMicroscopeActorEvent(int step)
    {
        microscopeMeatAura?.OnBounce();

        switch (step)
        {
            case 0:
                // หินพุ่งกระทบเกราะบนกระเช้าจริง -> RockHitBasket FX ชัดๆ
                ClearDeadOrNullWolves(clearAll: true);
                if (topArmorCollider != null && rockPrefab != null)
                {
                    Vector3 aim = topArmorCollider.bounds.center;
                    Vector3 origin = aim + new Vector3(-0.75f, 0.38f, 0f);
                    SpawnAimedShowcaseRock(origin, aim, 0.28f);
                }
                LiveStatus = "Basket + Rock → RockHitBasket";
                break;

            case 1:
                // หมาป่างับลูกธนูจริง -> BiteArrow + WolfBiteArrowFX
                FireCloseUpWolfReaction(withShield: false);
                LiveStatus = "Wolf Bite → WolfBiteArrowFX";
                break;
        }
    }

    private void FireCloseUpWolfReaction(bool withShield)
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null || arrowPrefab == null) return;

        Vector3 wolfWorld = fxSpotC != null ? fxSpotC.position : transform.position + new Vector3(-0.15f, 0.45f, 0f);
        Vector3 wolfLocal = stageContentTransform.InverseTransformPoint(wolfWorld);
        SpawnWolfAtLocal(wolfLocal, withShield);

        Vector3 arrowSpawn = wolfWorld + new Vector3(0.85f, 0.12f * stageScale, 0f);
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject aObj = Instantiate(arrowPrefab, arrowSpawn, Quaternion.identity, parentTarget);
        Arrow arrow = aObj.GetComponent<Arrow>();
        if (arrow != null)
        {
            arrow.Initialize(-1f, null, null);
            arrow.ConfigureForShowcaseBooth(stageScale * 0.90f, arrowLeftBoundWorldX, arrowRightBoundWorldX, GetGroundWorldY(), SoundEnabled);
        }
        RegisterTempObject(aObj);
    }

    private void SpawnCloseUpFallingArrowToGroundDust()
    {
        if (arrowPrefab == null) return;
        float gWorldY = GetGroundWorldY();
        Vector3 dropStart = fxSpotB != null
            ? new Vector3(fxSpotB.position.x, gWorldY + 0.72f, 0f)
            : transform.position + new Vector3(-0.55f, -0.35f, 0f);

        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject aObj = Instantiate(arrowPrefab, dropStart, Quaternion.identity, parentTarget);
        Arrow arrow = aObj.GetComponent<Arrow>();
        if (arrow != null)
        {
            arrow.TriggerShowcaseVerticalDropToGround(stageScale * 0.95f, gWorldY, SoundEnabled);
        }
        RegisterTempObject(aObj);
    }

    private void TriggerAllMicroscopeParticles()
    {
        SpawnCloseUpFallingArrowToGroundDust();
        PlayMicroscopeActorEvent(particleStepIndex);
        particleStepIndex = (particleStepIndex + 1) % 2;
        LiveStatus = "เทส Actor + Particle FX ระยะใกล้!";
    }

    private void SpawnAimedShowcaseRock(Vector3 originWorld, Vector3 aimWorld, float travelT)
    {
        if (rockPrefab == null) return;
        float scaledGravity = 2.6f * stageScale;
        float vx = (aimWorld.x - originWorld.x) / travelT;
        float vy = (aimWorld.y - originWorld.y + 0.5f * scaledGravity * travelT * travelT) / travelT;

        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject rockObj = Instantiate(rockPrefab, originWorld, Quaternion.identity, parentTarget);
        if (!rockObj.activeSelf) rockObj.SetActive(true);

        var proj = rockObj.GetComponent<WolfProjectile>();
        if (proj != null)
        {
            proj.ConfigureForShowcaseBooth(new Vector2(vx, vy), stageScale, scaledGravity, arrowBottomBoundWorldY, SoundEnabled, GetGroundWorldY());
        }
        RegisterTempObject(rockObj);

        if (SoundEnabled) AudioManager.Instance?.PlayRockThrow();
    }

    // =========================================================================
    // WEEK 04 BOOTHS : 4 PATTERNS, ODD/EVEN PARITY, TRACKER/LIFECYCLE & FX ZOOM
    // =========================================================================
    private void UpdateWolfPatternsBooth()
    {
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            StartCoroutine(SpawnNextPatternWaveRoutine());
            demoCycleTimer = 5.4f;
        }
    }

    private System.Collections.IEnumerator SpawnNextPatternWaveRoutine(bool advanceIndex = true)
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) yield break;

        int pat = fixedPatternIndex >= 0 ? fixedPatternIndex : patternIndex;
        if (fixedPatternIndex < 0 && advanceIndex) patternIndex = (patternIndex + 1) % 4;

        float grassLocalY = groundLocalY;
        float startX = -5.8f; // เริ่มฝั่งซ้ายแล้ววิ่งขวา (เดินหน้าไม่ถอยหลังเหมือนเกมจริง!)

        if (pat == 0)
        {
            LiveStatus = "Single (เกิดเดี่ยวทีละตัว)";
            SpawnFlowWolf(wolfTemplate, startX, grassLocalY, -0.5f, descending: false, speed: 1.55f, hp: 3, BalloonColorType.LightBlue);
        }
        else if (pat == 1)
        {
            LiveStatus = "Stack (ซ้อนเลนเดียวกัน 2 ตัว)";
            SpawnFlowWolf(wolfTemplate, startX, grassLocalY, -0.5f, descending: false, speed: 1.65f, hp: 3, BalloonColorType.LightBlue);
            yield return new WaitForSeconds(0.95f);
            SpawnFlowWolf(wolfTemplate, startX, grassLocalY, -0.5f, descending: false, speed: 1.65f, hp: 3, BalloonColorType.LightBlue);
        }
        else if (pat == 2)
        {
            LiveStatus = "Diagonal (เรียงทแยง 3 เลน)";
            float[] lanes = { -3.2f, -0.8f, +1.6f };
            for (int i = 0; i < lanes.Length; i++)
            {
                SpawnFlowWolf(wolfTemplate, startX, grassLocalY, lanes[i], descending: false, speed: 1.6f, hp: 3, BalloonColorType.LightBlue);
                yield return new WaitForSeconds(0.45f);
            }
        }
        else
        {
            LiveStatus = "Horizontal Sync (แถวหน้ากระดาน)";
            float[] lanes = { -3.2f, -0.8f, +1.6f };
            for (int i = 0; i < lanes.Length; i++)
            {
                SpawnFlowWolf(wolfTemplate, lanes[i] - 1.8f, grassLocalY, lanes[i], descending: false, speed: 1.5f, hp: 3, BalloonColorType.LightBlue);
            }
        }
    }

    private void UpdateOddEvenParityBooth()
    {
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            SpawnOddEvenParityPair();
            demoCycleTimer = 4.6f;
        }
    }

    private void SpawnOddEvenParityPair()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (stageContentTransform == null) return;

        Wolf oddPrefab = wolfTemplateAlt != null ? wolfTemplateAlt : wolfTemplate;
        Wolf evenPrefab = wolfTemplate != null ? wolfTemplate : wolfTemplateAlt;

        // ฝั่งซ้าย = ด่านคี่ (Autumn เดินซ้าย->ขวาบนกิ่งบน, เป่าลูกโป่งแดง 1 HP, โรยตัวลง ↓)
        if (oddPrefab != null)
            SpawnFlowWolf(oddPrefab, -6.0f, maxLocalY, -2.8f, descending: true, speed: 1.55f, hp: 1, BalloonColorType.PinkRed);

        // ฝั่งขวา = ด่านคู่ (Spring วิ่งซ้าย->ขวาบนหญ้าล่าง, เป่าลูกโป่งฟ้า 3 HP, บินลอยขึ้น ↑)
        if (evenPrefab != null)
            SpawnFlowWolf(evenPrefab, -1.6f, groundLocalY, +1.6f, descending: false, speed: 1.55f, hp: 3, BalloonColorType.LightBlue);

        LiveStatus = "ซ้าย: โรยลง ↓ (คี่) | ขวา: บินขึ้น ↑ (คู่)";
    }

    private void UpdateWolfTrackerLifecycleBooth()
    {
        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
            PopAllFloatingWolvesForLifecycle();

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            StartCoroutine(SpawnLifecycleWaveRoutine());
            demoCycleTimer = 5.4f;
        }
    }

    private System.Collections.IEnumerator SpawnLifecycleWaveRoutine()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) yield break;

        simulatedTrackerRemaining = 3;
        LiveStatus = $"WolfTracker Quota: {simulatedTrackerRemaining} / 3";

        float[] lanes = { -3.0f, -1.2f, +0.6f };
        for (int i = 0; i < lanes.Length; i++)
        {
            SpawnFlowWolf(wolfTemplate, 2.6f, groundLocalY, lanes[i], descending: false, speed: 1.55f, hp: 3, BalloonColorType.LightBlue);
            yield return new WaitForSeconds(0.28f);
        }

        yield return new WaitForSeconds(2.15f);
        PopAllFloatingWolvesForLifecycle();
    }

    private void PopAllFloatingWolvesForLifecycle()
    {
        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            Wolf w = activeDemoWolves[i];
            if (w == null || !w.IsActiveTarget) continue;

            var b = w.GetComponentInChildren<Balloon>(true);
            if (b != null)
            {
                SpawnScaledBalloonPopFX(b.transform.position);
                b.gameObject.SetActive(false);
            }
            if (SoundEnabled) AudioManager.Instance?.PlayBalloonPop();
            w.OnBalloonPopped();
            simulatedTrackerRemaining = Mathf.Max(0, simulatedTrackerRemaining - 1);
        }
        LiveStatus = $"Pop! Tracker คงเหลือ: {simulatedTrackerRemaining} (ร่วงพื้น→ฝุ่น)";
    }

    private void UpdateWeek04ParticlesZoomBooth()
    {
        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            SpawnWeek04BlowBalloonMicro();
            SpawnWeek04GroundImpactMicro();
            return;
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            SpawnWeek04BlowBalloonMicro();
            demoCycleTimer = 3.25f;
        }

        groundDropCycleTimer -= Time.deltaTime;
        if (groundDropCycleTimer <= 0f)
        {
            SpawnWeek04GroundImpactMicro();
            groundDropCycleTimer = 2.15f;
        }
    }

    private void SpawnWeek04BlowBalloonMicro()
    {
        if (wolfTemplate == null || stageContentTransform == null) return;
        // ลบเฉพาะตัว Blow ด้านซ้ายเก่า
        for (int i = activeDemoWolves.Count - 1; i >= 0; i--)
        {
            if (activeDemoWolves[i] != null && activeDemoWolves[i].name.StartsWith("MicroBlow_"))
            {
                Destroy(activeDemoWolves[i].gameObject);
                activeDemoWolves.RemoveAt(i);
            }
        }

        Vector3 blowWorld = fxSpotB != null ? fxSpotB.position : transform.position + new Vector3(-0.95f, -0.75f, 0f);
        Vector3 blowLocal = stageContentTransform.InverseTransformPoint(blowWorld);
        blowLocal.y = groundLocalY;
        Wolf w = SpawnFlowWolf(wolfTemplate, blowLocal.x - 1.15f, groundLocalY, blowLocal.x, descending: false, speed: 0.25f, hp: 3, BalloonColorType.LightBlue);
        if (w != null) w.name = "MicroBlow_Wolf";
        LiveStatus = "ซ้าย: BlowBalloon + Shader | ขวา: ตกพื้น → ฝุ่น";
    }

    private void SpawnWeek04GroundImpactMicro()
    {
        if (wolfTemplate == null || stageContentTransform == null) return;
        for (int i = activeDemoWolves.Count - 1; i >= 0; i--)
        {
            if (activeDemoWolves[i] != null && activeDemoWolves[i].name.StartsWith("MicroFall_"))
            {
                Destroy(activeDemoWolves[i].gameObject);
                activeDemoWolves.RemoveAt(i);
            }
        }

        Vector3 dropWorld = fxSpotC != null ? fxSpotC.position : transform.position + new Vector3(+0.85f, 0.20f, 0f);
        Vector3 dropLocal = stageContentTransform.InverseTransformPoint(dropWorld);
        dropLocal.y = groundLocalY + 1.45f;

        Wolf w = SpawnFlowWolf(wolfTemplate, dropLocal.x, dropLocal.y, dropLocal.x, descending: false, speed: 0f, hp: 1, BalloonColorType.PinkRed);
        if (w != null)
        {
            w.name = "MicroFall_Wolf";
            var b = w.GetComponentInChildren<Balloon>(true);
            if (b != null) b.gameObject.SetActive(false);
            w.OnBalloonPopped();
        }
    }

    private Wolf SpawnFlowWolf(Wolf prefab, float startLocalX, float startLocalY, float dropLocalX, bool descending, float speed, int hp, BalloonColorType colorType)
    {
        if (prefab == null || stageContentTransform == null) return null;

        Wolf w = Instantiate(prefab, stageContentTransform);
        w.transform.localPosition = new Vector3(startLocalX, startLocalY, 0f);
        w.gameObject.SetActive(true);

        float worldDropX = stageContentTransform.TransformPoint(new Vector3(dropLocalX, 0f, 0f)).x;
        float walkWorldY = stageContentTransform.TransformPoint(new Vector3(0f, groundLocalY, 0f)).y;
        float cliffWorldY = stageContentTransform.TransformPoint(new Vector3(0f, wolfCliffLocalYOverride.HasValue ? wolfCliffLocalYOverride.Value : maxLocalY, 0f)).y;
        float deadWorldY = walkWorldY;
        float topDestroyY = boothViewportRoot != null
            ? boothViewportRoot.position.y + (mode == WeekBoothMode.StageThemesGallery ? 2.65f : 2.05f)
            : 3.8f;

        w.Initialize(null, descending: descending, speed: speed, shield: false, rockThrow: false, dropX: worldDropX, overrideBalloonHP: hp, overrideColorType: colorType);
        w.DisableTeaseBounces();
        w.SetFormationLock(true);
        w.ConfigureForShowcaseFlow(stageScale, 2.3f * stageScale, walkWorldY, cliffWorldY, deadWorldY, topDestroyY, SoundEnabled);

        foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        activeDemoWolves.Add(w);
        return w;
    }

    private void SpawnScaledBalloonPopFX(Vector3 worldPos)
    {
        if (cachedPopFxPrefab == null) cachedPopFxPrefab = Resources.Load<GameObject>("FX/BalloonPopFX");
        if (cachedPopFxPrefab == null) return;

        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject fx = Instantiate(cachedPopFxPrefab, worldPos, Quaternion.identity, parentTarget);
        fx.transform.localScale = fx.transform.localScale * stageScale;
        foreach (var sr in fx.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null)
            {
                sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                sr.sortingOrder = Mathf.Max(sr.sortingOrder, 14);
            }
        }
        foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>(true))
        {
            var m = ps.main;
            m.scalingMode = ParticleSystemScalingMode.Hierarchy;
            m.loop = false;
            var psr = ps.GetComponent<ParticleSystemRenderer>();
            if (psr != null)
            {
                psr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                psr.sortingOrder = Mathf.Max(psr.sortingOrder, 14);
            }
        }
        Destroy(fx, 1.4f);
    }

    // =========================================================================
    // WEEK 05 BOOTHS : MULTI-HP BALLOON, ROCK THROW, LADDER HOLD & BOULDER PUSH
    // =========================================================================
    private void UpdateMultiHpBalloonBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            ClearDeadOrNullWolves(clearAll: false);
            Wolf aliveTarget = FindFirstActiveWolf();
            if (aliveTarget == null)
            {
                SpawnToughBalloonTargetWolf();
                demoCycleTimer = 0.75f;
            }
            else
            {
                // เล็งระดับความสูงตามตำแหน่ง Collider ของลูกโป่ง เพื่อให้ธนูเจาะลูกโป่งตรงๆ ไม่โดนตัวหมาป่า (BiteArrow)
                Vector3 alp = actorTransform.localPosition;
                Balloon targetBalloon = aliveTarget.GetComponentInChildren<Balloon>(true);
                if (targetBalloon != null)
                {
                    Collider2D bCol = targetBalloon.GetComponent<Collider2D>();
                    float balloonWorldY = bCol != null ? bCol.bounds.center.y : targetBalloon.transform.position.y;
                    float fireOriginWorldY = (arrowShooter != null && arrowShooter.ShootPoint != null) ? arrowShooter.ShootPoint.position.y : actorTransform.position.y;
                    float deltaLocalY = (balloonWorldY - fireOriginWorldY) / Mathf.Max(0.01f, stageScale);
                    alp.y = Mathf.Clamp(alp.y + deltaLocalY, minLocalY, maxLocalY);
                }
                else
                {
                    alp.y = aliveTarget.transform.localPosition.y + 1.33f;
                }
                actorTransform.localPosition = alp;
                TryShootDemoArrow(GetGroundWorldY());

                var b = targetBalloon;
                LiveStatus = b != null ? $"Balloon HP: {b.CurrentHP}/{b.MaxHP} (หดตัว)" : "Pop! ร่วงลงพื้น";
                demoCycleTimer = 1.05f;
            }
        }
    }

    private void SpawnToughBalloonTargetWolf()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;
        float baseX = actorTransform.localPosition.x;
        Wolf w = SpawnWolfAtLocal(new Vector3(baseX - 4.2f, -0.45f, 0f), withShield: false);
        w.Initialize(null, descending: false, speed: 0.75f, shield: false, rockThrow: false, dropX: w.transform.position.x, overrideBalloonHP: 3, overrideColorType: BalloonColorType.LightBlue);
        w.ConfigureForShowcaseBooth(stationaryHover: true, shieldEnabled: false, scale: stageScale, customDeadGroundY: GetGroundWorldY(), customTopDestroyY: 99f, audioEnabled: SoundEnabled);
        LiveStatus = "Balloon 3 HP (ฟ้า → หดตัว → แตก)";
    }

    private void UpdateWolfThrowRockBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;
        if (playerControllerRef != null && playerControllerRef.State == PlayerState.Dead)
        {
            LiveStatus = "โดนหินเต็มๆ! แม่หมูร่วงเด้งออกกระเช้า";
            return;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            TriggerRockThrowVsArrowEvent();
            demoCycleTimer = 2.65f;
        }
    }

    private void SpawnRockThrowerWolf()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;
        float baseX = actorTransform.localPosition.x;
        Wolf w = SpawnWolfAtLocal(new Vector3(baseX - 5.6f, actorTransform.localPosition.y + 0.45f, 0f), withShield: false);
        w.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: w.transform.position.x, overrideBalloonHP: 3, overrideColorType: BalloonColorType.LightBlue);
        w.ConfigureForShowcaseBooth(stationaryHover: true, shieldEnabled: false, scale: stageScale, customDeadGroundY: GetGroundWorldY(), customTopDestroyY: 99f, audioEnabled: SoundEnabled);
    }

    private void TriggerRockThrowVsArrowEvent()
    {
        if (activeDemoWolves.Count == 0 || activeDemoWolves[0] == null)
            SpawnRockThrowerWolf();

        Wolf thrower = activeDemoWolves.Count > 0 ? activeDemoWolves[0] : null;
        Animator wolfAnim = thrower != null ? thrower.GetComponentInChildren<Animator>(true) : null;
        if (wolfAnim != null) wolfAnim.Play("ThrowRock", 0, 0f);

        if (rockPrefab != null && thrower != null)
        {
            Vector3 rockOrigin = thrower.transform.position + new Vector3(0.18f * stageScale, 0.12f * stageScale, 0f);
            Vector3 aimWorld = (playerControllerRef != null && playerControllerRef.MamaPigRenderer != null)
                ? playerControllerRef.MamaPigRenderer.transform.position
                : actorTransform.position;
            SpawnAimedShowcaseRock(rockOrigin, aimWorld, 0.72f);
            LiveStatus = "หมาป่าปาหิน → แม่หมูร่วงตกกระเช้า (Fall)";
        }
    }

    private System.Collections.IEnumerator DelayedShootInterceptArrowRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        TryShootDemoArrow(GetGroundWorldY());
    }

    private void UpdateLadderClimbBooth()
    {
        if (!autoFireLoop) return;

        // เลื่อนกระเช้าแม่หมูขึ้นลงเข้าหาระนาบหมาป่าที่ยืนล็อคบนบันได เพื่อให้เห็นท่างับ BiteRobe และแม่หมูร่วงจริง
        if (actorTransform != null && (playerControllerRef == null || playerControllerRef.State != PlayerState.Dead))
        {
            Wolf ladderWolf = null;
            for (int i = 0; i < activeDemoWolves.Count; i++)
            {
                var w = activeDemoWolves[i];
                if (w != null && (w.State == WolfState.WaitingOnLadder || w.State == WolfState.Biting))
                {
                    if (ladderWolf == null || w.transform.localPosition.y > ladderWolf.transform.localPosition.y)
                        ladderWolf = w;
                }
            }

            if (ladderWolf != null)
            {
                Vector3 alp = actorTransform.localPosition;
                float targetY = Mathf.Clamp(ladderWolf.transform.localPosition.y + 0.15f, minLocalY, maxLocalY);
                alp.y = Mathf.MoveTowards(alp.y, targetY, moveSpeed * 0.72f * Time.deltaTime);
                actorTransform.localPosition = alp;

                if (Mathf.Abs(alp.y - targetY) < 0.35f)
                    LiveStatus = "เข้าแนวเดียวกัน → BiteRobe งับแม่หมูร่วง!";
                else
                    LiveStatus = "ปีนบันได (Climb) → ค้างล็อค → รอแม่หมูเข้าแนว";
            }
            else
            {
                StepPingPongElevator(minLocalY + 1.2f, maxLocalY - 0.35f, moveSpeed * 0.55f, 0.25f);
            }
        }
        else if (playerControllerRef != null && playerControllerRef.State == PlayerState.Dead)
        {
            LiveStatus = "โดนงับ! แม่หมูร่วงตกกระเช้า (Fall)";
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            if (ladderSystemRef != null) ladderSystemRef.ResetLadder();
            StartCoroutine(SpawnLadderWolvesWaveRoutine());
            demoCycleTimer = 11.5f;
        }
    }

    private System.Collections.IEnumerator SpawnLadderWolvesWaveRoutine()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null || ladderSystemRef == null) yield break;

        LiveStatus = "วิ่ง → ปีนบันได (Climb) → ค้างล็อค WaitLadder";
        float ladderLocalX = stageContentTransform.InverseTransformPoint(new Vector3(ladderSystemRef.LadderX, 0f, 0f)).x;
        float[] startXs = { ladderLocalX - 3.0f, ladderLocalX - 4.8f, ladderLocalX - 6.6f };
        for (int i = 0; i < startXs.Length; i++)
        {
            Wolf w = Instantiate(wolfTemplate, stageContentTransform);
            w.transform.localPosition = new Vector3(startXs[i], groundLocalY, 0f);
            w.gameObject.SetActive(true);
            w.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: w.transform.position.x, overrideBalloonHP: 3);
            w.ConfigureForShowcaseLadder(stageScale, 2.8f * stageScale, 1.65f * stageScale, stageContentTransform.TransformPoint(new Vector3(0f, groundLocalY, 0f)).y, GetGroundWorldY(), SoundEnabled, actorTransform);
            foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
            activeDemoWolves.Add(w);
            yield return new WaitForSeconds(0.95f);
        }
    }

    private void UpdateBoulderPushBooth()
    {
        if (!autoFireLoop) return;

        ClearDeadOrNullWolves(clearAll: false);
        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            if (boulderSystemRef != null && !boulderSystemRef.IsBoulderFalling)
            {
                int threshold = boulderSystemRef.WolfThreshold;
                if (activeDemoWolves.Count < threshold)
                {
                    SpawnBoulderPushWolf();
                }
            }
            demoCycleTimer = 0.60f;
        }

        if (boulderSystemRef != null)
        {
            LiveStatus = boulderSystemRef.IsBoulderFalling
                ? "หินถล่มลงผา! (BoulderFall)"
                : $"ดันหิน: {boulderSystemRef.WolvesOnCliff}/{boulderSystemRef.WolfThreshold} ตัว (Push ↔ PushIdle)";
        }
    }

    private void SpawnBoulderPushWolf(float startOffset = 2.0f)
    {
        if (wolfTemplate == null || stageContentTransform == null || boulderSystemRef == null) return;
        Wolf w = Instantiate(wolfTemplate, stageContentTransform);
        Vector3 cliffRefWorld = boulderSystemRef.CliffRefWorldPosition;
        Vector3 cliffRefLocal = stageContentTransform.InverseTransformPoint(cliffRefWorld);
        w.transform.localPosition = new Vector3(cliffRefLocal.x - startOffset, cliffRefLocal.y, 0f);
        w.gameObject.SetActive(true);
        w.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: w.transform.position.x, overrideBalloonHP: 3);
        w.ConfigureForShowcaseBoulderCliff(stageScale, 3.4f * stageScale, SoundEnabled);
        foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        activeDemoWolves.Add(w);
    }

    private void UpdateOddVsEvenBalloonToughBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            ClearDeadOrNullWolves(clearAll: false);
            Wolf aliveTarget = FindFirstActiveWolf();
            if (aliveTarget == null)
            {
                SpawnOddEvenBalloonTargets();
                demoCycleTimer = 0.85f;
            }
            else
            {
                Vector3 alp = actorTransform.localPosition;
                Balloon targetBalloon = aliveTarget.GetComponentInChildren<Balloon>(true);
                if (targetBalloon != null)
                {
                    Collider2D bCol = targetBalloon.GetComponent<Collider2D>();
                    float balloonWorldY = bCol != null ? bCol.bounds.center.y : targetBalloon.transform.position.y;
                    float fireOriginWorldY = (arrowShooter != null && arrowShooter.ShootPoint != null) ? arrowShooter.ShootPoint.position.y : actorTransform.position.y;
                    float deltaLocalY = (balloonWorldY - fireOriginWorldY) / Mathf.Max(0.01f, stageScale);
                    alp.y = Mathf.Clamp(alp.y + deltaLocalY, minLocalY, maxLocalY);
                }
                else
                {
                    alp.y = aliveTarget.transform.localPosition.y + 1.33f;
                }
                actorTransform.localPosition = alp;
                TryShootDemoArrow(GetGroundWorldY());
                var b = targetBalloon;
                LiveStatus = b != null ? $"เทียบ HP: เหลือ {b.CurrentHP}/{b.MaxHP}" : "ซ้าย 1 ทีแตก | ขวา 3 ทีแตก";
                demoCycleTimer = 0.95f;
            }
        }
    }

    private void SpawnOddEvenBalloonTargets()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (stageContentTransform == null) return;
        float baseX = actorTransform.localPosition.x;

        // ฝั่งซ้าย: Autumn 1 HP (แดง นัดเดียวแตก)
        Wolf oddPrefab = wolfTemplateAlt != null ? wolfTemplateAlt : wolfTemplate;
        if (oddPrefab != null)
        {
            Wolf w1 = SpawnWolfAtLocal(new Vector3(baseX - 6.5f, +0.15f, 0f), withShield: false);
            w1.Initialize(null, descending: true, speed: 0f, shield: false, rockThrow: false, dropX: w1.transform.position.x, overrideBalloonHP: 1, overrideColorType: BalloonColorType.PinkRed);
            w1.ConfigureForShowcaseBooth(true, false, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
        }

        // ฝั่งขวา: Spring 3 HP (ฟ้า ยิงตอด 3 นัด + หดตัว)
        if (wolfTemplate != null)
        {
            Wolf w2 = SpawnWolfAtLocal(new Vector3(baseX - 3.3f, -0.55f, 0f), withShield: false);
            w2.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: w2.transform.position.x, overrideBalloonHP: 3, overrideColorType: BalloonColorType.LightBlue);
            w2.ConfigureForShowcaseBooth(true, false, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
        }
        LiveStatus = "ซ้าย 1 HP แตกทันที | ขวา 3 HP หดตัว";
    }

    private void UpdateWeek05ParticlesZoomBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            ClearDeadOrNullWolves(clearAll: false);
            Wolf alive = FindFirstActiveWolf();
            if (alive == null)
            {
                SpawnWeek05FxToughWolf();
                demoCycleTimer = 0.70f;
            }
            else if (actorTransform != null && arrowPrefab != null)
            {
                // ยิงธนูจากใกล้ๆ ให้ตรงจุดศูนย์กลาง Balloon 3 HP เพื่อเห็น BalloonHitFX + BalloonHitRing + BalloonPopFX ชัด (ไม่ชนปากหมาป่า!)
                Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
                Balloon b = alive.GetComponentInChildren<Balloon>(true);
                Collider2D bCol = b != null ? b.GetComponent<Collider2D>() : null;
                float spawnY = bCol != null ? bCol.bounds.center.y : (b != null ? b.transform.position.y : alive.transform.position.y + 1.33f * stageScale);
                Vector3 spawnWorld = new Vector3(alive.transform.position.x + 1.25f, spawnY, 0f);
                GameObject aObj = Instantiate(arrowPrefab, spawnWorld, Quaternion.identity, parentTarget);
                Arrow arrow = aObj.GetComponent<Arrow>();
                if (arrow != null)
                {
                    arrow.Initialize(-1f, null, null);
                    arrow.ConfigureForShowcaseBooth(stageScale, arrowLeftBoundWorldX, arrowRightBoundWorldX, GetGroundWorldY(), SoundEnabled);
                }
                RegisterTempObject(aObj);
                demoCycleTimer = 0.95f;
            }
        }

        groundDropCycleTimer -= Time.deltaTime;
        if (groundDropCycleTimer <= 0f)
        {
            SpawnWeek05MidAirRockBreakMicro();
            groundDropCycleTimer = 2.0f;
        }
    }

    private void SpawnWeek05FxToughWolf()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;
        Vector3 spotWorld = fxSpotB != null ? fxSpotB.position : transform.position + new Vector3(-0.75f, -0.15f, 0f);
        Vector3 spotLocal = stageContentTransform.InverseTransformPoint(spotWorld);
        Wolf w = SpawnWolfAtLocal(spotLocal, withShield: false);
        w.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: w.transform.position.x, overrideBalloonHP: 3, overrideColorType: BalloonColorType.LightBlue);
        w.ConfigureForShowcaseBooth(true, false, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
        LiveStatus = "BalloonHitFX + BalloonPopFX + RockBreak (Macro)";
    }

    private void SpawnWeek05MidAirRockBreakMicro()
    {
        if (rockPrefab == null || arrowPrefab == null) return;
        Vector3 centerSpot = fxSpotC != null ? fxSpotC.position : transform.position + new Vector3(0.85f, 0.05f, 0f);
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;

        GameObject rockObj = Instantiate(rockPrefab, centerSpot + new Vector3(-0.55f, 0f, 0f), Quaternion.identity, parentTarget);
        var proj = rockObj.GetComponent<WolfProjectile>();
        if (proj != null)
            proj.ConfigureForShowcaseBooth(new Vector2(+2.2f * stageScale, 0.25f * stageScale), stageScale, 0.6f * stageScale, arrowBottomBoundWorldY, SoundEnabled);
        RegisterTempObject(rockObj);

        GameObject aObj = Instantiate(arrowPrefab, centerSpot + new Vector3(+0.65f, 0f, 0f), Quaternion.identity, parentTarget);
        var arrow = aObj.GetComponent<Arrow>();
        if (arrow != null)
        {
            arrow.Initialize(-1f, null, null);
            arrow.ConfigureForShowcaseBooth(stageScale, arrowLeftBoundWorldX, arrowRightBoundWorldX, GetGroundWorldY(), SoundEnabled);
        }
        RegisterTempObject(aObj);
    }

    // =========================================================================
    // WEEK 06 BOOTHS : BOSSWOLF, TREETOP BOSS, LEVEL SCALING & MACRO FX
    // =========================================================================
    private void UpdateBossShield5HitsBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            ClearDeadOrNullWolves(clearAll: false);
            Wolf alive = FindFirstActiveWolf();
            if (alive == null)
            {
                SpawnBossShieldTarget();
                demoCycleTimer = 0.65f;
            }
            else
            {
                AimActorAtWolfBalloon(alive, fallbackOffsetLocalY: 1.33f);
                TryShootDemoArrow(GetGroundWorldY());

                BossWolf bw = alive as BossWolf;
                if (bw != null)
                {
                    LiveStatus = bw.RemainingShieldHP > 0
                        ? $"Boss Shield: เหลือ {bw.RemainingShieldHP}/{bw.MaxShieldHP} (ปัดธนู!)"
                        : "โล่แตกแล้ว! ยิงลูกโป่งบอส (1 HP)";
                }
                demoCycleTimer = 0.72f;
            }
        }
    }

    private void SpawnBossShieldTarget()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;
        float baseX = actorTransform.localPosition.x;
        Wolf w = Instantiate(wolfTemplate, stageContentTransform);
        w.transform.localPosition = new Vector3(baseX - 4.3f, -0.35f, 0f);
        w.gameObject.SetActive(true);
        w.Initialize(null, descending: false, speed: 0.9f, shield: true, rockThrow: false, dropX: w.transform.position.x);
        w.ConfigureForShowcaseBooth(true, true, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
        foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        activeDemoWolves.Add(w);
        LiveStatus = "BossWolf (ลูกโป่งกระพริบ + เกราะ 5 นัด)";
    }

    private void UpdateBossMeatBypassEscapeBooth()
    {
        if (escapeStatusTimer > 0f)
        {
            escapeStatusTimer -= Time.deltaTime;
            LiveStatus = escapeStatusOverride;
            return;
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            TriggerBossMeatOrEscapeCycle();
            demoCycleTimer = (particleStepIndex % 2 == 1) ? 3.5f : 4.8f;
        }
    }

    private void TriggerBossMeatOrEscapeCycle()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;

        bool testMeatBypass = (particleStepIndex % 2 == 0);
        particleStepIndex++;

        if (testMeatBypass)
        {
            Vector3 alp = actorTransform.localPosition;
            alp.y = +0.55f;
            actorTransform.localPosition = alp;

            Wolf w = Instantiate(wolfTemplate, stageContentTransform);
            w.transform.localPosition = new Vector3(alp.x - 4.2f, -0.75f, 0f);
            w.gameObject.SetActive(true);
            w.Initialize(null, descending: false, speed: 0.9f, shield: true, rockThrow: false, dropX: w.transform.position.x);
            w.ConfigureForShowcaseBooth(true, true, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
            foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
            activeDemoWolves.Add(w);

            if (heldMeatVisual != null) heldMeatVisual.SetActive(true);
            StartCoroutine(DelayedBossMeatThrowRoutine());
            LiveStatus = "เตรียมปาเนื้อ 1 ก้อน → ทะลุโล่บอส 5 นัด!";
        }
        else
        {
            if (heldMeatVisual != null) heldMeatVisual.SetActive(false);
            BossWolf bw = Instantiate(wolfTemplate, stageContentTransform) as BossWolf;
            Wolf w = bw != null ? bw : Instantiate(wolfTemplate, stageContentTransform);
            float startY = groundLocalY + 1.0f;
            w.transform.localPosition = new Vector3(-2.6f, startY, 0f);
            w.gameObject.SetActive(true);
            w.Initialize(null, descending: false, speed: 1.65f, shield: true, rockThrow: false, dropX: w.transform.position.x);
            w.SetFormationLock(true);
            w.ConfigureForShowcaseFlow(stageScale, 2.2f * stageScale, GetGroundWorldY(), stageContentTransform.TransformPoint(new Vector3(0f, maxLocalY - 0.1f, 0f)).y, GetGroundWorldY(), 99f, SoundEnabled);
            if (w is BossWolf boss)
            {
                boss.onShowcaseEscaped = () =>
                {
                    escapeStatusOverride = $"บอสหลุดผา! +{GameConstants.BossEscapeExtraWolves} โควตาเพิ่ม!";
                    escapeStatusTimer = 1.6f;
                };
            }
            foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            }
            activeDemoWolves.Add(w);
            LiveStatus = "Boss หนีขึ้นหน้าผา (ไม่ทันยิง → บวกโควตา!)";
        }
    }

    private System.Collections.IEnumerator DelayedBossMeatThrowRoutine()
    {
        yield return new WaitForSeconds(0.45f);
        if (heldMeatVisual != null) heldMeatVisual.SetActive(false);
        if (meatPrefab == null) yield break;

        Vector3 spawnPos = meatSpawnPoint != null ? meatSpawnPoint.position : actorTransform.position;
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject meatObj = Instantiate(meatPrefab, spawnPos, Quaternion.identity, parentTarget);
        if (!meatObj.activeSelf) meatObj.SetActive(true);
        var mw = meatObj.GetComponent<MeatWeapon>();
        if (mw != null)
            mw.ConfigureForShowcaseBooth(stageScale, GetGroundWorldY(), arrowLeftBoundWorldX, arrowBottomBoundWorldY, SoundEnabled);
        RegisterTempObject(meatObj);
        if (SoundEnabled) AudioManager.Instance?.PlayMeatThrow();
        LiveStatus = "ปาเนื้อชน BossWolf → OnMeatHit() ร่วงทันที!";
    }

    private void OnShowcaseFruitSpawned(WolfProjectile fruit)
    {
        for (int i = trackedBoothFruits.Count - 1; i >= 0; i--)
        {
            if (trackedBoothFruits[i] == null) trackedBoothFruits.RemoveAt(i);
        }
        if (fruit != null) trackedBoothFruits.Add(fruit);
    }

    private void UpdateTreeTopBossFruitBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        WolfProjectile targetFruit = null;
        for (int i = trackedBoothFruits.Count - 1; i >= 0; i--)
        {
            if (trackedBoothFruits[i] == null)
            {
                trackedBoothFruits.RemoveAt(i);
                continue;
            }
            if (targetFruit == null || trackedBoothFruits[i].transform.position.y < targetFruit.transform.position.y)
                targetFruit = trackedBoothFruits[i];
        }

        if (targetFruit != null && actorTransform != null && stageContentTransform != null)
        {
            Vector3 flp = stageContentTransform.InverseTransformPoint(targetFruit.transform.position);
            Vector3 alp = actorTransform.localPosition;
            float clampedTargetY = Mathf.Clamp(flp.y, minLocalY, maxLocalY);
            alp.y = Mathf.MoveTowards(alp.y, clampedTargetY, moveSpeed * 0.95f * Time.deltaTime);
            actorTransform.localPosition = alp;

            demoCycleTimer -= Time.deltaTime;
            if (Mathf.Abs(alp.y - clampedTargetY) < 0.35f && demoCycleTimer <= 0f)
            {
                TryShootDemoArrow(GetGroundWorldY());
                demoCycleTimer = 0.65f;
                LiveStatus = "ยิงผลไม้กลางอากาศ! (seFruitHit)";
            }
            else
            {
                LiveStatus = "TreeTopBoss เดินยอดไม้ + ทิ้งผลไม้";
            }
        }
        else if (actorTransform != null)
        {
            StepPingPongElevator(-0.4f, +2.2f, moveSpeed * 0.4f, 0.25f);
            LiveStatus = "TreeTopBoss เดินบนยอดไม้ (Run ↔ ThrowRock)";
        }
    }

    private void UpdateLevelScalingStagesBooth()
    {
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            scalingStageCursor = (scalingStageCursor + 1) % ShowcaseScalingStages.Length;
            SpawnScaledStageWave(ShowcaseScalingStages[scalingStageCursor]);
            demoCycleTimer = 3.6f;
        }
    }

    private void SpawnScaledStageWave(int stage)
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;

        bool isEven = (stage % 2 == 0);
        int wolfCount = Mathf.Min(99, 32 + (stage - 1) * 4);
        int scaleSteps = Mathf.Min(14, Mathf.Max(0, stage - 4));
        float spd = 0.85f + 0.08f * scaleSteps + (stage >= 2 ? 0.15f : 0f);
        float spawnInterval = Mathf.Max(0.95f, 2.5f - scaleSteps * 0.12f);
        int hp = isEven ? 4 : 1;
        Wolf prefab = (!isEven && wolfTemplateAlt != null) ? wolfTemplateAlt : wolfTemplate;
        BalloonColorType colType = isEven ? BalloonColorType.LightBlue : BalloonColorType.PinkRed;
        float walkY = isEven ? groundLocalY : maxLocalY;
        float[] lanes = { -4.6f, -1.6f, +1.4f };

        for (int i = 0; i < lanes.Length; i++)
        {
            SpawnFlowWolf(prefab, lanes[i] - 2.2f, walkY, lanes[i], descending: !isEven, speed: spd, hp: hp, colorType: colType);
        }

        LiveStatus = $"Stage {stage} ({(isEven ? "คู่" : "คี่")}): {wolfCount} ตัว | {hp} HP | Int {spawnInterval:F2}s";
    }

    private void UpdateWeek06ParticlesZoomBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            ClearDeadOrNullWolves(clearAll: false);
            Wolf alive = FindFirstActiveWolf();
            if (alive == null)
            {
                SpawnWeek06FxBossWolf();
                demoCycleTimer = 0.65f;
            }
            else if (arrowPrefab != null)
            {
                Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
                Balloon b = alive.GetComponentInChildren<Balloon>(true);
                Collider2D bCol = b != null ? b.GetComponent<Collider2D>() : null;
                float spawnY = bCol != null ? bCol.bounds.center.y : (b != null ? b.transform.position.y : alive.transform.position.y + 1.33f * stageScale);
                Vector3 spawnWorld = new Vector3(alive.transform.position.x + 1.15f, spawnY, 0f);
                GameObject aObj = Instantiate(arrowPrefab, spawnWorld, Quaternion.identity, parentTarget);
                Arrow arrow = aObj.GetComponent<Arrow>();
                if (arrow != null)
                {
                    arrow.Initialize(-1f, null, null);
                    arrow.ConfigureForShowcaseBooth(stageScale, arrowLeftBoundWorldX, arrowRightBoundWorldX, GetGroundWorldY(), SoundEnabled);
                }
                RegisterTempObject(aObj);
                demoCycleTimer = 0.75f;
            }
        }

        groundDropCycleTimer -= Time.deltaTime;
        if (groundDropCycleTimer <= 0f)
        {
            SpawnWeek06GlowFruitMicro();
            groundDropCycleTimer = 2.0f;
        }
    }

    private void SpawnWeek06FxBossWolf()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (wolfTemplate == null || stageContentTransform == null) return;
        Vector3 spotWorld = fxSpotB != null ? fxSpotB.position : transform.position + new Vector3(-1.4f, -0.15f, 0f);
        Vector3 spotLocal = stageContentTransform.InverseTransformPoint(spotWorld);
        Wolf w = Instantiate(wolfTemplate, stageContentTransform);
        w.transform.localPosition = spotLocal;
        w.gameObject.SetActive(true);
        w.Initialize(null, descending: false, speed: 0f, shield: true, rockThrow: false, dropX: spotLocal.x);
        // ลดเกราะเหลือ 2 นัดในช่อง Macro เพื่อให้เห็นทั้ง Deflect 2 ที & PopFX เร็วๆ
        var soField = typeof(BossWolf).GetField("remainingShieldHP", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (w is BossWolf bw && soField != null) soField.SetValue(bw, 2);
        w.ConfigureForShowcaseBooth(true, true, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
        foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        activeDemoWolves.Add(w);
        LiveStatus = "BossFlash + ShieldDeflect + GlowFruit (Macro)";
    }

    private void SpawnWeek06GlowFruitMicro()
    {
        if (fruitPrefab == null || arrowPrefab == null) return;
        Vector3 spot = fxSpotC != null ? fxSpotC.position : transform.position + new Vector3(1.5f, 0.25f, 0f);
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;

        GameObject fruitObj = Instantiate(fruitPrefab, spot + new Vector3(-0.35f, +0.45f, 0f), Quaternion.identity, parentTarget);
        var bf = fruitObj.GetComponent<BonusFruit>();
        if (bf != null)
        {
            bf.Initialize((BonusFruitType)(particleStepIndex % 3), Vector2.down * (0.85f * stageScale), isArc: false);
            particleStepIndex++;
            Destroy(bf);
        }
        var proj = fruitObj.GetComponent<WolfProjectile>() ?? fruitObj.AddComponent<WolfProjectile>();
        proj.ConfigureForShowcaseFruit(0.75f * stageScale, stageScale, arrowBottomBoundWorldY, SoundEnabled);
        RegisterTempObject(fruitObj);

        GameObject aObj = Instantiate(arrowPrefab, spot + new Vector3(+0.85f, -0.05f, 0f), Quaternion.identity, parentTarget);
        var arrow = aObj.GetComponent<Arrow>();
        if (arrow != null)
        {
            arrow.Initialize(-1f, null, null);
            arrow.ConfigureForShowcaseBooth(stageScale, arrowLeftBoundWorldX, arrowRightBoundWorldX, GetGroundWorldY(), SoundEnabled);
        }
        RegisterTempObject(aObj);
    }

    // =========================================================================
    // WEEK 07 BOOTHS : BONUS STAGES (FAMICOM, ARCADE, MEAT BONUS & MACRO FX)
    // =========================================================================
    private BonusFruit SpawnConfiguredShowcaseBonusFruit(
        Vector3 worldPos,
        BonusFruitType fType,
        Vector2 baseVel,
        bool isArc,
        System.Action<BonusFruitType, Vector3> onHit = null,
        System.Action onMissed = null)
    {
        if (fruitPrefab == null) return null;
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject fObj = Instantiate(fruitPrefab, worldPos, Quaternion.identity, parentTarget);
        if (!fObj.activeSelf) fObj.SetActive(true);
        var bf = fObj.GetComponent<BonusFruit>() ?? fObj.AddComponent<BonusFruit>();
        bf.Initialize(fType, baseVel, isArc);
        bf.ConfigureForShowcaseBooth(
            stageScale,
            arrowLeftBoundWorldX - 0.5f,
            arrowRightBoundWorldX + 0.5f,
            GetGroundWorldY(),
            SoundEnabled,
            onHit,
            onMissed);

        trackedBonusFruits.RemoveAll(item => item == null);
        trackedBonusFruits.Add(bf);
        RegisterTempObject(fObj);
        return bf;
    }

    private void UpdateBonusFamicomNakamotoBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            TriggerFamicomBossDropFruit();
            demoCycleTimer = 1.65f;
        }

        // แม่หมูเลื่อนตามผลไม้ที่กำลังตกเพื่อยิงสอยทำ Nakamoto Chain
        BonusFruit target = FindNearestActiveBonusFruit();
        if (target != null && actorTransform != null && stageContentTransform != null)
        {
            Vector3 flp = stageContentTransform.InverseTransformPoint(target.transform.position);
            Vector3 alp = actorTransform.localPosition;
            float clampedY = Mathf.Clamp(flp.y, minLocalY, maxLocalY);
            alp.y = Mathf.MoveTowards(alp.y, clampedY, moveSpeed * 1.1f * Time.deltaTime);
            actorTransform.localPosition = alp;

            groundDropCycleTimer -= Time.deltaTime;
            if (Mathf.Abs(alp.y - clampedY) < 0.35f && groundDropCycleTimer <= 0f)
            {
                TryShootDemoArrow(GetGroundWorldY());
                groundDropCycleTimer = 0.50f;
            }
        }
    }

    private void TriggerFamicomBossDropFruit()
    {
        if (bonusBossWolfRef == null || fruitPrefab == null) return;
        BonusFruitType fType = bonusChainIndex == 0 ? BonusFruitType.Strawberry
            : (bonusChainIndex == 1 ? BonusFruitType.Cherry : BonusFruitType.Peach);

        bonusBossWolfRef.DropFruit(() =>
        {
            SpawnConfiguredShowcaseBonusFruit(
                bonusBossWolfRef.DropPosition,
                fType,
                new Vector2(Random.Range(-0.25f, 0.25f), -2.5f),
                isArc: false,
                onHit: (hitType, _) =>
                {
                    int idx = Mathf.Clamp(bonusChainIndex, 0, FamicomChainTable.Length - 1);
                    int pts = FamicomChainTable[idx];
                    bonusChainIndex = (bonusChainIndex + 1) % FamicomChainTable.Length;
                    LiveStatus = $"Nakamoto Chain {idx + 1}/8: +{pts:N0} PT ({hitType})";
                },
                onMissed: () =>
                {
                    bonusChainIndex = 0;
                    LiveStatus = "พลาดผลไม้ → รีเซ็ต Chain = 0";
                });
            if (SoundEnabled) AudioManager.Instance?.PlayFruitDrop();
        });
    }

    private void UpdateBonusMeatBalloonBounceBooth()
    {
        if (!autoFireLoop) return;

        ClearDeadOrNullWolves(clearAll: false);
        int floatingCount = 0;
        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            if (activeDemoWolves[i] != null && activeDemoWolves[i].IsActiveTarget)
                floatingCount++;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            if (floatingCount == 0)
            {
                SpawnMeatBounceDemoPair();
                StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
                demoCycleTimer = 2.85f;
            }
            else
            {
                StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
                demoCycleTimer = 2.15f;
            }
        }
    }

    private void SpawnMeatBounceDemoPair()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (stageContentTransform == null) return;

        float baseX = actorTransform != null ? actorTransform.localPosition.x : 5.2f;
        // ลูกโป่งเปล่าลอยขึ้นมาข้างหน้าเพื่อให้เนื้อปาโดนแล้วเด้งเชิดหัวขึ้นไปสอยหมาป่าตัวสูง!
        Vector3 balloonWorld = stageContentTransform.TransformPoint(new Vector3(baseX - 2.05f, -0.55f, 0f));
        float destroyTopY = boothViewportRoot != null ? boothViewportRoot.position.y + 1.05f : 3.0f;
        SpawnShowcaseStandaloneBalloon(balloonWorld, floatUpSpeed: 0.55f, destroyTopY);

        if (wolfTemplate != null)
        {
            Wolf highWolf = SpawnWolfAtLocal(new Vector3(baseX - 4.10f, +0.45f, 0f), withShield: false);
            highWolf.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: highWolf.transform.position.x, overrideBalloonHP: 1, overrideColorType: BalloonColorType.LightBlue);
            highWolf.ConfigureForShowcaseBooth(true, false, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
        }

        LiveStatus = "Spring Meat Bounce: ชนลูกโป่งเปล่าเด้งสอยตัวบน!";
    }

    private void UpdateBonusMeatBonusStageBooth()
    {
        if (!autoFireLoop) return;

        ClearDeadOrNullWolves(clearAll: false);
        int floatingCount = 0;
        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            if (activeDemoWolves[i] != null && activeDemoWolves[i].IsActiveTarget)
                floatingCount++;
        }

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            if (floatingCount == 0)
            {
                SpawnBonusMeatStagePair();
                StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
                demoCycleTimer = 2.85f;
            }
            else
            {
                StartCoroutine(DelayedMeatThrowToBonusWolfRoutine());
                demoCycleTimer = 2.2f;
            }
        }
    }

    private void SpawnBonusMeatStagePair()
    {
        ClearDeadOrNullWolves(clearAll: true);
        if (stageContentTransform == null) return;

        float baseX = actorTransform != null ? actorTransform.localPosition.x : 5.2f;
        if (wolfTemplate != null)
        {
            // หมาป่าบินขึ้นแบบ NES Staircase (ลูกโป่งฟ้า 1 HP) — ปาเนื้อใส่ล้วน (0 ลูกธนู)
            Vector3[] staircasePositions =
            {
                new Vector3(baseX - 2.30f, -0.55f, 0f),
                new Vector3(baseX - 4.20f, -1.45f, 0f)
            };
            for (int i = 0; i < staircasePositions.Length; i++)
            {
                Wolf w = SpawnWolfAtLocal(staircasePositions[i], withShield: false);
                w.Initialize(null, descending: false, speed: 0f, shield: false, rockThrow: false, dropX: w.transform.position.x, overrideBalloonHP: 1, overrideColorType: BalloonColorType.LightBlue);
                w.ConfigureForShowcaseBooth(true, false, stageScale, GetGroundWorldY(), 99f, SoundEnabled);
            }
        }

        LiveStatus = "Spring Meat Bonus: SetMeatBonusMode (0 ลูกธนู)";
    }

    private void SpawnShowcaseStandaloneBalloon(Vector3 worldPos, float floatUpSpeed, float destroyWorldY)
    {
        if (standaloneBalloonPrefab == null || stageContentTransform == null) return;
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject bObj = Instantiate(standaloneBalloonPrefab, worldPos, Quaternion.identity, stageContentTransform);
        var balloon = bObj.GetComponent<Balloon>();
        if (balloon != null)
        {
            balloon.showcaseKeepParent = parentTarget;
            balloon.showcaseTopDestroyY = destroyWorldY;
            balloon.showcaseFloatScale = stageScale;
            balloon.emitShowcaseAudio = SoundEnabled;
            balloon.InitializeStandalone(floatUpSpeed, hp: 1, colorType: BalloonColorType.LightBlue);
        }
        foreach (var sr in bObj.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        RegisterTempObject(bObj);
    }

    private System.Collections.IEnumerator DelayedMeatThrowToBonusWolfRoutine()
    {
        if (heldMeatVisual != null) heldMeatVisual.SetActive(true);
        yield return new WaitForSeconds(0.35f);
        if (heldMeatVisual != null) heldMeatVisual.SetActive(false);
        if (meatPrefab == null) yield break;

        Vector3 spawnPos = meatSpawnPoint != null ? meatSpawnPoint.position : actorTransform.position;
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject meatObj = Instantiate(meatPrefab, spawnPos, Quaternion.identity, parentTarget);
        if (!meatObj.activeSelf) meatObj.SetActive(true);
        var mw = meatObj.GetComponent<MeatWeapon>();
        if (mw != null)
            mw.ConfigureForShowcaseBooth(stageScale, GetGroundWorldY(), arrowLeftBoundWorldX, arrowBottomBoundWorldY, SoundEnabled);
        RegisterTempObject(meatObj);
        if (SoundEnabled) AudioManager.Instance?.PlayMeatThrow();
        LiveStatus = "ปาเนื้อชนลูกโป่งเปล่าเด้งกวาด (0 ลูกธนู!)";
    }

    private void UpdateBonusFruitsThreeTypesBooth()
    {
        TickShootAnimReset();
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            SpawnThreeBonusFruitsDemo();
            demoCycleTimer = 2.65f;
        }
    }

    private void SpawnThreeBonusFruitsDemo()
    {
        if (fruitPrefab == null || stageContentTransform == null) return;
        float[] xs = { -4.4f, -1.6f, +1.2f };
        BonusFruitType[] types = { BonusFruitType.Strawberry, BonusFruitType.Cherry, BonusFruitType.Peach };
        for (int i = 0; i < 3; i++)
        {
            Vector3 worldPos = stageContentTransform.TransformPoint(new Vector3(xs[i], +2.5f, 0f));
            var bf = SpawnConfiguredShowcaseBonusFruit(worldPos, types[i], new Vector2(0f, -1.65f), isArc: false);
            if (bf != null && arrowPrefab != null)
                StartCoroutine(AutoPopFruitShowcaseRoutine(bf, 0.75f + i * 0.35f));
        }
        LiveStatus = "Strawberry (100) | Cherry (200) | Peach (300) → Perfect +10,000!";
    }

    private System.Collections.IEnumerator AutoPopFruitShowcaseRoutine(BonusFruit bf, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bf != null) bf.TakeHit(null);
    }

    private void UpdateWeek07ParticlesZoomBooth()
    {
        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            SpawnWeek07BonusFruitMicro();
            demoCycleTimer = 2.0f;
        }

        groundDropCycleTimer -= Time.deltaTime;
        if (groundDropCycleTimer <= 0f)
        {
            SpawnWeek07MeatBounceMicro();
            groundDropCycleTimer = 2.4f;
        }
    }

    private void SpawnWeek07BonusFruitMicro()
    {
        if (fruitPrefab == null || arrowPrefab == null) return;
        Vector3 spot = fxSpotB != null ? fxSpotB.position : transform.position + new Vector3(-2.0f, 0f, 0f);
        BonusFruitType fType = (BonusFruitType)(particleStepIndex % 3);
        particleStepIndex++;

        var bf = SpawnConfiguredShowcaseBonusFruit(
            spot + new Vector3(-0.35f, +0.45f, 0f),
            fType,
            new Vector2(0f, -0.75f),
            isArc: false,
            onHit: (t, _) => LiveStatus = $"Macro FX: {t} GlowAura + PopFX!");

        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;
        GameObject aObj = Instantiate(arrowPrefab, spot + new Vector3(+1.05f, -0.05f, 0f), Quaternion.identity, parentTarget);
        var arrow = aObj.GetComponent<Arrow>();
        if (arrow != null)
        {
            arrow.Initialize(-1f, null, null);
            arrow.ConfigureForShowcaseBooth(stageScale, arrowLeftBoundWorldX, arrowRightBoundWorldX, GetGroundWorldY(), SoundEnabled);
        }
        RegisterTempObject(aObj);
    }

    private void SpawnWeek07MeatBounceMicro()
    {
        if (standaloneBalloonPrefab == null || meatPrefab == null) return;
        Vector3 spot = fxSpotC != null ? fxSpotC.position : transform.position + new Vector3(+1.8f, 0f, 0f);
        Transform parentTarget = boothViewportRoot != null ? boothViewportRoot : transform;

        SpawnShowcaseStandaloneBalloon(spot + new Vector3(-0.35f, -0.15f, 0f), floatUpSpeed: 0.42f, spot.y + 1.15f);

        GameObject mObj = Instantiate(meatPrefab, spot + new Vector3(+1.15f, +0.10f, 0f), Quaternion.identity, parentTarget);
        if (!mObj.activeSelf) mObj.SetActive(true);
        var mw = mObj.GetComponent<MeatWeapon>();
        if (mw != null)
            mw.ConfigureForShowcaseBooth(stageScale, GetGroundWorldY(), arrowLeftBoundWorldX, arrowBottomBoundWorldY, SoundEnabled);
        RegisterTempObject(mObj);
    }

    private BonusFruit FindNearestActiveBonusFruit()
    {
        BonusFruit nearest = null;
        for (int i = trackedBonusFruits.Count - 1; i >= 0; i--)
        {
            var f = trackedBonusFruits[i];
            if (f == null)
            {
                trackedBonusFruits.RemoveAt(i);
                continue;
            }
            if (nearest == null || f.transform.position.y < nearest.transform.position.y)
                nearest = f;
        }
        return nearest;
    }

    private void AimActorAtWolfBalloon(Wolf aliveTarget, float fallbackOffsetLocalY)
    {
        if (actorTransform == null || aliveTarget == null) return;
        Vector3 alp = actorTransform.localPosition;
        Balloon targetBalloon = aliveTarget.GetComponentInChildren<Balloon>(true);
        if (targetBalloon != null)
        {
            Collider2D bCol = targetBalloon.GetComponent<Collider2D>();
            float balloonWorldY = bCol != null ? bCol.bounds.center.y : targetBalloon.transform.position.y;
            float fireOriginWorldY = (arrowShooter != null && arrowShooter.ShootPoint != null) ? arrowShooter.ShootPoint.position.y : actorTransform.position.y;
            float deltaLocalY = (balloonWorldY - fireOriginWorldY) / Mathf.Max(0.01f, stageScale);
            alp.y = Mathf.Clamp(alp.y + deltaLocalY, minLocalY, maxLocalY);
        }
        else
        {
            alp.y = Mathf.Clamp(aliveTarget.transform.localPosition.y + fallbackOffsetLocalY, minLocalY, maxLocalY);
        }
        actorTransform.localPosition = alp;
    }

    private Wolf FindFirstActiveWolf()
    {
        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            if (activeDemoWolves[i] != null && activeDemoWolves[i].IsActiveTarget)
                return activeDemoWolves[i];
        }
        return null;
    }

    // =========================================================================
    // SHARED HELPERS
    // =========================================================================
    private Wolf SpawnWolfAtLocal(Vector3 localPos, bool withShield)
    {
        Wolf w = Instantiate(wolfTemplate, stageContentTransform);
        w.transform.localPosition = localPos;
        w.gameObject.SetActive(true);
        w.Initialize(null, descending: true, speed: 0f, shield: withShield, rockThrow: false, dropX: localPos.x, overrideBalloonHP: 1, overrideColorType: BalloonColorType.PinkRed);
        w.ConfigureForShowcaseBooth(
            stationaryHover: true,
            shieldEnabled: withShield,
            scale: stageScale,
            customDeadGroundY: GetGroundWorldY(),
            customTopDestroyY: boothViewportRoot != null ? boothViewportRoot.position.y + 2.05f : 3.8f,
            audioEnabled: SoundEnabled);

        foreach (var sr in w.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        activeDemoWolves.Add(w);
        return w;
    }

    private void ClearDeadOrNullWolves(bool clearAll)
    {
        for (int i = activeDemoWolves.Count - 1; i >= 0; i--)
        {
            Wolf w = activeDemoWolves[i];
            if (w == null || clearAll)
            {
                if (w != null) Destroy(w.gameObject);
                activeDemoWolves.RemoveAt(i);
            }
        }
    }

    private void RegisterTempObject(GameObject obj)
    {
        for (int i = trackedTempObjects.Count - 1; i >= 0; i--)
        {
            if (trackedTempObjects[i] == null) trackedTempObjects.RemoveAt(i);
        }
        if (obj != null) trackedTempObjects.Add(obj);
    }

    private float GetGroundWorldY()
    {
        if (stageContentTransform != null)
            return stageContentTransform.TransformPoint(new Vector3(0f, groundLocalY, 0f)).y;
        return -0.15f;
    }

    private void TickShootAnimReset()
    {
        if (shootResetTimer > 0f)
        {
            shootResetTimer -= Time.deltaTime;
            if (shootResetTimer <= 0f && mamaAnimator != null && !string.IsNullOrEmpty(idleAnimName))
                mamaAnimator.Play(idleAnimName, 0, 0f);
        }
    }

    private bool TryShootDemoArrow(float customStickGroundY)
    {
        if (arrowShooter == null) return false;
        if (!arrowShooter.TryShoot()) return false;

        if (mamaAnimator != null && !string.IsNullOrEmpty(shootAnimName))
        {
            mamaAnimator.Play(shootAnimName, 0, 0f);
            shootResetTimer = Mathf.Max(0.10f, shootSpriteTime);
        }

        Arrow fired = arrowShooter.LastFiredArrow;
        if (fired != null)
        {
            if (boothViewportRoot != null)
                fired.transform.SetParent(boothViewportRoot, true);

            fired.ConfigureForShowcaseBooth(stageScale, arrowLeftBoundWorldX, arrowRightBoundWorldX, customStickGroundY, SoundEnabled);
            if (!trackedBoothArrows.Contains(fired))
                trackedBoothArrows.Add(fired);
        }
        return true;
    }

    private void StepPingPongElevator(float lowY, float highY, float speed, float pauseSeconds)
    {
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
            return;
        }

        Vector3 lp = actorTransform.localPosition;
        lp.y += direction * speed * Time.deltaTime;
        if (lp.y >= highY)
        {
            lp.y = highY;
            direction = -1f;
            pauseTimer = pauseSeconds;
        }
        else if (lp.y <= lowY)
        {
            lp.y = lowY;
            direction = 1f;
            pauseTimer = pauseSeconds;
        }
        actorTransform.localPosition = lp;
    }

    private void MoveActorLocalY(float deltaY, float clampMin, float clampMax)
    {
        Vector3 lp = actorTransform.localPosition;
        lp.y = Mathf.Clamp(lp.y + deltaY, clampMin, clampMax);
        actorTransform.localPosition = lp;
    }

    private void ClearTrackedTempObjects()
    {
        for (int i = 0; i < trackedTempObjects.Count; i++)
        {
            if (trackedTempObjects[i] != null)
                Destroy(trackedTempObjects[i]);
        }
        trackedTempObjects.Clear();

        for (int i = 0; i < trackedBonusFruits.Count; i++)
        {
            if (trackedBonusFruits[i] != null)
                Destroy(trackedBonusFruits[i].gameObject);
        }
        trackedBonusFruits.Clear();
    }

    // =========================================================================
    // WEEK 08 GALLERY : ALL STAGE THEMES & SKINS SWITCHER (1 BIG SHOWCASE FRAME)
    // =========================================================================
    private void UpdateStageThemesGalleryBooth()
    {
        if (themeSlots == null || themeSlots.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            AdvanceThemeSlot(1);
            return;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            AdvanceThemeSlot(-1);
            return;
        }

        if (actorTransform != null)
            StepPingPongElevator(minLocalY * 0.72f, maxLocalY * 0.72f, moveSpeed * 0.65f, 0.35f);

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            AdvanceThemeSlot(1);
        }
    }

    private void AdvanceThemeSlot(int delta)
    {
        if (themeSlots == null || themeSlots.Length == 0) return;
        themeCursor = ((themeCursor + delta) % themeSlots.Length + themeSlots.Length) % themeSlots.Length;
        ActivateThemeSlot(themeCursor);
        demoCycleTimer = Mathf.Max(1.0f, themeSwitchInterval);
    }

    private void ActivateThemeSlot(int idx)
    {
        if (themeSlots == null || idx < 0 || idx >= themeSlots.Length) return;

        ClearDeadOrNullWolves(clearAll: true);
        ClearTrackedTempObjects();
        ClearFloatingScorePopups();

        for (int i = 0; i < themeSlots.Length; i++)
        {
            var s = themeSlots[i];
            if (s == null) continue;
            if (s.elevatorRope != null)
                s.elevatorRope.SetShowcaseAudioEnabled(i == idx && SoundEnabled);
            if (s.stageRoot != null)
                s.stageRoot.SetActive(i == idx);
        }

        ShowcaseStageThemeSlot slot = themeSlots[idx];
        if (slot == null) return;

        actorTransform = slot.playerTransform;
        mamaAnimator = slot.mamaAnimator;
        elevatorRope = slot.elevatorRope;
        minLocalY = slot.minLocalY;
        maxLocalY = slot.maxLocalY;
        moveSpeed = slot.moveSpeed;
        groundLocalY = slot.wolfGroundLocalY;
        wolfCliffLocalYOverride = slot.wolfCliffLocalY;
        stageContentTransform = slot.stageRoot != null ? slot.stageRoot.transform : null;
        wolfTemplate = slot.wolfTemplate;

        if (mamaAnimator != null && !string.IsNullOrEmpty(idleAnimName))
            mamaAnimator.Play(idleAnimName, 0, 0f);

        SpawnThemePreviewWolves(slot);

        ActiveThemeBannerText = string.IsNullOrEmpty(slot.skinSummary)
            ? slot.stageTitle
            : $"{slot.stageTitle}   |   {slot.skinSummary}";
        ActiveThemeBannerAccent = slot.themeAccent;
        LiveStatus = slot.stageTitle;

        if (SoundEnabled && AudioManager.Instance != null)
            AudioManager.Instance.PlayShowcaseSeasonPreviewBgm(slot.audioThemeIndex);
    }

    // =========================================================================
    // WEEK 09 GALLERY : COMPLETE CUTSCENE SYSTEM (MAINMENU -> CLEAR REUNION)
    // =========================================================================
    private void UpdateCutscenesGalleryBooth()
    {
        if (cutsceneSlots == null || cutsceneSlots.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            AdvanceCutsceneSlot(1);
            return;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            AdvanceCutsceneSlot(-1);
            return;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            ActivateCutsceneSlot(cutsceneCursor);
            return;
        }

        if (!cutsceneWaitingAdvance || !autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            AdvanceCutsceneSlot(1);
        }
    }

    private void AdvanceCutsceneSlot(int delta)
    {
        if (cutsceneSlots == null || cutsceneSlots.Length == 0) return;
        cutsceneCursor = ((cutsceneCursor + delta) % cutsceneSlots.Length + cutsceneSlots.Length) % cutsceneSlots.Length;
        ActivateCutsceneSlot(cutsceneCursor);
    }

    private void ActivateCutsceneSlot(int idx)
    {
        if (cutsceneSlots == null || idx < 0 || idx >= cutsceneSlots.Length) return;

        cutsceneWaitingAdvance = false;
        ClearDeadOrNullWolves(clearAll: true);
        ClearTrackedTempObjects();
        ClearFloatingScorePopups();

        for (int i = 0; i < cutsceneSlots.Length; i++)
        {
            var s = cutsceneSlots[i];
            if (s == null) continue;
            if (s.cutsceneController != null)
                s.cutsceneController.StopShowcaseCutscene();
            if (s.elevatorRope != null)
                s.elevatorRope.SetShowcaseAudioEnabled(false);
            if (s.stageRoot != null)
                s.stageRoot.SetActive(i == idx);
        }

        ShowcaseCutsceneSlot slot = cutsceneSlots[idx];
        if (slot == null) return;

        bool isReunion = slot.cutsceneKind == ShowcaseCutsceneKind.ClearReunion;
        if (slot.playerRef != null)
        {
            foreach (var sr in slot.playerRef.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr.gameObject.name != "HeldMeatVisual")
                {
                    if (isReunion) sr.gameObject.SetActive(true);
                    sr.enabled = isReunion;
                }
            }
        }
        if (slot.elevatorRope != null)
        {
            slot.elevatorRope.SetRopeVisible(isReunion);
        }

        ActiveThemeBannerText = string.IsNullOrEmpty(slot.detailSummary)
            ? slot.cutsceneTitle
            : $"{slot.cutsceneTitle}   |   {slot.detailSummary}";
        ActiveThemeBannerAccent = slot.themeAccent;
        LiveStatus = slot.cutsceneTitle;

        if (slot.cutsceneController != null && slot.stageRoot != null)
        {
            slot.cutsceneController.ConfigureForShowcaseBooth(
                slot.stageRoot.transform,
                slot.playerRef,
                slot.elevatorRope,
                slot.mainMenuRef,
                SoundEnabled);

            int capturedIdx = idx;
            slot.cutsceneController.PlayShowcaseCutscene(
                slot.cutsceneKind,
                slot.stageNumber,
                () => OnShowcaseCutsceneComplete(capturedIdx));
        }
        else
        {
            cutsceneWaitingAdvance = true;
            demoCycleTimer = Mathf.Max(0.4f, cutsceneInterludeDelay);
        }
    }

    private void OnShowcaseCutsceneComplete(int completedIdx)
    {
        if (completedIdx != cutsceneCursor) return;

        cutsceneWaitingAdvance = true;
        demoCycleTimer = Mathf.Max(0.35f, cutsceneInterludeDelay);

        if (cutsceneSlots != null && completedIdx >= 0 && completedIdx < cutsceneSlots.Length && cutsceneSlots[completedIdx] != null)
        {
            LiveStatus = autoFireLoop
                ? $"{cutsceneSlots[completedIdx].cutsceneTitle} (จบ — ไปคัทซีนถัดไป...)"
                : $"{cutsceneSlots[completedIdx].cutsceneTitle} (จบ — กด Space ถัดไป / R เล่นซ้ำ)";
        }
    }

    private void SpawnThemePreviewWolves(ShowcaseStageThemeSlot slot)
    {
        if (slot == null || slot.wolfTemplate == null || stageContentTransform == null) return;

        bool descending = slot.isDescendingStage;
        float baseStartX = Mathf.Max(slot.wolfSpawnLocalPos.x, -8.35f);
        float startY = slot.wolfSpawnLocalPos.y;
        int hp = descending ? 1 : 3;
        BalloonColorType c1 = descending ? BalloonColorType.PinkRed : BalloonColorType.LightBlue;
        BalloonColorType c2 = descending
            ? (slot.audioThemeIndex == 0 ? BalloonColorType.PinkRed : BalloonColorType.LightBlue)
            : BalloonColorType.LightBlue;

        float lane1X = -2.2f;
        float lane2X = -4.6f;
        if (slot.wolfLaneLocalX != null && slot.wolfLaneLocalX.Length > 0)
        {
            lane2X = slot.wolfLaneLocalX[Mathf.Min(1, slot.wolfLaneLocalX.Length - 1)];
            lane1X = slot.wolfLaneLocalX[Mathf.Min(3, slot.wolfLaneLocalX.Length - 1)];
            if (Mathf.Approximately(lane1X, lane2X) && slot.wolfLaneLocalX.Length > 1)
                lane1X = slot.wolfLaneLocalX[slot.wolfLaneLocalX.Length - 1];
        }

        SpawnFlowWolf(slot.wolfTemplate, baseStartX, startY, lane1X, descending, speed: 1.45f, hp: hp, c1);
        SpawnFlowWolf(slot.wolfTemplate, baseStartX - 1.35f, startY, lane2X, descending, speed: 1.35f, hp: hp, c2);
    }

    // =========================================================================
    // WEEK 10 BOOTHS : UI, SCORING & END SCREENS (6 SYSTEM BOOTHS)
    // =========================================================================

    private void UpdateUiMainMenuAttractBooth()
    {
        if (IsFocused)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) ||
                Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
            {
                ApplyMainMenuShowcaseState(mainMenuSelectedOpt == 0 ? 1 : 0, showBoard: false);
                if (SoundEnabled) AudioManager.Instance?.PlayButtonClick();
                demoCycleTimer = 2.6f;
                return;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ApplyMainMenuShowcaseState(mainMenuSelectedOpt, !mainMenuShowingBoard);
                if (SoundEnabled) AudioManager.Instance?.PlayButtonClick();
                demoCycleTimer = 2.6f;
                return;
            }
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            uiDemoPhase = (uiDemoPhase + 1) % 3;
            switch (uiDemoPhase)
            {
                case 0:
                    ApplyMainMenuShowcaseState(0, false);
                    demoCycleTimer = 1.9f;
                    break;
                case 1:
                    ApplyMainMenuShowcaseState(1, false);
                    if (SoundEnabled) AudioManager.Instance?.PlayButtonClick();
                    demoCycleTimer = 1.9f;
                    break;
                default:
                    ApplyMainMenuShowcaseState(0, true);
                    demoCycleTimer = 2.4f;
                    break;
            }
        }
    }

    private void ApplyMainMenuShowcaseState(int selectedOpt, bool showBoard)
    {
        mainMenuSelectedOpt = selectedOpt;
        mainMenuShowingBoard = showBoard;
        if (uiScreens == null) return;

        if (uiScreens.titlePanel != null) uiScreens.titlePanel.SetActive(!showBoard);
        if (uiScreens.leaderboardScreen != null) uiScreens.leaderboardScreen.SetActive(showBoard);

        if (showBoard)
        {
            RenderDemoLeaderboard();
            LiveStatus = "Attract Mode 8s -> Top 5 Leaderboard";
            return;
        }

        if (uiScreens.player1Text != null)
            uiScreens.player1Text.color = selectedOpt == 0 ? uiScreens.selectedColor : uiScreens.unselectedColor;
        if (uiScreens.player2Text != null)
            uiScreens.player2Text.color = selectedOpt == 1 ? uiScreens.selectedColor : uiScreens.unselectedColor;

        if (uiScreens.balloonCursor != null)
        {
            uiScreens.balloonCursor.gameObject.SetActive(true);
            var cursorImg = uiScreens.balloonCursor.GetComponent<UnityEngine.UI.Image>();
            if (cursorImg != null) cursorImg.enabled = true;
            TMP_Text targetTmp = selectedOpt == 0 ? uiScreens.player1Text : uiScreens.player2Text;
            if (targetTmp != null)
            {
                targetTmp.ForceMeshUpdate();
                float halfW = targetTmp.preferredWidth * 0.5f;
                uiScreens.balloonCursor.anchoredPosition = new Vector2(-halfW + uiScreens.balloonXOffset, targetTmp.rectTransform.anchoredPosition.y);
            }
        }

        LiveStatus = selectedOpt == 0 ? "Title UI: เลือก 1 PLAYER (Balloon Cursor)" : "Title UI: เลือก 2 PLAYERS (Shift / ↑↓)";
    }

    private void UpdateUiGameplayHudLiveBooth()
    {
        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            TriggerHudExtraLifeOrStageToggle();
            return;
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            uiDemoSubStep++;
            demoScore += (uiDemoSubStep % 3 == 0) ? 8000 : 1200;
            if (demoScore >= 75000)
            {
                demoScore = 1200;
                demoLives = GameConstants.StartingLives;
                demoExtraLifeIdx = 0;
            }
            CheckExtraLifeThresholdAward(null);

            demoRemainingWolves--;
            if (demoRemainingWolves <= 0)
            {
                demoRemainingWolves = 12;
                demoStage = demoStage == 1 ? 2 : (demoStage == 2 ? 4 : 1);
                demoCliffCount = 0;
            }
            else if (demoStage % 2 == 0)
            {
                demoCliffCount = (demoCliffCount + 1) % GameConstants.BoulderWolfThreshold;
            }

            RefreshUiHudDisplay();
            demoCycleTimer = 1.05f;
        }
    }

    private void TriggerHudExtraLifeOrStageToggle()
    {
        demoStage = (demoStage % 2 == 1) ? 2 : 1;
        demoCliffCount = demoStage % 2 == 0 ? 4 : 0;
        if (demoScore < GameConstants.ExtraLifeThresholds[0])
            demoScore = GameConstants.ExtraLifeThresholds[0];
        else if (demoScore < GameConstants.ExtraLifeThresholds[1])
            demoScore = GameConstants.ExtraLifeThresholds[1];
        else
        {
            demoScore = 1200;
            demoLives = GameConstants.StartingLives;
            demoExtraLifeIdx = 0;
        }
        CheckExtraLifeThresholdAward(null);
        RefreshUiHudDisplay();
    }

    private void RefreshUiHudDisplay()
    {
        if (demoScore > demoHighScore) demoHighScore = demoScore;
        if (uiHud == null) return;

        if (uiHud.scoreText != null) uiHud.scoreText.text = $"SCORE: {demoScore}";
        if (uiHud.highScoreText != null) uiHud.highScoreText.text = $"HIGH: {demoHighScore}";
        if (uiHud.stageText != null) uiHud.stageText.text = $"STAGE: {demoStage}";
        if (uiHud.remainingWolvesText != null)
        {
            uiHud.remainingWolvesText.text = uiHud.wolfIcon != null
                ? $": {demoRemainingWolves}"
                : $"WOLVES: {demoRemainingWolves}";
        }
        if (uiHud.wolfIcon != null) uiHud.wolfIcon.SetActive(true);

        bool showCliff = demoStage % 2 == 0;
        if (uiHud.cliffCounterPanel != null) uiHud.cliffCounterPanel.SetActive(showCliff);
        if (uiHud.cliffCounterText != null) uiHud.cliffCounterText.text = $"{demoCliffCount}/{GameConstants.BoulderWolfThreshold}";

        bool hasIcons = (uiHud.lifeIcons != null && uiHud.lifeIcons.Count > 0) || uiHud.livesContainer != null;
        if (uiHud.livesText != null)
        {
            uiHud.livesText.gameObject.SetActive(!hasIcons);
            if (!hasIcons) uiHud.livesText.text = $"LIVES: {demoLives}";
        }
        if (hasIcons && uiHud.lifeIcons != null)
        {
            while (uiHud.lifeIcons.Count < demoLives && (uiHud.lifeIconPrefab != null || (uiHud.lifeIcons.Count > 0 && uiHud.lifeIcons[0] != null)))
            {
                GameObject tpl = uiHud.lifeIconPrefab != null ? uiHud.lifeIconPrefab : uiHud.lifeIcons[0];
                Transform p = uiHud.livesContainer != null ? uiHud.livesContainer : tpl.transform.parent;
                GameObject extraIcon = Instantiate(tpl, p);
                extraIcon.name = $"LifeIcon_{uiHud.lifeIcons.Count + 1}";
                uiHud.lifeIcons.Add(extraIcon);
            }
            for (int i = 0; i < uiHud.lifeIcons.Count; i++)
            {
                if (uiHud.lifeIcons[i] != null) uiHud.lifeIcons[i].SetActive(i < demoLives);
            }
        }

        LiveStatus = $"STAGE {demoStage} | SCORE {demoScore:N0} | LIVES {demoLives}" + (showCliff ? $" | Cliff {demoCliffCount}/6" : "");
    }

    private void CheckExtraLifeThresholdAward(Vector3? popupWorldPos)
    {
        while (demoExtraLifeIdx < GameConstants.ExtraLifeThresholds.Length &&
               demoScore >= GameConstants.ExtraLifeThresholds[demoExtraLifeIdx])
        {
            demoLives++;
            demoExtraLifeIdx++;
            if (SoundEnabled) AudioManager.Instance?.PlayExtraLife();
            if (popupWorldPos.HasValue)
                SpawnFloatingScorePopup("1-UP!", popupWorldPos.Value + new Vector3(0f, 0.35f, 0f), new Color(0.32f, 1f, 0.45f, 1f), 1.35f);
        }
    }

    private void UpdateScoreAndComboSystemBooth()
    {
        TickShootAnimReset();
        UpdateFloatingScorePopups();
        MonitorScoreWolvesAndPopups();

        if (actorTransform != null)
            StepPingPongElevator(-0.45f, +0.95f, moveSpeed * 0.42f, 0.25f);

        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            TriggerScoreComboWave();
            return;
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            TriggerScoreComboWave();
            demoCycleTimer = scoreLastWasMeat ? 2.85f : 1.75f;
        }
    }

    private void TriggerScoreComboWave()
    {
        scoreLastWasMeat = !scoreLastWasMeat;
        scoreComboChain = 0;

        if (scoreLastWasMeat)
        {
            SpawnScoreDemoWolves(withMeatComboFormation: true);
            LaunchMeatThrowImmediate();
            LiveStatus = "Meat Combo (400 -> 800 -> 1600!)";
        }
        else
        {
            SpawnScoreDemoWolves(withMeatComboFormation: false);
            TryShootDemoArrow(float.NaN);
            LiveStatus = "Balloon Pop (+200) | 1-Up @ 30k / 70k";
        }
    }

    private void SpawnScoreDemoWolves(bool withMeatComboFormation)
    {
        ClearDeadOrNullWolves(clearAll: true);
        trackedWolfWasTarget.Clear();
        trackedWolfLastPos.Clear();
        if (wolfTemplate == null || actorTransform == null) return;

        float baseX = actorTransform.localPosition.x;
        float baseY = actorTransform.localPosition.y;

        if (withMeatComboFormation)
        {
            SpawnWolfAtLocal(new Vector3(baseX - 2.55f, baseY - 0.75f, 0f), withShield: false);
            SpawnWolfAtLocal(new Vector3(baseX - 3.65f, baseY - 1.65f, 0f), withShield: false);
            SpawnWolfAtLocal(new Vector3(baseX - 4.75f, baseY - 2.45f, 0f), withShield: false);
        }
        else
        {
            SpawnWolfAtLocal(new Vector3(baseX - 2.85f, baseY + 0.05f, 0f), withShield: false);
            SpawnWolfAtLocal(new Vector3(baseX - 4.85f, baseY - 0.60f, 0f), withShield: false);
        }

        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            var w = activeDemoWolves[i];
            trackedWolfWasTarget.Add(w != null && w.IsActiveTarget);
            trackedWolfLastPos.Add(w != null ? w.transform.position : actorTransform.position);
        }
    }

    private void MonitorScoreWolvesAndPopups()
    {
        for (int i = 0; i < activeDemoWolves.Count; i++)
        {
            Wolf w = activeDemoWolves[i];
            if (i >= trackedWolfWasTarget.Count)
            {
                trackedWolfWasTarget.Add(w != null && w.IsActiveTarget);
                trackedWolfLastPos.Add(w != null ? w.transform.position : Vector3.zero);
                continue;
            }

            if (w != null && w.IsActiveTarget)
            {
                trackedWolfWasTarget[i] = true;
                trackedWolfLastPos[i] = w.transform.position;
            }
            else if (trackedWolfWasTarget[i])
            {
                trackedWolfWasTarget[i] = false;
                Vector3 hitWorld = trackedWolfLastPos[i];
                int pts;
                Color popCol;
                if (scoreLastWasMeat)
                {
                    pts = GameConstants.ScoreMeatComboBase * (1 << Mathf.Min(scoreComboChain, 4));
                    scoreComboChain++;
                    popCol = new Color(1f, 0.72f, 0.16f, 1f);
                }
                else
                {
                    pts = GameConstants.ScoreBalloonPop;
                    popCol = new Color(1f, 0.96f, 0.35f, 1f);
                }

                demoScore += pts;
                if (demoScore >= 99000)
                {
                    demoScore = 28600;
                    demoLives = GameConstants.StartingLives;
                    demoExtraLifeIdx = 0;
                }
                CheckExtraLifeThresholdAward(hitWorld);
                SpawnFloatingScorePopup($"+{pts}", hitWorld, popCol, 1.0f);
                RefreshUiHudDisplay();
            }
        }
    }

    private void SpawnFloatingScorePopup(string text, Vector3 worldPos, Color col, float scaleMult)
    {
        if (worldUiCanvas == null) return;

        Transform clipParent = worldUiCanvas.transform.Find("[BoothUiClipRect]");
        Transform popupParent = clipParent != null ? clipParent : worldUiCanvas.transform;

        var obj = new GameObject("FloatingScorePopup", typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(popupParent, false);
        var rt = obj.GetComponent<RectTransform>();
        Vector3 localInCanvas = popupParent.InverseTransformPoint(worldPos);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(280f, 80f);
        rt.localPosition = new Vector3(localInCanvas.x, localInCanvas.y, 0f);
        rt.localScale = Vector3.one * scaleMult;

        var tmp = obj.GetComponent<TextMeshProUGUI>();
        if (uiPopupFont != null) tmp.font = uiPopupFont;
        if (uiPopupFontMaterial != null) tmp.fontSharedMaterial = uiPopupFontMaterial;
        tmp.text = text;
        tmp.fontSize = 54f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = col;
        tmp.raycastTarget = false;

        activeFloatingPopups.Add(new FloatingPopupEntry
        {
            obj = obj,
            tmp = tmp,
            rt = rt,
            startLocalPos = rt.localPosition,
            elapsed = 0f,
            duration = 0.95f,
            baseColor = col
        });
    }

    private void UpdateFloatingScorePopups()
    {
        for (int i = activeFloatingPopups.Count - 1; i >= 0; i--)
        {
            FloatingPopupEntry e = activeFloatingPopups[i];
            if (e.obj == null)
            {
                activeFloatingPopups.RemoveAt(i);
                continue;
            }
            e.elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(e.elapsed / e.duration);
            if (e.rt != null)
                e.rt.localPosition = e.startLocalPos + new Vector3(0f, t * 145f, 0f);
            if (e.tmp != null)
            {
                Color c = e.baseColor;
                c.a = 1f - Mathf.SmoothStep(0.45f, 1f, t);
                e.tmp.color = c;
            }
            if (t >= 1f)
            {
                Destroy(e.obj);
                activeFloatingPopups.RemoveAt(i);
            }
            else
            {
                activeFloatingPopups[i] = e;
            }
        }
    }

    private void UpdateUiStageClearBonusBooth()
    {
        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            uiDemoPhase = (uiDemoPhase + 1) % 4;
            ApplyStageClearBonusPhase(uiDemoPhase);
            demoCycleTimer = 2.3f;
            return;
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            uiDemoPhase = (uiDemoPhase + 1) % 4;
            ApplyStageClearBonusPhase(uiDemoPhase);
            demoCycleTimer = 2.15f;
        }
    }

    private void ApplyStageClearBonusPhase(int phase)
    {
        if (uiScreens == null) return;

        bool showClear = phase == 0;
        bool showBonusPanel = phase == 1 && uiScreens.bonusResultPanel != null;
        bool showOverlay = phase >= 1 && !showBonusPanel;

        if (uiScreens.stageClearScreen != null) uiScreens.stageClearScreen.SetActive(showClear);
        if (uiScreens.bonusResultPanel != null) uiScreens.bonusResultPanel.SetActive(showBonusPanel);
        if (uiScreens.bonusTransitionOverlay != null) uiScreens.bonusTransitionOverlay.SetActive(showOverlay);

        if (uiHud != null && uiHud.stageText != null)
            uiHud.stageText.text = phase == 0 ? "STAGE: 2" : (phase <= 2 ? "BONUS STAGE" : "STAGE: 5");
        if (uiHud != null && uiHud.remainingWolvesText != null)
            uiHud.remainingWolvesText.text = phase == 0 ? ": 0" : "BONUS TIME!";

        if (uiScreens.bonusTransitionLineText != null)
        {
            switch (phase)
            {
                case 1:
                    uiScreens.bonusTransitionLineText.text = "BONUS TIME!\nCHAIN 100 -> 8000 PT";
                    break;
                case 2:
                    uiScreens.bonusTransitionLineText.text = "PERFECT BONUS 10000 PT";
                    break;
                case 3:
                    uiScreens.bonusTransitionLineText.text = "STAGE 5";
                    break;
            }
        }

        LiveStatus = phase switch
        {
            0 => "Stage Clear Screen (2s -> AdvanceStage)",
            1 => "Bonus HUD & Nakamoto Chain (100->8,000)",
            2 => "NES Gold Transition: PERFECT 10,000 PT",
            _ => "Stage Advance Banner: STAGE 5"
        };
    }

    private void UpdateUiGameOverFlowBooth()
    {
        if (IsFocused && Input.GetKeyDown(KeyCode.Space))
        {
            uiDemoPhase = (uiDemoPhase + 1) % 3;
            ApplyGameOverPhase(uiDemoPhase);
            demoCycleTimer = 1.9f;
            return;
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (demoCycleTimer <= 0f)
        {
            uiDemoPhase = (uiDemoPhase + 1) % 3;
            ApplyGameOverPhase(uiDemoPhase);
            demoCycleTimer = uiDemoPhase == 0 ? 1.25f : (uiDemoPhase == 1 ? 2.35f : 1.75f);
        }
    }

    private void ApplyGameOverPhase(int phase)
    {
        if (actorTransform != null) actorTransform.gameObject.SetActive(phase == 0);
        if (simpleVerticalRope != null) simpleVerticalRope.enabled = (phase == 0);

        if (phase == 0 && mamaAnimator != null && !string.IsNullOrEmpty(deadAnimName))
            mamaAnimator.Play(deadAnimName, 0, 0f);

        if (uiScreens != null)
        {
            if (uiScreens.gameOverScreen != null) uiScreens.gameOverScreen.SetActive(phase >= 1);
            if (uiScreens.gameOverFlowHintText != null)
            {
                uiScreens.gameOverFlowHintText.gameObject.SetActive(phase >= 1);
                uiScreens.gameOverFlowHintText.text = phase == 1
                    ? "Famicom CleanUp -> Game Over (4.0s)"
                    : "IsTopScore() == True -> NameEntry (ช่อง 6)";
            }
        }

        LiveStatus = phase switch
        {
            0 => "Player Dead -> CleanUpSceneForGameOver()",
            1 => "GameOver Screen Active (เคลียร์ศัตรูเกลี้ยง)",
            _ => "Check IsTopScore() -> NameEntry / MainMenu"
        };
    }

    private void UpdateUiNameEntryAndBoardBooth()
    {
        if (IsFocused)
        {
            if (uiDemoPhase == 0)
            {
                if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                {
                    nameLetterSelection = (nameLetterSelection - 1 + NameEntryAlphabet.Length) % NameEntryAlphabet.Length;
                    nameCharsBuffer[nameSlotCursor] = NameEntryAlphabet[nameLetterSelection];
                    RefreshNameEntryDisplay(highlightActive: true);
                    if (SoundEnabled) AudioManager.Instance?.PlayButtonClick();
                    demoCycleTimer = 1.2f;
                    return;
                }
                if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                {
                    nameLetterSelection = (nameLetterSelection + 1) % NameEntryAlphabet.Length;
                    nameCharsBuffer[nameSlotCursor] = NameEntryAlphabet[nameLetterSelection];
                    RefreshNameEntryDisplay(highlightActive: true);
                    if (SoundEnabled) AudioManager.Instance?.PlayButtonClick();
                    demoCycleTimer = 1.2f;
                    return;
                }
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    ConfirmNameEntrySlotManual();
                    return;
                }
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                StartNameEntryPhase(resetPreset: true);
                return;
            }
        }

        if (!autoFireLoop) return;

        demoCycleTimer -= Time.deltaTime;
        if (uiDemoPhase == 0)
        {
            // กระพริบช่องที่กำลังกรอกเล็กน้อย
            RefreshNameEntryDisplay(highlightActive: Mathf.Repeat(Time.time * 4f, 1f) > 0.35f);

            if (demoCycleTimer <= 0f)
            {
                string targetWord = samplePresetNames[samplePresetIndex % samplePresetNames.Length];
                char goalChar = targetWord[Mathf.Clamp(nameSlotCursor, 0, targetWord.Length - 1)];

                if (nameCharsBuffer[nameSlotCursor] != goalChar)
                {
                    int curIdx = NameEntryAlphabet.IndexOf(nameCharsBuffer[nameSlotCursor]);
                    int goalIdx = NameEntryAlphabet.IndexOf(goalChar);
                    int nextIdx = (curIdx + (goalIdx > curIdx ? 1 : -1) + NameEntryAlphabet.Length) % NameEntryAlphabet.Length;
                    // ข้ามช่วงเร็วขึ้นเพื่อไม่ให้นานเกินไป
                    if (Mathf.Abs(goalIdx - curIdx) > 3) nextIdx = (curIdx + 3) % NameEntryAlphabet.Length;
                    nameLetterSelection = nextIdx;
                    nameCharsBuffer[nameSlotCursor] = NameEntryAlphabet[nextIdx];
                    if (SoundEnabled) AudioManager.Instance?.PlayButtonClick();
                    demoCycleTimer = 0.22f;
                }
                else
                {
                    ConfirmNameEntrySlotAuto();
                }
            }
        }
        else if (demoCycleTimer <= 0f)
        {
            StartNameEntryPhase(resetPreset: true);
        }
    }

    private void StartNameEntryPhase(bool resetPreset)
    {
        uiDemoPhase = 0;
        nameSlotCursor = 0;
        nameLetterSelection = 0;
        nameCharsBuffer[0] = 'A';
        nameCharsBuffer[1] = '_';
        nameCharsBuffer[2] = '_';
        if (resetPreset) samplePresetIndex = (samplePresetIndex + 1) % samplePresetNames.Length;

        if (uiScreens != null)
        {
            if (uiScreens.nameEntryScreen != null) uiScreens.nameEntryScreen.SetActive(true);
            if (uiScreens.leaderboardScreen != null) uiScreens.leaderboardScreen.SetActive(false);
        }
        RefreshNameEntryDisplay(highlightActive: true);
        demoCycleTimer = 0.45f;
        LiveStatus = "NameEntry: กด ↑↓ เลือก A-Z / Space ยืนยัน";
    }

    private void ConfirmNameEntrySlotManual()
    {
        if (SoundEnabled) AudioManager.Instance?.PlayArrowFire();
        nameSlotCursor++;
        if (nameSlotCursor >= 3)
        {
            SubmitDemoNameToLeaderboard();
        }
        else
        {
            nameLetterSelection = 0;
            nameCharsBuffer[nameSlotCursor] = NameEntryAlphabet[0];
            RefreshNameEntryDisplay(highlightActive: true);
            demoCycleTimer = 1.2f;
        }
    }

    private void ConfirmNameEntrySlotAuto()
    {
        if (SoundEnabled) AudioManager.Instance?.PlayArrowFire();
        nameSlotCursor++;
        if (nameSlotCursor >= 3)
        {
            SubmitDemoNameToLeaderboard();
        }
        else
        {
            nameLetterSelection = 0;
            nameCharsBuffer[nameSlotCursor] = NameEntryAlphabet[0];
            RefreshNameEntryDisplay(highlightActive: true);
            demoCycleTimer = 0.35f;
        }
    }

    private void SubmitDemoNameToLeaderboard()
    {
        string finalName = new string(nameCharsBuffer);
        int submittedScore = 22500 + (samplePresetIndex * 1600);
        int submittedStage = 4 + (samplePresetIndex % 3);

        var existing = demoLeaderboardEntries.Find(e => e.playerName == finalName);
        if (existing != null)
        {
            if (submittedScore > existing.score)
            {
                existing.score = submittedScore;
                existing.stage = submittedStage;
            }
        }
        else
        {
            demoLeaderboardEntries.Add(new HighScoreEntry { playerName = finalName, score = submittedScore, stage = submittedStage });
        }
        demoLeaderboardEntries.Sort((a, b) => b.score.CompareTo(a.score));
        if (demoLeaderboardEntries.Count > 5)
            demoLeaderboardEntries.RemoveRange(5, demoLeaderboardEntries.Count - 5);

        uiDemoPhase = 1;
        if (uiScreens != null)
        {
            if (uiScreens.nameEntryScreen != null) uiScreens.nameEntryScreen.SetActive(false);
            if (uiScreens.leaderboardScreen != null) uiScreens.leaderboardScreen.SetActive(true);
        }
        RenderDemoLeaderboard();
        demoCycleTimer = 3.2f;
        LiveStatus = $"Saved Top 5: {finalName} ({submittedScore:N0} | STAGE {submittedStage})";
    }

    private void RefreshNameEntryDisplay(bool highlightActive)
    {
        if (uiScreens == null || uiScreens.nameCharTexts == null) return;
        for (int i = 0; i < uiScreens.nameCharTexts.Length && i < 3; i++)
        {
            var t = uiScreens.nameCharTexts[i];
            if (t == null) continue;
            t.text = nameCharsBuffer[i].ToString();
            t.color = (i == nameSlotCursor && highlightActive) ? Color.yellow : Color.white;
        }
    }

    private void InitDemoLeaderboardData()
    {
        if (demoLeaderboardEntries.Count > 0) return;
        demoLeaderboardEntries.Add(new HighScoreEntry { playerName = "KON", score = 20000, stage = 5 });
        demoLeaderboardEntries.Add(new HighScoreEntry { playerName = "AMI", score = 15000, stage = 4 });
        demoLeaderboardEntries.Add(new HighScoreEntry { playerName = "POO", score = 10000, stage = 3 });
        demoLeaderboardEntries.Add(new HighScoreEntry { playerName = "YAN", score = 5000, stage = 2 });
        demoLeaderboardEntries.Add(new HighScoreEntry { playerName = "PIG", score = 2000, stage = 1 });
    }

    private void RenderDemoLeaderboard()
    {
        if (uiScreens == null) return;
        InitDemoLeaderboardData();

        for (int i = 0; i < 5; i++)
        {
            string suffix = i == 0 ? "ST" : i == 1 ? "ND" : i == 2 ? "RD" : "TH";
            if (uiScreens.rankTexts != null && uiScreens.rankTexts.Length > i && uiScreens.rankTexts[i] != null)
                uiScreens.rankTexts[i].text = (i + 1) + suffix;

            bool hasEntry = i < demoLeaderboardEntries.Count;
            if (uiScreens.scoreTexts != null && uiScreens.scoreTexts.Length > i && uiScreens.scoreTexts[i] != null)
                uiScreens.scoreTexts[i].text = hasEntry ? demoLeaderboardEntries[i].score.ToString("D0") : "";
            if (uiScreens.nameTexts != null && uiScreens.nameTexts.Length > i && uiScreens.nameTexts[i] != null)
                uiScreens.nameTexts[i].text = hasEntry ? demoLeaderboardEntries[i].playerName : "";
            if (uiScreens.stageTexts != null && uiScreens.stageTexts.Length > i && uiScreens.stageTexts[i] != null)
                uiScreens.stageTexts[i].text = hasEntry ? ("STAGE " + demoLeaderboardEntries[i].stage) : "";
        }
    }

    private void ClearFloatingScorePopups()
    {
        for (int i = 0; i < activeFloatingPopups.Count; i++)
        {
            if (activeFloatingPopups[i].obj != null)
                Destroy(activeFloatingPopups[i].obj);
        }
        activeFloatingPopups.Clear();
    }

    private void OnDestroy()
    {
        for (int i = 0; i < trackedBoothArrows.Count; i++)
        {
            if (trackedBoothArrows[i] != null)
                Destroy(trackedBoothArrows[i].gameObject);
        }
        trackedBoothArrows.Clear();

        ClearTrackedTempObjects();
        ClearFloatingScorePopups();

        for (int i = 0; i < trackedBoothFruits.Count; i++)
        {
            if (trackedBoothFruits[i] != null)
                Destroy(trackedBoothFruits[i].gameObject);
        }
        trackedBoothFruits.Clear();

        ClearDeadOrNullWolves(clearAll: true);
    }
}
