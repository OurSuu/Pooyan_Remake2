using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public enum PresentationWeekId
{
    Week01_MainMenu_CoreLoop = 1,
    Week02_MamaPig_Rope_Arrow = 2,
    Week03_Meat_Armor_ArrowDeflect = 3,
    Week04_Wolves_Patterns_Parity = 4,
    Week05_Balloon_Shield_Ladder_Boulder = 5,
    Week06_BossSystems_Scaling = 6,
    Week07_BonusStages = 7,
    Week08_Theme_Autumn_Spring = 8,
    Week09_Theme_Winter_Rainy_Summer = 9,
    Week10_InScene_Cutscenes = 10,
    Week11_ProceduralDSP_SpatialAudio = 11,
    Week12_PortfolioShowcase = 12,
    Week13_Polish_Balance = 13
}

/// <summary>
/// แถบการ์ดสไตล์การ์ตูน (Matcha Squishy SDF) สำหรับนำเสนอผลงานประจำสัปดาห์ Week 1–13
/// พร้อมปุ่มทดลองระบบจริงในแต่ละสัปดาห์ โดยไม่ปรับเปลี่ยนตำแหน่ง ตัวละคร หรือ Animation ของฉากเกมจริง
/// </summary>
public class WeekPresentationController : MonoBehaviour
{
    [Header("Week Identity")]
    public PresentationWeekId weekId = PresentationWeekId.Week01_MainMenu_CoreLoop;
    public string weekTitle = "WEEK 01 — Project Setup, Core Loop & MainMenu";

    [Header("Theme & Typography")]
    public TMP_FontAsset cartoonFont;
    public Color headerAccentColor = new Color(0.95f, 0.39f, 0.54f, 1f);
    public bool startMinimized = false;

    [Header("Role Summary")]
    [TextArea(2, 4)]
    public string programmerNotes;
    [TextArea(2, 4)]
    public string soundNotes;
    [TextArea(2, 4)]
    public string vfxNotes;

    [Header("Live Demo Guide")]
    [TextArea(2, 4)]
    public string controlsHint;

    [Header("HUD Display")]
    [SerializeField] private bool showOverlay = true;
    [SerializeField] private KeyCode toggleKey = KeyCode.H;

    // Runtime UI refs
    private GameObject canvasRoot;
    private GameObject cardRootObj;
    private GameObject miniPillObj;
    private TextMeshProUGUI liveTelemetryText;
    private Texture2D roundedTex;
    private Sprite roundedSprite;
    private bool didSpawnEventSystem;
    private GameObject spawnedEventSystemObj;
    private TMP_FontAsset runtimeThaiFallback;

    // Palette สไตล์การ์ตูนคอนทราสต์สูง (ไม่กลืนกับฉากหลังมืดหรือสว่าง)
    private static readonly Color ColOutline = new Color(0.23f, 0.13f, 0.09f, 1f);
    private static readonly Color ColCreamCard = new Color(1.00f, 0.97f, 0.90f, 0.99f);
    private static readonly Color ColDarkCocoa = new Color(0.22f, 0.13f, 0.09f, 1f);

    private static readonly Color ColProgPill = new Color(0.18f, 0.58f, 0.94f, 1f);
    private static readonly Color ColProgBox = new Color(0.89f, 0.95f, 1.00f, 1f);

    private static readonly Color ColSoundPill = new Color(0.16f, 0.70f, 0.44f, 1f);
    private static readonly Color ColSoundBox = new Color(0.89f, 0.98f, 0.92f, 1f);

    private static readonly Color ColVfxPill = new Color(0.95f, 0.47f, 0.22f, 1f);
    private static readonly Color ColVfxBox = new Color(1.00f, 0.93f, 0.86f, 1f);

    private static readonly Color ColDemoPill = new Color(0.90f, 0.60f, 0.10f, 1f);
    private static readonly Color ColDemoBox = new Color(1.00f, 0.95f, 0.78f, 1f);

    private void Awake()
    {
        if (startMinimized) showOverlay = false;
        ApplyImmediateWeekScope();
    }

