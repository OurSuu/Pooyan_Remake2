#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static partial class WeekPresentationBuilder
{
    private static bool BuildWeek10UIScoringScene(WeekSpec spec, string targetPath, bool openAfterBuild)
    {
        if (!File.Exists(SrcMainMenu) || !File.Exists(SrcAutumn))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ MainMenu.unity หรือ Autumn.unity ต้นฉบับ");
            return false;
        }

        EnsureFolder(OutputFolder);
        Sprite panelSprite = EnsurePresentationPanelSprite();

        Scene existingLoaded = SceneManager.GetSceneByPath(targetPath);
        if (existingLoaded.IsValid() && existingLoaded.isLoaded)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        if (File.Exists(targetPath))
        {
            AssetDatabase.DeleteAsset(targetPath);
        }

        Scene destScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupBoothGalleryCameraAndAudio(destScene);

        Scene mainMenuScene = default;
        Scene autumnScene = default;
        var drivers = new List<WeekBoothDriver>();

        try
        {
            mainMenuScene = EditorSceneManager.OpenScene(SrcMainMenu, OpenSceneMode.Additive);
            autumnScene = EditorSceneManager.OpenScene(SrcAutumn, OpenSceneMode.Additive);

            ExtractedAutumnRefs autumnRefs = ExtractAutumnRefs(autumnScene);
            Week03ExtraRefs autumnExtra = ExtractWeek03ExtraRefs(autumnScene, autumnRefs);

            // Layout 2 แถว x 3 คอลัมน์ = 6 ช่องชัดเจน (เหมือน Week 04 / 05)
            const float boothW = 5.30f;
            const float boothH = 2.45f;
            const float row1Y = 3.116f;
            const float row2Y = -1.588f;
            const float stageScale = 0.285f;
            const float canvasWorldH = 2.38f;
            const float focusSrcX = 0.00f;
            const float focusSrcY = -0.10f;

            float[] colX = { -5.75f, 0.00f, +5.75f };

            GameObject boothsRoot = new GameObject("[Week10_UIScoringBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            // ช่อง 1 : MainMenu UI & Cursor (1P/2P + Attract 8s -> Top 5)
            drivers.Add(BuildWeek10MainMenuUiBooth(
                mainMenuScene, boothsRoot.transform, panelSprite,
                index: 1, worldCenterX: colX[0], viewportY: row1Y,
                boothW: boothW, boothH: boothH, stageScale: stageScale, canvasWorldH: canvasWorldH));

            // ช่อง 2 : Gameplay HUD (Score, High, Lives/1-Up, Stage, Wolves, Cliff)
            drivers.Add(BuildWeek10StageUiBooth(
                autumnScene, mainMenuScene, boothsRoot.transform, autumnRefs, autumnExtra, panelSprite,
                index: 2, objName: "Booth_02_GameplayHud",
                title: "ช่อง 2 : Gameplay HUD & 1-Up",
                accent: new Color(0.24f, 0.58f, 0.88f, 1f),
                worldCenterX: colX[1], viewportY: row1Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, canvasWorldH: canvasWorldH, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.UiGameplayHudLive,
                prog: "• UIManager สมัคร Event Score/Lives/Stage/Wolves/Cliff\n• LifeIcons เพิ่มไอคอน 1-Up อัตโนมัติเมื่อครบ 30k / 70k",
                sound: "• seExtraLife ตอนคะแนนถึง 30,000 / 70,000",
                vfx: "• CliffCounterPanel เปิดเฉพาะด่านคู่ (0/6..5/6)"));

            // ช่อง 3 : Score, Combo & Floating Popups
            drivers.Add(BuildWeek10StageUiBooth(
                autumnScene, mainMenuScene, boothsRoot.transform, autumnRefs, autumnExtra, panelSprite,
                index: 3, objName: "Booth_03_ScoreAndCombo",
                title: "ช่อง 3 : ระบบแต้ม & คอมโบคะแนน",
                accent: new Color(0.90f, 0.52f, 0.16f, 1f),
                worldCenterX: colX[2], viewportY: row1Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, canvasWorldH: canvasWorldH, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.ScoreAndComboSystem,
                prog: "• ScoreManager: Pop +200 / MeatCombo 400×2^(n-1)\n• OnScoreFloating + เกณฑ์โบนัส & Extra Life Thresholds",
                sound: "• seBalloonPop / seMeatHit / seExtraLife (30,000 PT)",
                vfx: "• Floating Score Popups (+200/+400/+800/+1600/1-UP!)"));

            // ช่อง 4 : Stage Clear & NES Bonus Transition UI
            drivers.Add(BuildWeek10StageUiBooth(
                autumnScene, mainMenuScene, boothsRoot.transform, autumnRefs, autumnExtra, panelSprite,
                index: 4, objName: "Booth_04_StageClearBonusUI",
                title: "ช่อง 4 : Stage Clear & Bonus UI",
                accent: new Color(0.22f, 0.68f, 0.44f, 1f),
                worldCenterX: colX[0], viewportY: row2Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, canvasWorldH: canvasWorldH, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.UiStageClearBonus,
                prog: "• UIManager.ShowStageClear & ShowBonusTransitionText\n• BonusStageManager: Chain 100→8,000 + Perfect 10,000 PT",
                sound: "• bgmStageClear / seExtraLife ตอนจบด่าน",
                vfx: "• NES Gold Text: PERFECT BONUS 10000 PT -> STAGE 5"));

            // ช่อง 5 : หน้าจอ GameOver UI
            drivers.Add(BuildWeek10StageUiBooth(
                autumnScene, mainMenuScene, boothsRoot.transform, autumnRefs, autumnExtra, panelSprite,
                index: 5, objName: "Booth_05_GameOverUI",
                title: "ช่อง 5 : หน้าจอ GameOver UI",
                accent: new Color(0.84f, 0.28f, 0.28f, 1f),
                worldCenterX: colX[1], viewportY: row2Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, canvasWorldH: canvasWorldH, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.UiGameOverFlow,
                prog: "• GameManager.TriggerGameOver -> CleanUpSceneForGameOver\n• แสดงผล 4s -> ตรวจ ScoreManager.IsTopScore() เพื่อกรอกชื่อ",
                sound: "• bgmGameOver / sePlayerFall ตอนแม่หมูร่วง",
                vfx: "• ล้างฉากโล่งสไตล์ Famicom + หน้าจอ Game Over"));

            // ช่อง 6 : หน้ากรอกชื่อ (Name Entry) & Top 5 Leaderboard
            drivers.Add(BuildWeek10StageUiBooth(
                autumnScene, mainMenuScene, boothsRoot.transform, autumnRefs, autumnExtra, panelSprite,
                index: 6, objName: "Booth_06_NameEntryLeaderboard",
                title: "ช่อง 6 : กรอกชื่อ & Top 5 Board",
                accent: new Color(0.62f, 0.34f, 0.82f, 1f),
                worldCenterX: colX[2], viewportY: row2Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, canvasWorldH: canvasWorldH, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.UiNameEntryAndBoard,
                prog: "• NameEntryUI (3 ตัวอักษร A-Z 0-9) กด ↑↓ เลือก / ยิงยืนยัน\n• LeaderboardUI จัดเรียง 1ST–5TH & เซฟ JSON ลง PlayerPrefs",
                sound: "• seButtonClick (เลื่อนตัวอักษร) / seArrowFire (ยืนยันช่อง)",
                vfx: "• กระพริบ Cursor ตัวอักษร + ตารางคะแนน Top 5"));

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = spec.title;
            stageCtrl.cartoonFont = FindMatchaSquishyFont();
            stageCtrl.headerAccentColor = spec.accent;
            stageCtrl.overviewCamPos = new Vector3(0f, 0f, -10f);
            stageCtrl.overviewOrthoSize = 5.0f;
            stageCtrl.booths = drivers.ToArray();
            EditorUtility.SetDirty(stageCtrl);
        }
        finally
        {
            if (autumnScene.IsValid() && autumnScene.isLoaded)
                EditorSceneManager.CloseScene(autumnScene, true);
            if (mainMenuScene.IsValid() && mainMenuScene.isLoaded)
                EditorSceneManager.CloseScene(mainMenuScene, true);
        }

        EditorSceneManager.MarkSceneDirty(destScene);
        EditorSceneManager.SaveScene(destScene, targetPath);

        if (!openAfterBuild)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 10 (UI Systems, Scoring & End Screens - 6 ช่อง) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static WeekBoothDriver BuildWeek10MainMenuUiBooth(
        Scene mainMenuScene,
        Transform boothsRoot,
        Sprite panelSprite,
        int index,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH,
        float stageScale,
        float canvasWorldH)
    {
        GameObject boothObj = new GameObject("Booth_01_MainMenuUI");
        boothObj.transform.SetParent(boothsRoot, false);
        boothObj.transform.position = new Vector3(worldCenterX, viewportY, 0f);

        CreateBoothFrameSprites(boothObj.transform, panelSprite, boothW, boothH, new Color(0.92f, 0.38f, 0.56f, 1f));

        GameObject viewportRoot = new GameObject("ViewportRoot");
        viewportRoot.transform.SetParent(boothObj.transform, false);
        viewportRoot.AddComponent<SortingGroup>().sortingOrder = 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

        GameObject bgContent = new GameObject("MainMenuBackdrop");
        bgContent.transform.SetParent(viewportRoot.transform, false);

        GameObject uiLayer = new GameObject("WorldUiLayer");
        uiLayer.transform.SetParent(viewportRoot.transform, false);

        Canvas clonedCanvas = null;
        ShowcaseUiScreenRefs screenRefs = new ShowcaseUiScreenRefs();

        foreach (GameObject root in mainMenuScene.GetRootGameObjects())
        {
            if (root == null) continue;
            if (root.GetComponent<Camera>() != null || root.GetComponent<AudioManager>() != null) continue;
            if (root.GetComponent<UnityEngine.EventSystems.EventSystem>() != null) continue;
            if (root.GetComponent<StageCutsceneController>() != null && root.GetComponentInChildren<Canvas>(true) == null && root.GetComponentInChildren<SpriteRenderer>(true) == null)
                continue;

            bool hasCanvas = root.GetComponentInChildren<Canvas>(true) != null;
            Transform dstParent = hasCanvas ? uiLayer.transform : bgContent.transform;
            GameObject clone = UnityEngine.Object.Instantiate(root, dstParent, false);
            clone.name = root.name;

            foreach (var al in clone.GetComponentsInChildren<AudioListener>(true)) UnityEngine.Object.DestroyImmediate(al);
            foreach (var cam in clone.GetComponentsInChildren<Camera>(true)) UnityEngine.Object.DestroyImmediate(cam.gameObject);
            foreach (var cs in clone.GetComponentsInChildren<StageCutsceneController>(true)) UnityEngine.Object.DestroyImmediate(cs);
            foreach (var cd in clone.GetComponentsInChildren<ComboDisplay>(true)) UnityEngine.Object.DestroyImmediate(cd);
            foreach (var mm in clone.GetComponentsInChildren<MainMenuController>(true)) mm.enabled = false;
            foreach (var am in clone.GetComponentsInChildren<AudioManager>(true)) UnityEngine.Object.DestroyImmediate(am.gameObject);
            foreach (var gr in clone.GetComponentsInChildren<GraphicRaycaster>(true)) gr.enabled = false;
        }

        StripWeek08GameplayStraysKeepWeather(bgContent.transform, viewportRoot.transform.position.x);
        bgContent.transform.localPosition = Vector3.zero;
        bgContent.transform.localScale = new Vector3(stageScale, stageScale, 1f);
        ApplyMaskAndParticleHierarchyScaling(bgContent.transform);

        // อ้างอิง MainMenuController จาก Scene ต้นฉบับ แล้ว Map ชื่อ Object ไปยัง Canvas ที่โคลนมาใน uiLayer (กัน cross-root reference หาย)
        MainMenuController srcMm = null;
        foreach (GameObject root in mainMenuScene.GetRootGameObjects())
        {
            srcMm = root.GetComponentInChildren<MainMenuController>(true);
            if (srcMm != null) break;
        }

        if (srcMm != null)
        {
            var soMm = new SerializedObject(srcMm);
            var srcTitle = soMm.FindProperty("titlePanel")?.objectReferenceValue as GameObject;
            var srcBoard = soMm.FindProperty("leaderboardPanel")?.objectReferenceValue as GameObject;
            var srcP1 = soMm.FindProperty("player1Text")?.objectReferenceValue as TextMeshProUGUI;
            var srcP2 = soMm.FindProperty("player2Text")?.objectReferenceValue as TextMeshProUGUI;
            var srcCursor = soMm.FindProperty("balloonCursor")?.objectReferenceValue as RectTransform;

            if (srcTitle != null) screenRefs.titlePanel = FindChildPanelByExactName(uiLayer.transform, srcTitle.name);
            if (srcBoard != null) screenRefs.leaderboardScreen = FindChildPanelByExactName(uiLayer.transform, srcBoard.name);
            if (srcP1 != null) screenRefs.player1Text = FindChildComponentByExactName<TextMeshProUGUI>(uiLayer.transform, srcP1.gameObject.name);
            if (srcP2 != null) screenRefs.player2Text = FindChildComponentByExactName<TextMeshProUGUI>(uiLayer.transform, srcP2.gameObject.name);
            if (srcCursor != null) screenRefs.balloonCursor = FindChildComponentByExactName<RectTransform>(uiLayer.transform, srcCursor.gameObject.name);

            screenRefs.selectedColor = soMm.FindProperty("selectedColor")?.colorValue ?? Color.yellow;
            screenRefs.unselectedColor = soMm.FindProperty("unselectedColor")?.colorValue ?? Color.white;
            var xOffProp = soMm.FindProperty("balloonXOffset");
            if (xOffProp != null) screenRefs.balloonXOffset = xOffProp.floatValue;
        }

        if (screenRefs.titlePanel == null) screenRefs.titlePanel = FindChildPanelByKeyword(uiLayer.transform, "TitlePanel");
        if (screenRefs.leaderboardScreen == null) screenRefs.leaderboardScreen = FindChildPanelByKeyword(uiLayer.transform, "Leaderboard");
        if (screenRefs.balloonCursor == null) screenRefs.balloonCursor = FindChildPanelByKeyword(uiLayer.transform, "BalloonCursor")?.GetComponent<RectTransform>();

        var mmCtrl = bgContent.GetComponentInChildren<MainMenuController>(true);
        if (mmCtrl != null) UnityEngine.Object.DestroyImmediate(mmCtrl);

        var lbUi = uiLayer.GetComponentInChildren<LeaderboardUI>(true);
        if (lbUi != null)
        {
            ExtractLeaderboardRefs(lbUi, screenRefs);
            lbUi.enabled = false;
        }

        clonedCanvas = uiLayer.GetComponentInChildren<Canvas>(true);
        if (clonedCanvas != null)
        {
            ConfigureWorldSpaceBoothCanvas(clonedCanvas, canvasWorldH, boothW, boothH, sortingOrder: 25);
        }

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = "ช่อง 1 : MainMenu UI & Cursor";
        driver.accentColor = new Color(0.92f, 0.38f, 0.56f, 1f);
        driver.programmerText = "• MainMenuController สลับ 1P / 2P & BalloonCursor\n• Attract Mode 8s สลับหน้า Title ↔ Top 5 อัตโนมัติ";
        driver.soundText = "• seButtonClick ตอนกดเลื่อน Shift / ↑↓\n• bgmMainMenu คลอหน้าเมนูหลัก";
        driver.vfxText = "• ป้าย Title & Balloon Cursor จาก MainMenu.unity จริง";
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY, -10f);
        driver.focusOrthoSize = 2.02f;

        driver.mode = WeekBoothMode.UiMainMenuAttract;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = bgContent.transform;
        driver.stageScale = stageScale;
        driver.uiScreens = screenRefs;
        driver.worldUiCanvas = clonedCanvas;
        driver.uiPopupFont = screenRefs.player1Text != null ? screenRefs.player1Text.font : FindMatchaSquishyFont();
        driver.uiPopupFontMaterial = screenRefs.player1Text != null ? screenRefs.player1Text.fontSharedMaterial : null;

        return driver;
    }

    private static WeekBoothDriver BuildWeek10StageUiBooth(
        Scene autumnScene,
        Scene mainMenuScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        Sprite panelSprite,
        int index,
        string objName,
        string title,
        Color accent,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH,
        float stageScale,
        float canvasWorldH,
        float focusSrcX,
        float focusSrcY,
        WeekBoothMode mode,
        string prog,
        string sound,
        string vfx)
    {
        GameObject boothObj = new GameObject(objName);
        boothObj.transform.SetParent(boothsRoot, false);
        boothObj.transform.position = new Vector3(worldCenterX, viewportY, 0f);

        CreateBoothFrameSprites(boothObj.transform, panelSprite, boothW, boothH, accent);

        GameObject viewportRoot = new GameObject("ViewportRoot");
        viewportRoot.transform.SetParent(boothObj.transform, false);
        viewportRoot.AddComponent<SortingGroup>().sortingOrder = 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;
        CloneAutumnSceneryOnly(autumnScene, refs, stageContent.transform);
        StripWeek08GameplayStraysKeepWeather(stageContent.transform, 0.00f);

        Transform actorTf = null;
        Animator mamaAnim = null;
        LineRenderer verticalRope = null;
        ArrowShooter shooter = null;
        GameObject heldMeatVisual = null;
        Transform meatSpawnPt = null;
        Wolf wolfTpl = null;

        // สำหรับช่อง Score/Combo และ GameOver เราวางตัวละครแม่หมูจริงด้วย
        if ((mode == WeekBoothMode.ScoreAndComboSystem || mode == WeekBoothMode.UiGameOverFlow || mode == WeekBoothMode.UiGameplayHudLive) && refs.player != null)
        {
            GameObject clonedPlayer = UnityEngine.Object.Instantiate(refs.player.gameObject, stageContent.transform, true);
            clonedPlayer.name = refs.player.gameObject.name;
            var clonedPc = clonedPlayer.GetComponent<PlayerController>();
            mamaAnim = clonedPc != null && clonedPc.MamaPigRenderer != null
                ? clonedPc.MamaPigRenderer.GetComponent<Animator>()
                : clonedPlayer.GetComponentInChildren<Animator>(true);

            DisablePlayerCombatAndPhysicsForBooth(clonedPlayer);
            var er = clonedPlayer.GetComponent<ElevatorRope>();
            if (er != null) er.enabled = false;

            shooter = clonedPlayer.GetComponent<ArrowShooter>();
            if (shooter != null)
            {
                bool enableShooting = mode == WeekBoothMode.ScoreAndComboSystem;
                shooter.enabled = enableShooting;
                shooter.showcaseFxScale = stageScale;
                shooter.showcaseFxParent = viewportRoot.transform;
            }

            if (clonedPc != null)
            {
                var soPc = new SerializedObject(clonedPc);
                heldMeatVisual = soPc.FindProperty("heldMeatVisual")?.objectReferenceValue as GameObject;
                meatSpawnPt = soPc.FindProperty("meatSpawnPoint")?.objectReferenceValue as Transform;
                if (heldMeatVisual != null) heldMeatVisual.SetActive(false);
            }

            verticalRope = CreateSimpleVerticalRope(stageContent.transform, refs.ropeLine, refs.ropeWidth * stageScale);
            actorTf = clonedPlayer.transform;
        }

        if (mode == WeekBoothMode.ScoreAndComboSystem && extra.wolfPrefab != null)
        {
            wolfTpl = UnityEngine.Object.Instantiate(extra.wolfPrefab, stageContent.transform);
            wolfTpl.name = "[BoothScoreWolfTemplate]";
            wolfTpl.gameObject.SetActive(false);
        }

        stageContent.transform.localPosition = new Vector3(-focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        stageContent.transform.localScale = new Vector3(stageScale, stageScale, 1f);
        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        // โคลน Canvas จริงจาก Autumn.unity (พร้อม Fallback จาก MainMenu / Retro TMP หาก Screen ใดยังว่าง)
        GameObject uiLayer = new GameObject("WorldUiLayer");
        uiLayer.transform.SetParent(viewportRoot.transform, false);

        CloneStageCanvasAndWireUi(
            autumnScene,
            mainMenuScene,
            uiLayer.transform,
            canvasWorldH,
            boothW,
            boothH,
            mode,
            out Canvas clonedCanvas,
            out ShowcaseUiHudRefs hudRefs,
            out ShowcaseUiScreenRefs screenRefs,
            out TMP_FontAsset popupFont,
            out Material popupMat);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = title;
        driver.accentColor = accent;
        driver.programmerText = prog;
        driver.soundText = sound;
        driver.vfxText = vfx;
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY, -10f);
        driver.focusOrthoSize = 2.02f;

        driver.mode = mode;
        driver.actorTransform = actorTf;
        driver.mamaAnimator = mamaAnim;
        driver.simpleVerticalRope = verticalRope;
        driver.arrowShooter = shooter;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;
        driver.meatPrefab = extra.meatPrefab;
        driver.meatSpawnPoint = meatSpawnPt;
        driver.heldMeatVisual = heldMeatVisual;
        driver.wolfTemplate = wolfTpl;

        driver.stageScale = stageScale;
        driver.minLocalY = refs.minY;
        driver.maxLocalY = refs.maxY;
        driver.moveSpeed = refs.moveSpeed;
        driver.pulleyLocalY = refs.pulleyY;
        driver.gondolaLocalOffset = refs.gondolaOffset;
        driver.groundLocalY = -3.75f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;
        driver.shootAnimName = refs.shootAnim;
        driver.idleAnimName = refs.idleAnim;
        driver.deadAnimName = refs.deadAnim;
        driver.shootSpriteTime = refs.shootSpriteTime;

        driver.uiHud = hudRefs;
        driver.uiScreens = screenRefs;
        driver.worldUiCanvas = clonedCanvas;
        driver.uiPopupFont = popupFont;
        driver.uiPopupFontMaterial = popupMat;

        return driver;
    }

    private static void CloneStageCanvasAndWireUi(
        Scene autumnScene,
        Scene mainMenuScene,
        Transform uiParent,
        float canvasWorldH,
        float boothW,
        float boothH,
        WeekBoothMode mode,
        out Canvas clonedCanvas,
        out ShowcaseUiHudRefs hudRefs,
        out ShowcaseUiScreenRefs screenRefs,
        out TMP_FontAsset popupFont,
        out Material popupMat)
    {
        clonedCanvas = null;
        hudRefs = new ShowcaseUiHudRefs();
        screenRefs = new ShowcaseUiScreenRefs();
        popupFont = FindMatchaSquishyFont();
        popupMat = null;

        GameObject srcCanvasRoot = null;
        foreach (GameObject root in autumnScene.GetRootGameObjects())
        {
            if (root == null) continue;
            if (root.GetComponentInChildren<UIManager>(true) != null || root.GetComponentInChildren<Canvas>(true) != null)
            {
                srcCanvasRoot = root;
                break;
            }
        }

        if (srcCanvasRoot != null)
        {
            GameObject clonedRoot = UnityEngine.Object.Instantiate(srcCanvasRoot, uiParent, false);
            clonedRoot.name = srcCanvasRoot.name;
            foreach (var gr in clonedRoot.GetComponentsInChildren<GraphicRaycaster>(true)) gr.enabled = false;
            foreach (var al in clonedRoot.GetComponentsInChildren<AudioListener>(true)) UnityEngine.Object.DestroyImmediate(al);
            foreach (var cd in clonedRoot.GetComponentsInChildren<ComboDisplay>(true)) UnityEngine.Object.DestroyImmediate(cd);
            foreach (var gm in clonedRoot.GetComponentsInChildren<GameManager>(true)) UnityEngine.Object.DestroyImmediate(gm);
            foreach (var sm in clonedRoot.GetComponentsInChildren<ScoreManager>(true)) UnityEngine.Object.DestroyImmediate(sm);
            foreach (var gb in clonedRoot.GetComponentsInChildren<GameBootstrap>(true)) UnityEngine.Object.DestroyImmediate(gb);
            foreach (var sfc in clonedRoot.GetComponentsInChildren<StageFlowController>(true)) UnityEngine.Object.DestroyImmediate(sfc);
            foreach (var wt in clonedRoot.GetComponentsInChildren<WolfTracker>(true)) UnityEngine.Object.DestroyImmediate(wt);

            clonedCanvas = clonedRoot.GetComponentInChildren<Canvas>(true);
            var uiMgr = clonedRoot.GetComponentInChildren<UIManager>(true);
            if (uiMgr != null)
            {
                var soUi = new SerializedObject(uiMgr);
                hudRefs.scoreText = soUi.FindProperty("scoreText")?.objectReferenceValue as TextMeshProUGUI;
                hudRefs.highScoreText = soUi.FindProperty("highScoreText")?.objectReferenceValue as TextMeshProUGUI;
                hudRefs.livesText = soUi.FindProperty("livesText")?.objectReferenceValue as TextMeshProUGUI;
                hudRefs.livesContainer = soUi.FindProperty("livesContainer")?.objectReferenceValue as Transform;
                hudRefs.lifeIconPrefab = soUi.FindProperty("lifeIconPrefab")?.objectReferenceValue as GameObject;
                hudRefs.stageText = soUi.FindProperty("stageText")?.objectReferenceValue as TextMeshProUGUI;
                hudRefs.wolfIcon = soUi.FindProperty("wolfIcon")?.objectReferenceValue as GameObject;
                hudRefs.remainingWolvesText = soUi.FindProperty("remainingWolvesText")?.objectReferenceValue as TextMeshProUGUI;
                hudRefs.cliffCounterPanel = soUi.FindProperty("cliffCounterPanel")?.objectReferenceValue as GameObject;
                hudRefs.cliffCounterText = soUi.FindProperty("cliffCounterText")?.objectReferenceValue as TextMeshProUGUI;

                SerializedProperty iconsProp = soUi.FindProperty("lifeIcons");
                if (iconsProp != null && iconsProp.isArray)
                {
                    for (int k = 0; k < iconsProp.arraySize; k++)
                    {
                        var iconGo = iconsProp.GetArrayElementAtIndex(k).objectReferenceValue as GameObject;
                        if (iconGo != null) hudRefs.lifeIcons.Add(iconGo);
                    }
                }
                if (hudRefs.lifeIcons.Count == 0 && hudRefs.livesContainer != null)
                {
                    for (int k = 0; k < hudRefs.livesContainer.childCount; k++)
                        hudRefs.lifeIcons.Add(hudRefs.livesContainer.GetChild(k).gameObject);
                }

                screenRefs.titlePanel = soUi.FindProperty("titleScreen")?.objectReferenceValue as GameObject;
                screenRefs.stageClearScreen = soUi.FindProperty("stageClearScreen")?.objectReferenceValue as GameObject;
                screenRefs.gameOverScreen = soUi.FindProperty("gameOverScreen")?.objectReferenceValue as GameObject;
                screenRefs.bonusResultPanel = soUi.FindProperty("bonusResultPanel")?.objectReferenceValue as GameObject;
                screenRefs.nameEntryScreen = soUi.FindProperty("nameEntryScreen")?.objectReferenceValue as GameObject;
                screenRefs.leaderboardScreen = soUi.FindProperty("leaderboardScreen")?.objectReferenceValue as GameObject;

                uiMgr.enabled = false;
            }

            if (hudRefs.scoreText != null && hudRefs.scoreText.font != null)
            {
                popupFont = hudRefs.scoreText.font;
                popupMat = hudRefs.scoreText.fontSharedMaterial;
            }
            else if (hudRefs.stageText != null && hudRefs.stageText.font != null)
            {
                popupFont = hudRefs.stageText.font;
                popupMat = hudRefs.stageText.fontSharedMaterial;
            }

            var nameUi = clonedRoot.GetComponentInChildren<NameEntryUI>(true);
            if (nameUi != null)
            {
                if (screenRefs.nameEntryScreen == null) screenRefs.nameEntryScreen = nameUi.gameObject;
                var soNe = new SerializedObject(nameUi);
                SerializedProperty charsProp = soNe.FindProperty("charTexts");
                if (charsProp != null && charsProp.isArray && charsProp.arraySize > 0)
                {
                    screenRefs.nameCharTexts = new TextMeshProUGUI[charsProp.arraySize];
                    for (int k = 0; k < charsProp.arraySize; k++)
                        screenRefs.nameCharTexts[k] = charsProp.GetArrayElementAtIndex(k).objectReferenceValue as TextMeshProUGUI;
                }
                screenRefs.namePromptText = soNe.FindProperty("promptText")?.objectReferenceValue as TextMeshProUGUI;
                nameUi.enabled = false;
            }

            var lbUi = clonedRoot.GetComponentInChildren<LeaderboardUI>(true);
            if (lbUi != null)
            {
                if (screenRefs.leaderboardScreen == null) screenRefs.leaderboardScreen = lbUi.gameObject;
                ExtractLeaderboardRefs(lbUi, screenRefs);
                lbUi.enabled = false;
            }
        }

        if (clonedCanvas == null)
        {
            GameObject cGo = new GameObject("ShowcaseFallbackCanvas", typeof(RectTransform), typeof(Canvas));
            cGo.transform.SetParent(uiParent, false);
            clonedCanvas = cGo.GetComponent<Canvas>();
        }

        ConfigureWorldSpaceBoothCanvas(clonedCanvas, canvasWorldH, boothW, boothH, sortingOrder: 25);
        Transform uiScreenParent = clonedCanvas.transform.Find("[BoothUiClipRect]/[Ref16x9Frame]") ?? clonedCanvas.transform;

        // ซ่อนหน้า Screens ที่ไม่ได้ใช้ในช่องนี้ให้สะอาดก่อน
        if (screenRefs.titlePanel != null) screenRefs.titlePanel.SetActive(false);
        if (screenRefs.stageClearScreen != null) screenRefs.stageClearScreen.SetActive(false);
        if (screenRefs.gameOverScreen != null) screenRefs.gameOverScreen.SetActive(false);
        if (screenRefs.bonusResultPanel != null) screenRefs.bonusResultPanel.SetActive(false);
        if (screenRefs.nameEntryScreen != null) screenRefs.nameEntryScreen.SetActive(false);
        if (screenRefs.leaderboardScreen != null) screenRefs.leaderboardScreen.SetActive(false);

        // สำหรับช่อง 4 (Stage Clear), ช่อง 5 (GameOver), ช่อง 6 (NameEntry/Leaderboard): ปิด HUD ปกติออกหากบังตาหรือคงไว้เฉพาะช่องที่จำเป็น
        bool keepHud = mode == WeekBoothMode.UiGameplayHudLive
                    || mode == WeekBoothMode.ScoreAndComboSystem
                    || mode == WeekBoothMode.UiStageClearBonus;
        SetHudGroupActive(hudRefs, keepHud);

        if (mode == WeekBoothMode.ScoreAndComboSystem)
        {
            if (hudRefs.wolfIcon != null) hudRefs.wolfIcon.SetActive(false);
            if (hudRefs.remainingWolvesText != null) hudRefs.remainingWolvesText.gameObject.SetActive(false);
            if (hudRefs.cliffCounterPanel != null) hudRefs.cliffCounterPanel.SetActive(false);
        }

        // เตรียม Screens ที่เฉพาะเจาะจงแต่ละช่อง (ใช้ของจริงจาก Scene เป็นหลัก + Fallback อัตโนมัติถ้า Scene เดิมไม่ได้วางไว้)
        if (mode == WeekBoothMode.UiStageClearBonus)
        {
            if (screenRefs.stageClearScreen == null)
                screenRefs.stageClearScreen = FindChildPanelByKeyword(clonedCanvas.transform, "StageClear");
            if (screenRefs.stageClearScreen == null)
                screenRefs.stageClearScreen = CreateRetroScreenBanner(uiScreenParent, "FallbackStageClear", "STAGE CLEAR!", "BONUS SCORE READY", new Color(0.10f, 0.20f, 0.48f, 0.86f), new Color(1f, 0.92f, 0.25f, 1f), popupFont, popupMat, out _);

            CreateBonusTransitionUiOverlay(uiScreenParent, popupFont, popupMat, screenRefs);
        }
        else if (mode == WeekBoothMode.UiGameOverFlow)
        {
            if (screenRefs.gameOverScreen == null)
                screenRefs.gameOverScreen = FindChildPanelByKeyword(clonedCanvas.transform, "GameOver");
            if (screenRefs.gameOverScreen == null)
                screenRefs.gameOverScreen = CreateRetroScreenBanner(uiScreenParent, "FallbackGameOver", "GAME OVER", "THANK YOU FOR PLAYING", new Color(0.05f, 0.04f, 0.08f, 0.78f), new Color(1f, 0.28f, 0.24f, 1f), popupFont, popupMat, out _);

            screenRefs.gameOverFlowHintText = CreateBottomHintLabel(uiScreenParent, "GameOverFlowHint", "", popupFont, popupMat);
        }
        else if (mode == WeekBoothMode.UiNameEntryAndBoard)
        {
            if (screenRefs.nameEntryScreen == null)
                screenRefs.nameEntryScreen = FindChildPanelByKeyword(clonedCanvas.transform, "NameEntry");
            if (screenRefs.nameEntryScreen == null || screenRefs.nameCharTexts == null || screenRefs.nameCharTexts.Length < 3)
            {
                screenRefs.nameEntryScreen = CreateFallbackNameEntryScreen(uiScreenParent, popupFont, popupMat, out TextMeshProUGUI[] chars, out TextMeshProUGUI prompt);
                screenRefs.nameCharTexts = chars;
                screenRefs.namePromptText = prompt;
            }

            if (screenRefs.leaderboardScreen == null)
            {
                screenRefs.leaderboardScreen = CloneLeaderboardPanelFromMainMenu(mainMenuScene, uiScreenParent, screenRefs);
            }
            if (screenRefs.leaderboardScreen == null)
            {
                screenRefs.leaderboardScreen = CreateFallbackLeaderboardScreen(uiScreenParent, popupFont, popupMat, screenRefs);
            }
        }
    }

    private static void ConfigureWorldSpaceBoothCanvas(Canvas canvas, float targetWorldH, float boothW, float boothH, int sortingOrder)
    {
        if (canvas == null) return;

        // อ่าน ReferenceResolution จริงจาก CanvasScaler ก่อนปิด (ป้องกัน rt.sizeDelta เล็กผิดสัดส่วนใน EditMode ทำให้ UI ใหญ่ทะลุกรอบ!)
        Vector2 refSize = new Vector2(1920f, 1080f);
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            if (scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize &&
                scaler.referenceResolution.x > 100f &&
                scaler.referenceResolution.y > 100f)
            {
                refSize = scaler.referenceResolution;
            }
            scaler.enabled = false;
        }

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvas.overrideSorting = true;
        canvas.sortingLayerName = "Default";
        canvas.sortingOrder = sortingOrder;

        RectTransform rt = canvas.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = refSize;
            rt.localPosition = Vector3.zero;
            rt.localRotation = Quaternion.identity;

            float scaleByH = targetWorldH / refSize.y;
            float scaleByW = (boothW - 0.12f) / refSize.x;
            float s = Mathf.Min(scaleByH, scaleByW);
            rt.localScale = new Vector3(s, s, 1f);

            // สร้าง ClipRect ที่มี RectMask2D ขนาดเท่ากรอบ Booth + Inner Ref16x9Frame ขนาด refSize
            GameObject clipObj = new GameObject("[BoothUiClipRect]", typeof(RectTransform), typeof(RectMask2D));
            RectTransform clipRt = clipObj.GetComponent<RectTransform>();
            clipRt.SetParent(canvas.transform, false);
            clipRt.anchorMin = new Vector2(0.5f, 0.5f);
            clipRt.anchorMax = new Vector2(0.5f, 0.5f);
            clipRt.pivot = new Vector2(0.5f, 0.5f);
            clipRt.sizeDelta = new Vector2(boothW / s, boothH / s);
            clipRt.localPosition = Vector3.zero;
            clipRt.localRotation = Quaternion.identity;
            clipRt.localScale = Vector3.one;

            GameObject frameObj = new GameObject("[Ref16x9Frame]", typeof(RectTransform));
            RectTransform frameRt = frameObj.GetComponent<RectTransform>();
            frameRt.SetParent(clipRt, false);
            frameRt.anchorMin = new Vector2(0.5f, 0.5f);
            frameRt.anchorMax = new Vector2(0.5f, 0.5f);
            frameRt.pivot = new Vector2(0.5f, 0.5f);
            frameRt.sizeDelta = refSize;
            frameRt.localPosition = Vector3.zero;
            frameRt.localRotation = Quaternion.identity;
            frameRt.localScale = Vector3.one;

            var childrenToMove = new List<Transform>();
            for (int i = 0; i < canvas.transform.childCount; i++)
            {
                Transform ch = canvas.transform.GetChild(i);
                if (ch != clipRt) childrenToMove.Add(ch);
            }
            for (int i = 0; i < childrenToMove.Count; i++)
            {
                childrenToMove[i].SetParent(frameRt, false);
            }
        }
    }

    private static void ExtractLeaderboardRefs(LeaderboardUI lbUi, ShowcaseUiScreenRefs screenRefs)
    {
        if (lbUi == null || screenRefs == null) return;
        var soLb = new SerializedObject(lbUi);
        screenRefs.rankTexts = ExtractTmpArray(soLb.FindProperty("rankTexts"));
        screenRefs.scoreTexts = ExtractTmpArray(soLb.FindProperty("scoreTexts"));
        screenRefs.nameTexts = ExtractTmpArray(soLb.FindProperty("nameTexts"));
        screenRefs.stageTexts = ExtractTmpArray(soLb.FindProperty("stageTexts"));
    }

    private static TextMeshProUGUI[] ExtractTmpArray(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return Array.Empty<TextMeshProUGUI>();
        var list = new TextMeshProUGUI[prop.arraySize];
        for (int i = 0; i < prop.arraySize; i++)
            list[i] = prop.GetArrayElementAtIndex(i).objectReferenceValue as TextMeshProUGUI;
        return list;
    }

    private static void SetHudGroupActive(ShowcaseUiHudRefs hud, bool active)
    {
        if (hud == null) return;
        if (hud.scoreText != null) hud.scoreText.gameObject.SetActive(active);
        if (hud.highScoreText != null) hud.highScoreText.gameObject.SetActive(active);
        if (hud.stageText != null) hud.stageText.gameObject.SetActive(active);
        if (hud.livesContainer != null) hud.livesContainer.gameObject.SetActive(active);
        if (hud.livesText != null) hud.livesText.gameObject.SetActive(false);
        if (hud.wolfIcon != null) hud.wolfIcon.SetActive(active);
        if (hud.remainingWolvesText != null) hud.remainingWolvesText.gameObject.SetActive(active);
        if (hud.cliffCounterPanel != null) hud.cliffCounterPanel.SetActive(active);
    }

    private static GameObject FindChildPanelByExactName(Transform root, string exactName)
    {
        if (root == null || string.IsNullOrEmpty(exactName)) return null;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t != root && string.Equals(t.name, exactName, StringComparison.Ordinal))
                return t.gameObject;
        }
        return null;
    }

    private static T FindChildComponentByExactName<T>(Transform root, string exactName) where T : Component
    {
        var go = FindChildPanelByExactName(root, exactName);
        return go != null ? go.GetComponent<T>() : null;
    }

    private static GameObject FindChildPanelByKeyword(Transform root, string keyword)
    {
        if (root == null) return null;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t != root && t.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                return t.gameObject;
        }
        return null;
    }

    private static GameObject CloneLeaderboardPanelFromMainMenu(Scene mainMenuScene, Transform targetCanvasTf, ShowcaseUiScreenRefs screenRefs)
    {
        if (!mainMenuScene.IsValid() || !mainMenuScene.isLoaded) return null;

        foreach (GameObject root in mainMenuScene.GetRootGameObjects())
        {
            var mm = root.GetComponentInChildren<MainMenuController>(true);
            if (mm == null) continue;

            var soMm = new SerializedObject(mm);
            var lbGo = soMm.FindProperty("leaderboardPanel")?.objectReferenceValue as GameObject;
            if (lbGo == null)
            {
                var lbComp = root.GetComponentInChildren<LeaderboardUI>(true);
                if (lbComp != null) lbGo = lbComp.gameObject;
            }
            if (lbGo == null) continue;

            GameObject clonedPanel = UnityEngine.Object.Instantiate(lbGo, targetCanvasTf, false);
            clonedPanel.name = lbGo.name;
            clonedPanel.transform.localScale = Vector3.one;
            var lbUi = clonedPanel.GetComponentInChildren<LeaderboardUI>(true);
            if (lbUi != null)
            {
                ExtractLeaderboardRefs(lbUi, screenRefs);
                lbUi.enabled = false;
            }
            clonedPanel.SetActive(false);
            return clonedPanel;
        }
        return null;
    }

    private static void CreateBonusTransitionUiOverlay(Transform canvasTf, TMP_FontAsset font, Material fontMat, ShowcaseUiScreenRefs screenRefs)
    {
        var overlay = new GameObject("BonusTransitionOverlay", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(canvasTf, false);
        var rt = overlay.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = overlay.GetComponent<Image>();
        img.color = new Color(0.06f, 0.14f, 0.42f, 0.88f);
        img.raycastTarget = false;

        var textObj = new GameObject("BonusMessageText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(overlay.transform, false);
        var trt = textObj.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.05f, 0.34f);
        trt.anchorMax = new Vector2(0.95f, 0.66f);
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        var tmp = textObj.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        if (fontMat != null) tmp.fontSharedMaterial = fontMat;
        tmp.fontSize = 64f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.characterSpacing = 10f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.95f, 0.68f, 0.10f, 1f);
        tmp.raycastTarget = false;

        overlay.SetActive(false);
        screenRefs.bonusTransitionOverlay = overlay;
        screenRefs.bonusTransitionLineText = tmp;
    }

    private static GameObject CreateRetroScreenBanner(
        Transform canvasTf,
        string name,
        string mainTitle,
        string subTitle,
        Color panelColor,
        Color titleColor,
        TMP_FontAsset font,
        Material fontMat,
        out TextMeshProUGUI titleTmp)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasTf, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var bg = panel.GetComponent<Image>();
        bg.color = panelColor;
        bg.raycastTarget = false;

        titleTmp = CreateCanvasTmp(panel.transform, "MainTitle", mainTitle, 96f, titleColor, font, fontMat,
            new Vector2(0.06f, 0.48f), new Vector2(0.94f, 0.72f));
        CreateCanvasTmp(panel.transform, "SubTitle", subTitle, 44f, Color.white, font, fontMat,
            new Vector2(0.06f, 0.28f), new Vector2(0.94f, 0.45f));

        panel.SetActive(false);
        return panel;
    }

    private static TextMeshProUGUI CreateBottomHintLabel(Transform canvasTf, string name, string text, TMP_FontAsset font, Material fontMat)
    {
        var tmp = CreateCanvasTmp(canvasTf, name, text, 34f, new Color(1f, 0.90f, 0.42f, 1f), font, fontMat,
            new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.18f));
        tmp.gameObject.SetActive(false);
        return tmp;
    }

    private static GameObject CreateFallbackNameEntryScreen(
        Transform canvasTf,
        TMP_FontAsset font,
        Material fontMat,
        out TextMeshProUGUI[] charTexts,
        out TextMeshProUGUI promptText)
    {
        var panel = new GameObject("NameEntryScreen", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasTf, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var bg = panel.GetComponent<Image>();
        bg.color = new Color(0.05f, 0.07f, 0.16f, 0.92f);
        bg.raycastTarget = false;

        promptText = CreateCanvasTmp(panel.transform, "PromptText", "CONGRATULATIONS!\nENTER YOUR INITIALS (UP/DOWN + FIRE)", 42f,
            new Color(0.35f, 0.92f, 1f, 1f), font, fontMat, new Vector2(0.06f, 0.64f), new Vector2(0.94f, 0.88f));

        charTexts = new TextMeshProUGUI[3];
        float[] xs = { 0.34f, 0.50f, 0.66f };
        for (int i = 0; i < 3; i++)
        {
            charTexts[i] = CreateCanvasTmp(panel.transform, $"Char_{i}", "_", 120f, Color.yellow, font, fontMat,
                new Vector2(xs[i] - 0.07f, 0.30f), new Vector2(xs[i] + 0.07f, 0.56f));
        }

        CreateCanvasTmp(panel.transform, "ControlsHint", "[UP/DOWN] CHANGE CHAR   |   [SPACE] CONFIRM", 30f,
            new Color(0.88f, 0.88f, 0.88f, 1f), font, fontMat, new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.24f));

        panel.SetActive(false);
        return panel;
    }

    private static GameObject CreateFallbackLeaderboardScreen(
        Transform canvasTf,
        TMP_FontAsset font,
        Material fontMat,
        ShowcaseUiScreenRefs screenRefs)
    {
        var panel = new GameObject("LeaderboardScreen", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasTf, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var bg = panel.GetComponent<Image>();
        bg.color = new Color(0.04f, 0.05f, 0.14f, 0.92f);
        bg.raycastTarget = false;

        CreateCanvasTmp(panel.transform, "BoardTitle", "TOP 5 HIGH SCORES", 52f, new Color(1f, 0.82f, 0.20f, 1f), font, fontMat,
            new Vector2(0.10f, 0.78f), new Vector2(0.90f, 0.93f));

        screenRefs.rankTexts = new TextMeshProUGUI[5];
        screenRefs.scoreTexts = new TextMeshProUGUI[5];
        screenRefs.nameTexts = new TextMeshProUGUI[5];
        screenRefs.stageTexts = new TextMeshProUGUI[5];

        for (int i = 0; i < 5; i++)
        {
            float yMax = 0.74f - (i * 0.125f);
            float yMin = yMax - 0.10f;
            Color rowCol = i == 0 ? new Color(1f, 0.88f, 0.32f, 1f) : Color.white;
            screenRefs.rankTexts[i] = CreateCanvasTmp(panel.transform, $"Rank_{i}", $"{i + 1}", 38f, rowCol, font, fontMat, new Vector2(0.08f, yMin), new Vector2(0.22f, yMax));
            screenRefs.scoreTexts[i] = CreateCanvasTmp(panel.transform, $"Score_{i}", "0", 38f, rowCol, font, fontMat, new Vector2(0.24f, yMin), new Vector2(0.48f, yMax));
            screenRefs.nameTexts[i] = CreateCanvasTmp(panel.transform, $"Name_{i}", "AAA", 38f, rowCol, font, fontMat, new Vector2(0.50f, yMin), new Vector2(0.68f, yMax));
            screenRefs.stageTexts[i] = CreateCanvasTmp(panel.transform, $"Stage_{i}", "STAGE 1", 36f, rowCol, font, fontMat, new Vector2(0.70f, yMin), new Vector2(0.92f, yMax));
        }

        panel.SetActive(false);
        return panel;
    }

    private static TextMeshProUGUI CreateCanvasTmp(
        Transform parent,
        string name,
        string text,
        float fontSize,
        Color col,
        TMP_FontAsset font,
        Material fontMat,
        Vector2 anchorMin,
        Vector2 anchorMax)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        var rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var tmp = obj.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        if (fontMat != null) tmp.fontSharedMaterial = fontMat;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = col;
        tmp.raycastTarget = false;
        return tmp;
    }
}
#endif
