using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ตัวจัดการ UI และกล้องสำหรับ Scene นำเสนอแบบแยกช่องระบบ (Multi-Booth Gallery)
/// แสดงหัวข้อ Programmer + Sound + VFX ครบในแต่ละช่อง พร้อมปุ่มซูมดูใกล้ๆ และเปิดเสียงทีละช่องไม่ตีกัน
/// </summary>
public class WeekBoothStageController : MonoBehaviour
{
    [Header("Presentation Metadata")]
    public PresentationWeekId weekId = PresentationWeekId.Week02_MamaPig_Rope_Arrow;
    public string weekTitle = "WEEK 02 — Mama Pig, Elevator Rope & Arrow";
    public TMP_FontAsset cartoonFont;
    public Color headerAccentColor = new Color(0.24f, 0.58f, 0.88f, 1f);

    [Header("Camera Framing")]
    public Vector3 overviewCamPos = new Vector3(0f, 0f, -10f);
    public float overviewOrthoSize = 5.0f;

    [Header("Booth Drivers (Left -> Right)")]
    public WeekBoothDriver[] booths;

    private Camera mainCam;
    private Vector3 targetCamPos;
    private float targetOrthoSize;
    private int focusedBoothIndex = -1; // -1 = Overview
    private int activeSoundBoothIndex = -1; // -1 = All Muted
    private bool showCards = true;

    // Runtime UI
    private RectTransform cardsTrayRt;
    private RectTransform row1CardsTrayRt;
    private GameObject canvasRoot;
    private GameObject cardsTrayObj;
    private GameObject row1CardsTrayObj;
    private GameObject miniToggleObj;
    private GameObject spawnedEventSystemObj;
    private Texture2D roundedTex;
    private Sprite roundedSprite;
    private TMP_FontAsset resolvedFont;
    private TMP_FontAsset runtimeThaiFallback;

    private struct BoothCardUiRefs
    {
        public GameObject cardRoot;
        public Image soundBtnBg;
        public TextMeshProUGUI soundBtnTmp;
        public TextMeshProUGUI playPauseTmp;
        public TextMeshProUGUI secondaryBtnTmp;
        public TextMeshProUGUI statusTmp;
    }

    private readonly List<BoothCardUiRefs> cardRefs = new();
    private readonly List<Image> topNavImages = new();
    private TextMeshProUGUI topAudioLabel;
    private Image topMuteBtnBg;
    private Image stageBannerBg;
    private TextMeshProUGUI stageBannerTmp;

    private static readonly Color ColAudioOn = new Color(0.14f, 0.72f, 0.42f, 1f);
    private static readonly Color ColAudioOff = new Color(0.36f, 0.36f, 0.44f, 1f);
    private static readonly Color ColNavActive = new Color(0.95f, 0.56f, 0.16f, 1f);
    private static readonly Color ColNavIdle = new Color(0.28f, 0.34f, 0.48f, 1f);