    private void Start()
    {
        EnsureCartoonFont();
        EnsureEventSystem();
        BuildCartoonCanvasUI();
        RefreshOverlayVisibility();
        StartCoroutine(ApplyDelayedWeekScopeRoutine());
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            showOverlay = !showOverlay;
            RefreshOverlayVisibility();
        }

        UpdateLiveTelemetry();
    }

    private void OnDestroy()
    {
        if (runtimeThaiFallback != null)
        {
            if (cartoonFont != null && cartoonFont.fallbackFontAssetTable != null)
            {
                cartoonFont.fallbackFontAssetTable.Remove(runtimeThaiFallback);
            }
            Destroy(runtimeThaiFallback);
        }
        if (roundedSprite != null) Destroy(roundedSprite);
        if (roundedTex != null) Destroy(roundedTex);
        if (didSpawnEventSystem && spawnedEventSystemObj != null) Destroy(spawnedEventSystemObj);
    }

    private void ApplyImmediateWeekScope()
    {
        // เฉพาะ Week 10 (Cutscenes) และ Week 13 (Final Polish) ที่เปิด Cutscene ต้นฉากให้เล่นอัตโนมัติ
        bool keepCutscenes = weekId == PresentationWeekId.Week10_InScene_Cutscenes
                          || weekId == PresentationWeekId.Week13_Polish_Balance;

        if (!keepCutscenes)
        {
            var cutscene = FindFirstObjectByType<StageCutsceneController>(FindObjectsInactive.Include);
            if (cutscene != null)
            {
                cutscene.enableCutscenes = false;
                cutscene.playMainMenuLoop = false;
                cutscene.enabled = false;
            }
        }
    }

    private IEnumerator ApplyDelayedWeekScopeRoutine()
    {
        // รอ 1 เฟรมให้ StageFlowController / GameManager.StartGame() เซ็ตอัพฉากเสร็จสมบูรณ์ก่อน
        yield return null;

        var spawner = FindFirstObjectByType<WolfSpawner>();
        var player = PlayerController.Instance != null ? PlayerController.Instance : FindFirstObjectByType<PlayerController>();

        switch (weekId)
        {
            case PresentationWeekId.Week02_MamaPig_Rope_Arrow:
                if (spawner != null) spawner.StopAllSpawning();
                FindFirstObjectByType<StageFlowController>()?.ClearAllEntities();
                if (player != null) player.SetMeatAvailable(false);
                break;

            case PresentationWeekId.Week03_Meat_Armor_ArrowDeflect:
                if (spawner != null)
                {
                    spawner.useDebugFormations = true;
                    spawner.allowSingle = true;
                    spawner.allowDoubleSameLane = false;
                    spawner.allowDiagonal = false;
                    spawner.allowHorizontal = false;
                    spawner.useDebugPatterns = true;
                    spawner.allowNormalWolf = false;
                    spawner.allowShieldWolf = true;
                    spawner.allowRockWolf = true;
                    spawner.allowShieldAndRockWolf = true;
                }
                if (player != null) player.SetMeatAvailable(true);
                break;

            case PresentationWeekId.Week04_Wolves_Patterns_Parity:
                if (spawner != null)
                {
                    spawner.useDebugFormations = false;
                    spawner.allowSingle = true;
                    spawner.allowDoubleSameLane = true;
                    spawner.allowDiagonal = true;
                    spawner.allowHorizontal = true;
                    spawner.useDebugPatterns = true;
                    spawner.allowNormalWolf = true;
                    spawner.allowShieldWolf = false;
                    spawner.allowRockWolf = false;
                    spawner.allowShieldAndRockWolf = false;
                }
                break;

            case PresentationWeekId.Week06_BossSystems_Scaling:
                // ลดโควต้าด่านทดสอบเหลือ 4 ตัว (ยิง 3 ตัว -> BossWolf ออกทันที)
                WolfTracker.Instance?.BeginStage(4);
                break;
        }
    }

    private void EnsureCartoonFont()
    {
        if (cartoonFont == null)
        {
            foreach (var f in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (f != null && f.name.IndexOf("Matcha", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    cartoonFont = f;
                    break;
                }
            }
        }

        if (cartoonFont == null)
        {
            var existingTmp = FindFirstObjectByType<TextMeshProUGUI>(FindObjectsInactive.Include);
            if (existingTmp != null && existingTmp.font != null)
            {
                cartoonFont = existingTmp.font;
            }
        }

        if (cartoonFont == null)
        {
            cartoonFont = TMP_Settings.defaultFontAsset;
        }

        EnsureThaiFallbackForFont(cartoonFont);
    }

    private void EnsureThaiFallbackForFont(TMP_FontAsset targetFont)
    {
        if (targetFont == null) return;
        if (targetFont.HasCharacter('\u0E01', searchFallbacks: true, tryAddCharacter: true)) return;

        // 1. ค้นหาจาก Existing Loaded TMP Font Assets ก่อน
        foreach (var existing in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
        {
            if (existing != null && existing != targetFont && existing.HasCharacter('\u0E01', searchFallbacks: false, tryAddCharacter: true))
            {
                AddFallbackFont(targetFont, existing);
                return;
            }
        }

        // 2. สร้าง DynamicOS Thai Fallback (รองรับฟอนต์ภาษาไทยน่ารัก/อ่านง่ายบน Windows อัตโนมัติ)
        (string family, string style)[] candidates =
        {
            ("Mali", "Bold"),
            ("Mali", "SemiBold"),
            ("Mali", "Regular"),
            ("Prompt", "Medium"),
            ("Prompt", "Regular"),
            ("Kanit", "Medium"),
            ("Kanit", "Regular"),
            ("Noto Sans Thai", "SemiBold"),
            ("Noto Sans Thai", "Regular"),
            ("Leelawadee UI", "Bold"),
            ("Leelawadee UI", "Regular"),
            ("Tahoma", "Bold"),
            ("Tahoma", "Regular")
        };

        foreach (var (family, style) in candidates)
        {
            TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(family, style, 64);
            if (TryAttachCreatedThaiFallback(targetFont, created)) return;
        }

        // 3. Fallback สแกนไฟล์ฟอนต์จาก OS โดยตรง
        string[] keywords = { "mali", "prompt", "kanit", "leelauib", "leelawui", "tahomabd", "tahoma", "sarabun", "thai" };
        string[] osPaths = Font.GetPathsToOSFonts();
        if (osPaths != null)
        {
            foreach (string kw in keywords)
            {
                foreach (string p in osPaths)
                {
                    if (string.IsNullOrEmpty(p)) continue;
                    if (p.IndexOf(kw, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (!p.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) && !p.EndsWith(".otf", StringComparison.OrdinalIgnoreCase)) continue;

                    TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(p, 0, 64, 9, GlyphRenderMode.SDFAA, 1024, 1024);
                    if (TryAttachCreatedThaiFallback(targetFont, created)) return;
                }
            }
        }
    }

    private bool TryAttachCreatedThaiFallback(TMP_FontAsset targetFont, TMP_FontAsset candidate)
    {
        if (candidate == null) return false;
        if (candidate.HasCharacter('\u0E01', searchFallbacks: false, tryAddCharacter: true))
        {
            runtimeThaiFallback = candidate;
            AddFallbackFont(targetFont, candidate);
            return true;
        }
        Destroy(candidate);
        return false;
    }

    private static void AddFallbackFont(TMP_FontAsset targetFont, TMP_FontAsset fallback)
    {
        if (targetFont == null || fallback == null) return;
        if (targetFont.fallbackFontAssetTable == null)
            targetFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
        if (!targetFont.fallbackFontAssetTable.Contains(fallback))
            targetFont.fallbackFontAssetTable.Add(fallback);
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include) != null) return;

        spawnedEventSystemObj = new GameObject("[WeekPresentationEventSystem]");
        spawnedEventSystemObj.AddComponent<EventSystem>();
        Type inputSysModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSysModuleType != null)
            spawnedEventSystemObj.AddComponent(inputSysModuleType);
        else
            spawnedEventSystemObj.AddComponent<StandaloneInputModule>();
        didSpawnEventSystem = true;
    }

    private void CreateRoundedSprite()
    {
        if (roundedSprite != null) return;

        const int size = 64;
        const float radius = 16f;
        roundedTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        float half = size * 0.5f;
        float innerHalf = half - radius;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs((x + 0.5f) - half) - innerHalf);
                float dy = Mathf.Max(0f, Mathf.Abs((y + 0.5f) - half) - innerHalf);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radius + 0.5f - dist);
                roundedTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        roundedTex.Apply();

        roundedSprite = Sprite.Create(
            roundedTex,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(18f, 18f, 18f, 18f));
    }

    private void BuildCartoonCanvasUI()
    {
        CreateRoundedSprite();

        canvasRoot = new GameObject("[WeekPresentationCanvas]");
        canvasRoot.transform.SetParent(transform, false);

        var canvas = canvasRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        var scaler = canvasRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasRoot.AddComponent<GraphicRaycaster>();

        // 1. Mini Toggle Pill (แสดงตอนกดซ่อนการ์ด)
        miniPillObj = CreateRoundedPanel(canvasRoot.transform, "MiniShowPill", ColOutline, new Vector2(210f, 44f));
        var miniRt = miniPillObj.GetComponent<RectTransform>();
        miniRt.anchorMin = new Vector2(1f, 1f);
        miniRt.anchorMax = new Vector2(1f, 1f);
        miniRt.pivot = new Vector2(1f, 1f);
        miniRt.anchoredPosition = new Vector2(-18f, -18f);

        GameObject miniInner = CreateRoundedPanel(miniPillObj.transform, "MiniInner", headerAccentColor, Vector2.zero);
        StretchFill(miniInner.GetComponent<RectTransform>(), 3f);
        var miniBtn = miniPillObj.AddComponent<Button>();
        miniBtn.onClick.AddListener(() =>
        {
            showOverlay = true;
            RefreshOverlayVisibility();
        });
        var miniTmp = CreateTmpText(miniInner.transform, $"Week {(int)weekId:00} Info [{toggleKey}]", 20f, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: true);
        StretchFill(miniTmp.rectTransform, 4f);

        // 2. Main Cartoon Card (กรอบน้ำตาลเข้ม + พื้นครีมอุ่น ไม่กลืนกับฉากหลัง)
        cardRootObj = CreateRoundedPanel(canvasRoot.transform, "CartoonCardOutline", ColOutline, new Vector2(510f, 100f));
        var cardRt = cardRootObj.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(1f, 1f);
        cardRt.anchorMax = new Vector2(1f, 1f);
        cardRt.pivot = new Vector2(1f, 1f);
        cardRt.anchoredPosition = new Vector2(-18f, -18f);

        var outerVlg = cardRootObj.AddComponent<VerticalLayoutGroup>();
        outerVlg.padding = new RectOffset(5, 5, 5, 5);
        outerVlg.childControlWidth = true;
        outerVlg.childControlHeight = true;
        outerVlg.childForceExpandWidth = true;
        outerVlg.childForceExpandHeight = false;

        var outerFitter = cardRootObj.AddComponent<ContentSizeFitter>();
        outerFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        outerFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject creamBody = CreateRoundedPanel(cardRootObj.transform, "CreamBody", ColCreamCard, Vector2.zero);
        var bodyVlg = creamBody.AddComponent<VerticalLayoutGroup>();
        bodyVlg.padding = new RectOffset(12, 12, 12, 12);
        bodyVlg.spacing = 8f;
        bodyVlg.childControlWidth = true;
        bodyVlg.childControlHeight = true;
        bodyVlg.childForceExpandWidth = true;
        bodyVlg.childForceExpandHeight = false;

        // Header Row (Title + Hide Button)
        GameObject headerRow = new GameObject("HeaderRow");
        headerRow.transform.SetParent(creamBody.transform, false);
        var headerHlg = headerRow.AddComponent<HorizontalLayoutGroup>();
        headerHlg.spacing = 8f;
        headerHlg.childControlWidth = true;
        headerHlg.childControlHeight = true;
        headerHlg.childForceExpandWidth = false;
        headerHlg.childForceExpandHeight = true;

        GameObject titlePill = CreateRoundedPanel(headerRow.transform, "TitlePill", headerAccentColor, Vector2.zero);
        var titleLe = titlePill.AddComponent<LayoutElement>();
        titleLe.flexibleWidth = 1f;
        var titleVlg = titlePill.AddComponent<VerticalLayoutGroup>();
        titleVlg.padding = new RectOffset(12, 12, 8, 8);
        titleVlg.childControlWidth = true;
        titleVlg.childControlHeight = true;
        CreateTmpText(titlePill.transform, weekTitle, 21f, Color.white, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, addShadow: true);

        GameObject hideBtn = CreateCartoonButton(headerRow.transform, $"Hide\n[{toggleKey}]", new Color(0.28f, 0.20f, 0.17f, 1f), 94f, 52f, 16f, () =>
        {
            showOverlay = false;
            RefreshOverlayVisibility();
        });
        hideBtn.name = "HideBtn";

        // Role Sections
        CreateRoleCard(creamBody.transform, "PROGRAMMER", programmerNotes, ColProgPill, ColProgBox);
        CreateRoleCard(creamBody.transform, "SOUND", soundNotes, ColSoundPill, ColSoundBox);
        CreateRoleCard(creamBody.transform, "VFX & SHADER", vfxNotes, ColVfxPill, ColVfxBox);

        // Demo / Telemetry & Interactive Buttons Section
        CreateDemoSection(creamBody.transform);
    }

    private void CreateRoleCard(Transform parent, string badgeText, string bodyText, Color pillColor, Color boxColor)
    {
        if (string.IsNullOrEmpty(bodyText)) return;

        GameObject card = CreateRoundedPanel(parent, "Role_" + badgeText, boxColor, Vector2.zero);
        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 7, 8);
        vlg.spacing = 4f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        GameObject badgeRow = new GameObject("BadgeRow");
        badgeRow.transform.SetParent(card.transform, false);
        var badgeHlg = badgeRow.AddComponent<HorizontalLayoutGroup>();
        badgeHlg.childControlWidth = true;
        badgeHlg.childControlHeight = true;
        badgeHlg.childForceExpandWidth = false;

        GameObject pill = CreateRoundedPanel(badgeRow.transform, "Badge", pillColor, Vector2.zero);
        var pillVlg = pill.AddComponent<VerticalLayoutGroup>();
        pillVlg.padding = new RectOffset(10, 10, 2, 2);
        CreateTmpText(pill.transform, badgeText, 16f, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: true);

        var spacer = new GameObject("Spacer");
        spacer.transform.SetParent(badgeRow.transform, false);
        spacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

        CreateTmpText(card.transform, bodyText, 17.5f, ColDarkCocoa, FontStyles.Normal, TextAlignmentOptions.TopLeft, addShadow: false);
    }

    private void CreateDemoSection(Transform parent)
    {
        GameObject demoBox = CreateRoundedPanel(parent, "DemoBox", ColDemoBox, Vector2.zero);
        var vlg = demoBox.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 8, 9);
        vlg.spacing = 6f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // Live Telemetry Line
        liveTelemetryText = CreateTmpText(demoBox.transform, "", 18f, new Color(0.55f, 0.22f, 0.05f, 1f), FontStyles.Bold, TextAlignmentOptions.TopLeft, addShadow: false);
        liveTelemetryText.gameObject.SetActive(false);

        if (!string.IsNullOrEmpty(controlsHint))
        {
            CreateTmpText(demoBox.transform, controlsHint, 17f, ColDarkCocoa, FontStyles.Normal, TextAlignmentOptions.TopLeft, addShadow: false);
        }

        // Interactive Week-Specific Action Rows
        switch (weekId)
        {
            case PresentationWeekId.Week01_MainMenu_CoreLoop:
            {
                GameObject row1 = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row1.transform, "+200 Score", ColProgPill, 0f, 36f, 16f, () =>
                {
                    ScoreManager.Instance?.AddScore(200);
                    AudioManager.Instance?.PlayBalloonPop();
                });
                CreateCartoonButton(row1.transform, "+2,000 Score", ColVfxPill, 0f, 36f, 16f, () =>
                {
                    ScoreManager.Instance?.AddScore(2000);
                    AudioManager.Instance?.PlayExtraLife();
                });

                GameObject row2 = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row2.transform, "Save TopScore (PLY)", ColSoundPill, 0f, 36f, 16f, () =>
                {
                    if (ScoreManager.Instance != null)
                    {
                        int savePts = Mathf.Max(ScoreManager.Instance.Score, 22000);
                        ScoreManager.Instance.AddNewHighScore("PLY", savePts, 1);
                    }
                    var menu = FindFirstObjectByType<MainMenuController>();
                    menu?.ShowLeaderboard();
                    AudioManager.Instance?.PlayButtonClick();
                });
                CreateCartoonButton(row2.transform, "Title / Top 5", ColDemoPill, 0f, 36f, 16f, () =>
                {
                    var menu = FindFirstObjectByType<MainMenuController>();
                    if (menu != null)
                    {
                        if (menu.IsShowingLeaderboard) menu.ShowTitle();
                        else menu.ShowLeaderboard();
                    }
                    AudioManager.Instance?.PlayButtonClick();
                });

                GameObject row3 = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row3.transform, "UI Click SFX", new Color(0.55f, 0.42f, 0.85f, 1f), 0f, 34f, 16f, () =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                });
                CreateCartoonButton(row3.transform, "Reset Score", new Color(0.45f, 0.36f, 0.32f, 1f), 0f, 34f, 16f, () =>
                {
                    GameSession.ResetSession();
                    ScoreManager.Instance?.ResetScore();
                    FindFirstObjectByType<MainMenuController>()?.ShowTitle();
                    AudioManager.Instance?.PlayButtonClick();
                });
                break;
            }

            case PresentationWeekId.Week03_Meat_Armor_ArrowDeflect:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Give Meat Now", ColVfxPill, 0f, 36f, 17f, () =>
                {
                    var player = PlayerController.Instance != null ? PlayerController.Instance : FindFirstObjectByType<PlayerController>();
                    player?.SetMeatAvailable(true);
                    AudioManager.Instance?.PlayMeatPickup();
                });
                CreateCartoonButton(row.transform, "Reload Week 03", new Color(0.45f, 0.36f, 0.32f, 1f), 0f, 36f, 17f, () =>
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                });
                break;
            }

            case PresentationWeekId.Week04_Wolves_Patterns_Parity:
            {
                GameObject row1 = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row1.transform, "All 4", ColProgPill, 0f, 34f, 15f, () => SetSpawnerFormation(all: true));
                CreateCartoonButton(row1.transform, "Single", ColSoundPill, 0f, 34f, 15f, () => SetSpawnerFormation(single: true));
                CreateCartoonButton(row1.transform, "Stack", ColVfxPill, 0f, 34f, 15f, () => SetSpawnerFormation(stack: true));

                GameObject row2 = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row2.transform, "Diagonal", ColDemoPill, 0f, 34f, 15f, () => SetSpawnerFormation(diagonal: true));
                CreateCartoonButton(row2.transform, "Horizontal Sync", headerAccentColor, 0f, 34f, 15f, () => SetSpawnerFormation(horizontal: true));
                break;
            }

            case PresentationWeekId.Week05_Balloon_Shield_Ladder_Boulder:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Play Boulder SFX", ColDemoPill, 0f, 36f, 16f, () => AudioManager.Instance?.PlayBoulderFall());
                CreateCartoonButton(row.transform, "Reload Week 05", new Color(0.45f, 0.36f, 0.32f, 1f), 0f, 36f, 16f, () =>
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                });
                break;
            }

            case PresentationWeekId.Week06_BossSystems_Scaling:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Spawn Boss Now!", headerAccentColor, 0f, 36f, 17f, () =>
                {
                    FindFirstObjectByType<StageFlowController>()?.ClearAllEntities();
                    WolfTracker.Instance?.BeginStage(1);
                });
                CreateCartoonButton(row.transform, "Reload Week 06", new Color(0.45f, 0.36f, 0.32f, 1f), 0f, 36f, 17f, () =>
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                });
                break;
            }

            case PresentationWeekId.Week07_BonusStages:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Switch Famicom / Arcade", ColVfxPill, 0f, 36f, 16f, () =>
                {
                    var mgr = FindFirstObjectByType<BonusStageManager>();
                    if (mgr != null)
                    {
                        mgr.BonusStyle = mgr.BonusStyle == BonusStageMode.FamicomTopBoss
                            ? BonusStageMode.ArcadeCliffThrowers
                            : BonusStageMode.FamicomTopBoss;
                        mgr.StopBonusStage();
                        mgr.StartBonusStage();
                    }
                });
                break;
            }

            case PresentationWeekId.Week08_Theme_Autumn_Spring:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Play Grass Step", ColSoundPill, 0f, 34f, 16f, () =>
                {
                    AudioManager.Instance?.PlaySFX(RetroSFXSynth.GetGroundRun());
                });
                CreateCartoonButton(row.transform, "Stage Clear Jingle", ColDemoPill, 0f, 34f, 16f, () =>
                {
                    AudioManager.Instance?.PlayStageClearBGM();
                });
                break;
            }

            case PresentationWeekId.Week09_Theme_Winter_Rainy_Summer:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Snow Crunch (DSP)", ColProgPill, 0f, 34f, 15f, () =>
                {
                    AudioManager.Instance?.PlaySFX(RetroSFXSynth.GetSnowRun());
                });
                CreateCartoonButton(row.transform, "Grass Step (DSP)", ColSoundPill, 0f, 34f, 15f, () =>
                {
                    AudioManager.Instance?.PlaySFX(RetroSFXSynth.GetGroundRun());
                });
                break;
            }

            case PresentationWeekId.Week10_InScene_Cutscenes:
            {
                GameObject row = CreateButtonRow(demoBox.transform);
                CreateCartoonButton(row.transform, "Replay Cutscene", headerAccentColor, 0f, 36f, 17f, () =>
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                });
                break;
            }
        }
    }

    private void SetSpawnerFormation(bool all = false, bool single = false, bool stack = false, bool diagonal = false, bool horizontal = false)
    {
        var spawner = FindFirstObjectByType<WolfSpawner>();
        if (spawner == null) return;
        spawner.useDebugFormations = !all;
        spawner.allowSingle = all || single;
        spawner.allowDoubleSameLane = all || stack;
        spawner.allowDiagonal = all || diagonal;
        spawner.allowHorizontal = all || horizontal;
        AudioManager.Instance?.PlayButtonClick();
    }

    private void UpdateLiveTelemetry()
    {
        if (liveTelemetryText == null) return;

        string msg = "";
        switch (weekId)
        {
            case PresentationWeekId.Week01_MainMenu_CoreLoop:
            {
                int cur = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
                int top = ScoreManager.Instance != null ? ScoreManager.Instance.HighScore : 0;
                msg = $"LIVE SCORE: {cur:N0}   |   HIGH SCORE (TOP 1): {top:N0}";
                break;
            }
            case PresentationWeekId.Week04_Wolves_Patterns_Parity:
            {
                var sp = FindFirstObjectByType<WolfSpawner>();
                if (sp != null)
                {
                    string mode = !sp.useDebugFormations ? "All 4 Patterns"
                        : (sp.allowSingle ? "Single Only" : sp.allowDoubleSameLane ? "Stack Only" : sp.allowDiagonal ? "Diagonal Only" : "Horizontal Sync");
                    msg = $"ACTIVE PATTERN: {mode}   |   REMAINING: {WolfTracker.Instance?.RemainingKills ?? 0}";
                }
                break;
            }
            case PresentationWeekId.Week05_Balloon_Shield_Ladder_Boulder:
            {
                int cliff = BoulderSystem.Instance != null ? BoulderSystem.Instance.WolvesOnCliff : 0;
                int maxCliff = BoulderSystem.Instance != null ? BoulderSystem.Instance.WolfThreshold : GameConstants.BoulderWolfThreshold;
                msg = $"CLIFF BOULDER: {cliff} / {maxCliff}   |   REMAINING WOLVES: {WolfTracker.Instance?.RemainingKills ?? 0}";
                break;
            }
            case PresentationWeekId.Week06_BossSystems_Scaling:
            {
                int rem = WolfTracker.Instance != null ? WolfTracker.Instance.RemainingKills : 0;
                msg = rem <= 1 ? "BOSS WAVE ACTIVE! (ยิงโล่ หรือปาเนื้อ 1 ทีแตก)" : $"เหลือหมาป่าก่อนบอสเกิด: {Mathf.Max(0, rem - 1)} ตัว";
                break;
            }
            case PresentationWeekId.Week07_BonusStages:
            {
                var mgr = FindFirstObjectByType<BonusStageManager>();
                if (mgr != null) msg = $"ACTIVE BONUS STYLE: {mgr.BonusStyle}";
                break;
            }
        }

        bool hasMsg = !string.IsNullOrEmpty(msg);
        if (liveTelemetryText.gameObject.activeSelf != hasMsg)
            liveTelemetryText.gameObject.SetActive(hasMsg);
        if (hasMsg)
            liveTelemetryText.text = msg;
    }

    private void RefreshOverlayVisibility()
    {
        if (cardRootObj != null) cardRootObj.SetActive(showOverlay);
        if (miniPillObj != null) miniPillObj.SetActive(!showOverlay);
    }

    private GameObject CreateRoundedPanel(Transform parent, string name, Color color, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        if (sizeDelta != Vector2.zero) rt.sizeDelta = sizeDelta;
        var img = go.GetComponent<Image>();
        img.sprite = roundedSprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        return go;
    }

    private GameObject CreateButtonRow(Transform parent)
    {
        GameObject row = new GameObject("BtnRow", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 6f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;
        return row;
    }

    private GameObject CreateCartoonButton(Transform parent, string label, Color bgColor, float width, float height, float fontSize, Action onClick)
    {
        GameObject btnOutline = CreateRoundedPanel(parent, "Btn_" + label, ColOutline, new Vector2(width, height));
        var le = btnOutline.AddComponent<LayoutElement>();
        if (width > 0f)
        {
            le.preferredWidth = width;
            le.minWidth = width;
        }
        else
        {
            le.flexibleWidth = 1f;
        }
        le.preferredHeight = height;
        le.minHeight = height;

        GameObject inner = CreateRoundedPanel(btnOutline.transform, "Inner", bgColor, Vector2.zero);
        StretchFill(inner.GetComponent<RectTransform>(), 3f);

        var shadow = btnOutline.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.30f);
        shadow.effectDistance = new Vector2(0f, -2f);

        var btn = btnOutline.AddComponent<Button>();
        btn.targetGraphic = inner.GetComponent<Image>();
        if (onClick != null) btn.onClick.AddListener(() => onClick());

        var btnTmp = CreateTmpText(inner.transform, label, fontSize, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: true);
        StretchFill(btnTmp.rectTransform, 4f);
        return btnOutline;
    }

    private TextMeshProUGUI CreateTmpText(Transform parent, string text, float fontSize, Color color, FontStyles style, TextAlignmentOptions align, bool addShadow)
    {
        GameObject go = new GameObject("TMP_Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (cartoonFont != null) tmp.font = cartoonFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;

        if (addShadow)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0.18f, 0.08f, 0.05f, 0.80f);
            sh.effectDistance = new Vector2(1.4f, -1.6f);
        }
        return tmp;
    }

    private static void StretchFill(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }
}