    private void Awake()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.showcaseGlobalMute = true;
            AudioManager.Instance.StopAllAudioForShowcase();
        }
    }

    private void Start()
    {
        mainCam = Camera.main;
        if (mainCam != null)
        {
            overviewCamPos = new Vector3(overviewCamPos.x, overviewCamPos.y, -10f);
            mainCam.transform.position = overviewCamPos;
            mainCam.orthographicSize = overviewOrthoSize;
        }
        targetCamPos = overviewCamPos;
        targetOrthoSize = overviewOrthoSize;

        resolvedFont = CartoonPresentationUI.ResolveCartoonFontWithThaiFallback(cartoonFont, out runtimeThaiFallback);
        spawnedEventSystemObj = CartoonPresentationUI.EnsureEventSystem();
        roundedSprite = CartoonPresentationUI.CreateRoundedSprite(out roundedTex);

        if (booths == null || booths.Length == 0)
        {
            booths = FindObjectsByType<WeekBoothDriver>(FindObjectsSortMode.None);
            System.Array.Sort(booths, (a, b) => a.boothIndex.CompareTo(b.boothIndex));
        }

        BuildCanvasUI();
        SilenceBackgroundMusic();
        StartCoroutine(SilenceBgmNextFrameRoutine());
        RefreshAllUiStates();
    }

    private IEnumerator SilenceBgmNextFrameRoutine()
    {
        yield return null;
        SilenceBackgroundMusic();
    }

    private static void SilenceBackgroundMusic()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.showcaseGlobalMute = true;
            AudioManager.Instance.StopAllAudioForShowcase();
        }

        // หยุด AudioSource ใดๆ ที่อาจติดมากับ Object ที่ Clone จากฉากจริง
        AudioSource[] allSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        Transform audioMgrRoot = AudioManager.Instance != null ? AudioManager.Instance.transform : null;
        for (int i = 0; i < allSources.Length; i++)
        {
            var src = allSources[i];
            if (src == null) continue;
            if (audioMgrRoot != null && (src.transform == audioMgrRoot || src.transform.IsChildOf(audioMgrRoot)))
                continue;
            src.Stop();
            src.loop = false;
            src.playOnAwake = false;
            src.mute = true;
        }
    }

    private void Update()
    {
        HandleKeyboardShortcuts();

        if (mainCam != null)
        {
            mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, targetCamPos, Time.deltaTime * 7f);
            mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, targetOrthoSize, Time.deltaTime * 7f);
        }

        for (int i = 0; i < cardRefs.Count && booths != null && i < booths.Length; i++)
        {
            if (booths[i] == null) continue;
            if (cardRefs[i].statusTmp != null)
                cardRefs[i].statusTmp.text = booths[i].LiveStatus;
            if (cardRefs[i].playPauseTmp != null)
                cardRefs[i].playPauseTmp.text = booths[i].GetPlayPauseButtonLabel();
            if (cardRefs[i].secondaryBtnTmp != null)
                cardRefs[i].secondaryBtnTmp.text = booths[i].GetSecondaryButtonLabel();
        }

        if (stageBannerTmp != null && booths != null && booths.Length > 0 && booths[0] != null)
        {
            if (!string.IsNullOrEmpty(booths[0].ActiveThemeBannerText))
                stageBannerTmp.text = booths[0].ActiveThemeBannerText;
            if (stageBannerBg != null)
                stageBannerBg.color = booths[0].ActiveThemeBannerAccent;
        }
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.showcaseGlobalMute = false;
            AudioManager.Instance.StopAllAudioForShowcase();
        }

        if (canvasRoot != null) Destroy(canvasRoot);
        if (spawnedEventSystemObj != null) Destroy(spawnedEventSystemObj);
        if (roundedSprite != null) Destroy(roundedSprite);
        if (roundedTex != null) Destroy(roundedTex);
        if (runtimeThaiFallback != null) Destroy(runtimeThaiFallback);
    }

    private void HandleKeyboardShortcuts()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            showCards = !showCards;
            RefreshVisibility();
        }

        if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0) || Input.GetKeyDown(KeyCode.Escape))
        {
            SelectFocus(-1);
        }

        if (booths == null) return;
        if (Input.GetKeyDown(KeyCode.Alpha1) && booths.Length >= 1) SelectFocus(0);
        if (Input.GetKeyDown(KeyCode.Alpha2) && booths.Length >= 2) SelectFocus(1);
        if (Input.GetKeyDown(KeyCode.Alpha3) && booths.Length >= 3) SelectFocus(2);
        if (Input.GetKeyDown(KeyCode.Alpha4) && booths.Length >= 4) SelectFocus(3);
        if (Input.GetKeyDown(KeyCode.Alpha5) && booths.Length >= 5) SelectFocus(4);
        if (Input.GetKeyDown(KeyCode.Alpha6) && booths.Length >= 6) SelectFocus(5);
    }

    public void SelectFocus(int index)
    {
        if (booths == null || index < 0 || index >= booths.Length)
        {
            focusedBoothIndex = -1;
            targetCamPos = overviewCamPos;
            targetOrthoSize = overviewOrthoSize;
        }
        else
        {
            focusedBoothIndex = index;
            targetCamPos = new Vector3(booths[index].focusCameraPos.x, booths[index].focusCameraPos.y, -10f);
            targetOrthoSize = booths[index].focusOrthoSize;
        }

        if (booths != null)
        {
            for (int i = 0; i < booths.Length; i++)
            {
                if (booths[i] != null)
                    booths[i].SetFocused(i == focusedBoothIndex);
            }
        }

        RefreshAllUiStates();
    }

    public void ToggleBoothSound(int index)
    {
        if (activeSoundBoothIndex == index)
        {
            MuteAllBooths();
            return;
        }

        activeSoundBoothIndex = index;
        ApplyBoothSoundStates();
        RefreshAllUiStates();
    }

    public void MuteAllBooths()
    {
        activeSoundBoothIndex = -1;
        ApplyBoothSoundStates();
        RefreshAllUiStates();
    }

    private void ApplyBoothSoundStates()
    {
        bool allMuted = activeSoundBoothIndex < 0;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.showcaseGlobalMute = allMuted;
            AudioManager.Instance.SetRopePullSound(false);
            if (allMuted)
                AudioManager.Instance.StopAllAudioForShowcase();
        }

        if (booths == null) return;
        for (int i = 0; i < booths.Length; i++)
        {
            if (booths[i] != null)
                booths[i].SetSoundEnabled(i == activeSoundBoothIndex);
        }
    }

    private void BuildCanvasUI()
    {
        canvasRoot = new GameObject("[WeekBoothCanvas]");
        var canvas = canvasRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;

        var scaler = canvasRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasRoot.AddComponent<GraphicRaycaster>();

        BuildTopHeaderBar();
        BuildSingleBoothThemeBanner();
        BuildBottomCardsTray();
        BuildMinimizedPill();
        RefreshVisibility();
    }

    private void BuildSingleBoothThemeBanner()
    {
        if (booths == null || booths.Length != 1 || booths[0] == null) return;
        bool supportsBanner = !string.IsNullOrEmpty(booths[0].ActiveThemeBannerText)
            || booths[0].mode == WeekBoothMode.StageThemesGallery
            || booths[0].mode == WeekBoothMode.CutscenesGallery;
        if (!supportsBanner) return;

        GameObject bannerOutline = CartoonPresentationUI.CreateRoundedPanel(canvasRoot.transform, roundedSprite, "StageThemeBannerOutline", CartoonPresentationUI.ColOutline, Vector2.zero);
        var outlineRt = bannerOutline.GetComponent<RectTransform>();
        outlineRt.anchorMin = new Vector2(0.5f, 1f);
        outlineRt.anchorMax = new Vector2(0.5f, 1f);
        outlineRt.pivot = new Vector2(0.5f, 1f);
        outlineRt.offsetMin = new Vector2(-560f, -138f);
        outlineRt.offsetMax = new Vector2(560f, -86f);

        GameObject bannerInner = CartoonPresentationUI.CreateRoundedPanel(bannerOutline.transform, roundedSprite, "StageThemeBannerInner", headerAccentColor, Vector2.zero);
        CartoonPresentationUI.StretchFill(bannerInner.GetComponent<RectTransform>(), 3.5f);
        stageBannerBg = bannerInner.GetComponent<Image>();

        stageBannerTmp = CartoonPresentationUI.CreateTmpText(
            bannerInner.transform,
            resolvedFont,
            booths[0].ActiveThemeBannerText ?? booths[0].channelTitle,
            21f,
            Color.white,
            FontStyles.Bold,
            TextAlignmentOptions.Center,
            addShadow: true);
        CartoonPresentationUI.StretchFill(stageBannerTmp.rectTransform, 8f);
    }

    private void BuildTopHeaderBar()
    {
        bool isSixGrid = booths != null && booths.Length >= 5;
        float barHeight = isSixGrid ? 58f : 74f;

        GameObject topBarOutline = CartoonPresentationUI.CreateRoundedPanel(canvasRoot.transform, roundedSprite, "TopBarOutline", CartoonPresentationUI.ColOutline, Vector2.zero);
        var outlineRt = topBarOutline.GetComponent<RectTransform>();
        outlineRt.anchorMin = new Vector2(0f, 1f);
        outlineRt.anchorMax = new Vector2(1f, 1f);
        outlineRt.pivot = new Vector2(0.5f, 1f);
        outlineRt.offsetMin = new Vector2(20f, -6f - barHeight);
        outlineRt.offsetMax = new Vector2(-20f, -6f);

        GameObject inner = CartoonPresentationUI.CreateRoundedPanel(topBarOutline.transform, roundedSprite, "TopBarInner", CartoonPresentationUI.ColHeaderDark, Vector2.zero);
        CartoonPresentationUI.StretchFill(inner.GetComponent<RectTransform>(), 4f);

        var hlg = inner.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(12, 12, 6, 6);
        hlg.spacing = 6f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        // Title Pill
        GameObject titlePill = CartoonPresentationUI.CreateRoundedPanel(inner.transform, roundedSprite, "TitlePill", headerAccentColor, Vector2.zero);
        var titleLe = titlePill.AddComponent<LayoutElement>();
        titleLe.flexibleWidth = 1f;
        var titleTmp = CartoonPresentationUI.CreateTmpText(titlePill.transform, resolvedFont, weekTitle, isSixGrid ? 18f : 21f, Color.white, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, addShadow: true);
        CartoonPresentationUI.StretchFill(titleTmp.rectTransform, 10f);

        topNavImages.Clear();
        float btnH = isSixGrid ? 38f : 46f;

        // Overview Button
        CartoonPresentationUI.CreateCartoonButton(
            inner.transform, roundedSprite, resolvedFont,
            "Overview [0]", ColNavActive, isSixGrid ? 124f : 145f, btnH, 14f,
            () => SelectFocus(-1), out Image overImg, out _);
        topNavImages.Add(overImg);

        // Focus Channel Buttons
        if (booths != null)
        {
            float navBtnW = isSixGrid ? 74f : (booths.Length >= 4 ? 98f : 118f);
            for (int i = 0; i < booths.Length; i++)
            {
                int idx = i;
                bool isLastFxBooth = booths.Length >= 4 && i == booths.Length - 1
                    && booths[i] != null && booths[i].mode < WeekBoothMode.UiMainMenuAttract;
                string shortLabel = isSixGrid
                    ? $"ช่อง {i + 1}"
                    : (isLastFxBooth ? $"FX 4 [{i + 1}]" : $"ช่อง {i + 1} [{i + 1}]");
                CartoonPresentationUI.CreateCartoonButton(
                    inner.transform, roundedSprite, resolvedFont,
                    shortLabel, ColNavIdle, navBtnW, btnH, 13.5f,
                    () => SelectFocus(idx), out Image chImg, out _);
                topNavImages.Add(chImg);
            }
        }

        // Mute All Audio Button
        CartoonPresentationUI.CreateCartoonButton(
            inner.transform, roundedSprite, resolvedFont,
            "ปิดเสียงทั้งหมด", ColAudioOff, isSixGrid ? 148f : 175f, btnH, 13.5f,
            MuteAllBooths, out topMuteBtnBg, out topAudioLabel);

        // Hide Cards Toggle
        CartoonPresentationUI.CreateCartoonButton(
            inner.transform, roundedSprite, resolvedFont,
            "ซ่อน [H]", CartoonPresentationUI.ColDarkCocoa, isSixGrid ? 105f : 130f, btnH, 13.5f,
            () => { showCards = false; RefreshVisibility(); }, out _, out _);
    }

    private void BuildBottomCardsTray()
    {
        bool isSixGrid = booths != null && booths.Length >= 5;
        bool isFourCol = !isSixGrid && booths != null && booths.Length >= 4;
        bool isSingleBooth = booths != null && booths.Length == 1;

        cardRefs.Clear();
        if (booths == null) return;

        if (isSixGrid)
        {
            // Row 1 Card Strip (ใต้ 3 ช่องแถวบน)
            row1CardsTrayObj = CreateCardTray("Row1CardsTray", 53f, 510f, -53f, 736f, 49f, out row1CardsTrayRt);
            for (int i = 0; i < 3 && i < booths.Length; i++)
                CreateBoothCard(row1CardsTrayObj.transform, i, isFourCol: false, isCompactSixGrid: true);

            // Row 2 Card Strip (ใต้ 3 ช่องแถวล่าง)
            cardsTrayObj = CreateCardTray("Row2CardsTray", 53f, 8f, -53f, 228f, 49f, out cardsTrayRt);
            for (int i = 3; i < booths.Length; i++)
                CreateBoothCard(cardsTrayObj.transform, i, isFourCol: false, isCompactSixGrid: true);
            return;
        }

        cardsTrayObj = CreateCardTray(
            "BottomCardsTray",
            isSingleBooth ? 220f : (isFourCol ? 45f : 58f),
            14f,
            isSingleBooth ? -220f : (isFourCol ? -45f : -58f),
            isSingleBooth ? 248f : 492f,
            isFourCol ? 41f : 59f,
            out cardsTrayRt);

        for (int i = 0; i < booths.Length; i++)
            CreateBoothCard(cardsTrayObj.transform, i, isFourCol, isCompactSixGrid: isSingleBooth);
    }

    private GameObject CreateCardTray(string name, float left, float bottom, float right, float top, float spacing, out RectTransform rt)
    {
        GameObject tray = new GameObject(name, typeof(RectTransform));
        tray.transform.SetParent(canvasRoot.transform, false);
        rt = tray.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(right, top);

        var hlg = tray.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = spacing;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;
        return tray;
    }

    private void CreateBoothCard(Transform parentTray, int idx, bool isFourCol, bool isCompactSixGrid)
    {
        WeekBoothDriver b = booths[idx];
        if (b == null) return;

        float hdrFont = isCompactSixGrid ? 14f : (isFourCol ? 15f : 17f);
        float hdrH = isCompactSixGrid ? 28f : 38f;
        float bodyFont = isCompactSixGrid ? 11.2f : (isFourCol ? 12.2f : 13.5f);
        float ctrlH = isCompactSixGrid ? 26f : 34f;
        float ctrlBtnW = isCompactSixGrid ? 132f : (isFourCol ? 116f : 150f);
        float ctrlFont = isCompactSixGrid ? 11.2f : (isFourCol ? 11.8f : 13f);

        GameObject cardOutline = CartoonPresentationUI.CreateRoundedPanel(parentTray, roundedSprite, "Card_" + (idx + 1), CartoonPresentationUI.ColOutline, Vector2.zero);
        var shadow = cardOutline.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.34f);
        shadow.effectDistance = new Vector2(0f, -4f);

        GameObject cardBody = CartoonPresentationUI.CreateRoundedPanel(cardOutline.transform, roundedSprite, "CardBody", CartoonPresentationUI.ColCreamCard, Vector2.zero);
        CartoonPresentationUI.StretchFill(cardBody.GetComponent<RectTransform>(), 3.5f);

        var vlg = cardBody.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(isCompactSixGrid ? 7 : (isFourCol ? 9 : 12), isCompactSixGrid ? 7 : (isFourCol ? 9 : 12), isCompactSixGrid ? 5 : 8, isCompactSixGrid ? 5 : 8);
        vlg.spacing = isCompactSixGrid ? 3f : (isFourCol ? 5f : 7f);
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // Header row
        GameObject hdrRow = new GameObject("HeaderRow", typeof(RectTransform));
        hdrRow.transform.SetParent(cardBody.transform, false);
        var hdrHlg = hdrRow.AddComponent<HorizontalLayoutGroup>();
        hdrHlg.spacing = 4f;
        hdrHlg.childControlWidth = true;
        hdrHlg.childControlHeight = true;
        hdrHlg.childForceExpandWidth = false;
        hdrHlg.childForceExpandHeight = false;

        GameObject chPill = CartoonPresentationUI.CreateRoundedPanel(hdrRow.transform, roundedSprite, "ChannelPill", b.accentColor, new Vector2(0f, hdrH));
        var chLe = chPill.AddComponent<LayoutElement>();
        chLe.flexibleWidth = 1f;
        chLe.preferredHeight = hdrH;
        var chTmp = CartoonPresentationUI.CreateTmpText(chPill.transform, resolvedFont, b.channelTitle, hdrFont, Color.white, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, addShadow: true);
        CartoonPresentationUI.StretchFill(chTmp.rectTransform, 6f);

        CartoonPresentationUI.CreateCartoonButton(
            hdrRow.transform, roundedSprite, resolvedFont,
            "ซูม", ColNavIdle, isCompactSixGrid ? 48f : (isFourCol ? 56f : 72f), hdrH, isCompactSixGrid ? 11.5f : 13f,
            () => SelectFocus(focusedBoothIndex == idx ? -1 : idx), out _, out _);

        CartoonPresentationUI.CreateCartoonButton(
            hdrRow.transform, roundedSprite, resolvedFont,
            "เสียง: ปิด", ColAudioOff, isCompactSixGrid ? 82f : (isFourCol ? 96f : 118f), hdrH, isCompactSixGrid ? 11f : 12.5f,
            () => ToggleBoothSound(idx), out Image sndImg, out TextMeshProUGUI sndTmp);

        // Role Boxes
        CartoonPresentationUI.BuildRoleBox(
            cardBody.transform, roundedSprite, resolvedFont,
            isCompactSixGrid ? "PROG" : "PROGRAMMER", CartoonPresentationUI.ColProgPill, CartoonPresentationUI.ColProgBox,
            b.programmerText, bodyFont, compact: isCompactSixGrid);

        CartoonPresentationUI.BuildRoleBox(
            cardBody.transform, roundedSprite, resolvedFont,
            isCompactSixGrid ? "SOUND" : "SOUND (ในช่องนี้)", CartoonPresentationUI.ColSoundPill, CartoonPresentationUI.ColSoundBox,
            b.soundText, bodyFont, compact: isCompactSixGrid);

        CartoonPresentationUI.BuildRoleBox(
            cardBody.transform, roundedSprite, resolvedFont,
            isCompactSixGrid ? "VFX" : "VFX & PARTICLES", CartoonPresentationUI.ColVfxPill, CartoonPresentationUI.ColVfxBox,
            b.vfxText, bodyFont, compact: isCompactSixGrid);

        // Bottom Control & Live Telemetry Row
        GameObject spacer = new GameObject("Spacer", typeof(RectTransform));
        spacer.transform.SetParent(cardBody.transform, false);
        spacer.AddComponent<LayoutElement>().flexibleHeight = 1f;

        GameObject ctrlRow = new GameObject("CtrlRow", typeof(RectTransform));
        ctrlRow.transform.SetParent(cardBody.transform, false);
        var ctrlHlg = ctrlRow.AddComponent<HorizontalLayoutGroup>();
        ctrlHlg.spacing = 4f;
        ctrlHlg.childControlWidth = true;
        ctrlHlg.childControlHeight = true;
        ctrlHlg.childForceExpandWidth = false;
        ctrlHlg.childForceExpandHeight = false;

        CartoonPresentationUI.CreateCartoonButton(
            ctrlRow.transform, roundedSprite, resolvedFont,
            b.GetPlayPauseButtonLabel(), CartoonPresentationUI.ColProgPill, ctrlBtnW, ctrlH, ctrlFont,
            () => b.ToggleAutoPlay(), out _, out TextMeshProUGUI playPauseTmp);

        CartoonPresentationUI.CreateCartoonButton(
            ctrlRow.transform, roundedSprite, resolvedFont,
            b.GetSecondaryButtonLabel(), CartoonPresentationUI.ColVfxPill, ctrlBtnW + 4f, ctrlH, ctrlFont,
            () => b.TriggerPrimaryAction(), out _, out TextMeshProUGUI secTmp);

        GameObject statusBadge = CartoonPresentationUI.CreateRoundedPanel(ctrlRow.transform, roundedSprite, "StatusBadge", CartoonPresentationUI.ColDemoBox, new Vector2(0f, ctrlH));
        var stLe = statusBadge.AddComponent<LayoutElement>();
        stLe.flexibleWidth = 1f;
        stLe.preferredHeight = ctrlH;
        var statusTmp = CartoonPresentationUI.CreateTmpText(statusBadge.transform, resolvedFont, b.LiveStatus, isCompactSixGrid ? 10.8f : 11.5f, CartoonPresentationUI.ColDarkCocoa, FontStyles.Bold, TextAlignmentOptions.Center, addShadow: false);
        CartoonPresentationUI.StretchFill(statusTmp.rectTransform, 3f);

        cardRefs.Add(new BoothCardUiRefs
        {
            cardRoot = cardOutline,
            soundBtnBg = sndImg,
            soundBtnTmp = sndTmp,
            playPauseTmp = playPauseTmp,
            secondaryBtnTmp = secTmp,
            statusTmp = statusTmp
        });
    }

    private void BuildMinimizedPill()
    {
        Image dummyImg;
        TextMeshProUGUI dummyTmp;
        miniToggleObj = CartoonPresentationUI.CreateCartoonButton(
            canvasRoot.transform, roundedSprite, resolvedFont,
            "แสดงการ์ดช่อง [H]", headerAccentColor, 200f, 44f, 15f,
            () => { showCards = true; RefreshVisibility(); },
            out dummyImg, out dummyTmp);

        var rt = miniToggleObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-20f, 16f);
    }

    private void RefreshVisibility()
    {
        if (row1CardsTrayObj != null)
            row1CardsTrayObj.SetActive(showCards && (focusedBoothIndex == -1 || focusedBoothIndex < 3));
        if (cardsTrayObj != null)
            cardsTrayObj.SetActive(showCards && (row1CardsTrayObj == null || focusedBoothIndex == -1 || focusedBoothIndex >= 3));
        if (miniToggleObj != null) miniToggleObj.SetActive(!showCards);
    }

    private void RefreshAllUiStates()
    {
        // Highlight active focus pill in Top Header
        for (int i = 0; i < topNavImages.Count; i++)
        {
            if (topNavImages[i] == null) continue;
            bool active = (i == 0 && focusedBoothIndex == -1) || (i - 1 == focusedBoothIndex);
            topNavImages[i].color = active ? ColNavActive : ColNavIdle;
        }

        // Update card tray framing & card visibility
        bool isSixGrid = booths != null && booths.Length >= 5;
        if (isSixGrid)
        {
            if (row1CardsTrayRt != null)
            {
                if (focusedBoothIndex == -1)
                {
                    row1CardsTrayRt.offsetMin = new Vector2(53f, 510f);
                    row1CardsTrayRt.offsetMax = new Vector2(-53f, 736f);
                }
                else
                {
                    row1CardsTrayRt.offsetMin = new Vector2(540f, 14f);
                    row1CardsTrayRt.offsetMax = new Vector2(-540f, 240f);
                }
            }
            if (cardsTrayRt != null)
            {
                if (focusedBoothIndex == -1)
                {
                    cardsTrayRt.offsetMin = new Vector2(53f, 8f);
                    cardsTrayRt.offsetMax = new Vector2(-53f, 228f);
                }
                else
                {
                    cardsTrayRt.offsetMin = new Vector2(540f, 14f);
                    cardsTrayRt.offsetMax = new Vector2(-540f, 240f);
                }
            }
            RefreshVisibility();
        }
        else if (cardsTrayRt != null)
        {
            bool isSingleBooth = booths != null && booths.Length == 1;
            bool isFourCol = booths != null && booths.Length >= 4;
            if (isSingleBooth)
            {
                cardsTrayRt.offsetMin = new Vector2(220f, 14f);
                cardsTrayRt.offsetMax = new Vector2(-220f, 248f);
            }
            else if (focusedBoothIndex == -1)
            {
                cardsTrayRt.offsetMin = new Vector2(isFourCol ? 45f : 58f, 14f);
                cardsTrayRt.offsetMax = new Vector2(isFourCol ? -45f : -58f, 492f);
            }
            else
            {
                cardsTrayRt.offsetMin = new Vector2(540f, 14f);
                cardsTrayRt.offsetMax = new Vector2(-540f, 405f);
            }
        }

        // Update card visibility (in Focused mode, show only the selected booth card nicely at bottom) and sound button colors
        for (int i = 0; i < cardRefs.Count; i++)
        {
            var r = cardRefs[i];
            if (r.cardRoot != null)
                r.cardRoot.SetActive(focusedBoothIndex == -1 || focusedBoothIndex == i);

            bool sndOn = (i == activeSoundBoothIndex);
            if (r.soundBtnBg != null) r.soundBtnBg.color = sndOn ? ColAudioOn : ColAudioOff;
            if (r.soundBtnTmp != null) r.soundBtnTmp.text = sndOn ? "เสียง: เปิด" : "เสียง: ปิด";
        }

        if (topMuteBtnBg != null && topAudioLabel != null)
        {
            if (activeSoundBoothIndex >= 0)
            {
                topMuteBtnBg.color = ColAudioOn;
                topAudioLabel.text = $"ฟังช่อง {activeSoundBoothIndex + 1} (ปิด)";
            }
            else
            {
                topMuteBtnBg.color = ColAudioOff;
                topAudioLabel.text = "ปิดเสียงทั้งหมด";
            }
        }
    }
}
