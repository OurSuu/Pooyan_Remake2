#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static partial class WeekPresentationBuilder
{
    private struct Week09CutsceneDefinition
    {
        public string scenePath;
        public string objName;
        public string cutsceneTitle;
        public string detailSummary;
        public Color accent;
        public ShowcaseCutsceneKind cutsceneKind;
        public int stageNumber;
        public int audioThemeIndex;
        public bool isMainMenu;
    }

    private static bool BuildWeek09CutscenesGalleryScene(WeekSpec spec, string targetPath, bool openAfterBuild)
    {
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

        Week09CutsceneDefinition[] defs =
        {
            new Week09CutsceneDefinition
            {
                scenePath = SrcMainMenu,
                objName = "Cutscene_01_MainMenu",
                cutsceneTitle = "1/4 : MainMenu — Attract Cutscene (เริ่มเกม)",
                detailSummary = "ลูกหมู 2 ถือลูกโป่งวิ่งตามหมาป่า-แม่หมู แล้วปล่อยลอยไปเป็น UI Select Cursor",
                accent = new Color(0.26f, 0.56f, 0.84f, 1f),
                cutsceneKind = ShowcaseCutsceneKind.MainMenuAttract,
                stageNumber = 0,
                audioThemeIndex = 0,
                isMainMenu = true
            },
            new Week09CutsceneDefinition
            {
                scenePath = SrcAutumn,
                objName = "Cutscene_02_Autumn_Stage1Intro",
                cutsceneTitle = "2/4 : Autumn (Stage 1 Intro) — ลักพาตัวลูกหมู",
                detailSummary = "7.60 วินาที | หมาป่าชาร์จจับลูกหมู 2 (ท่า StealPiglet) -> แม่หมูไล่ตามเข้าป่า",
                accent = new Color(0.84f, 0.44f, 0.16f, 1f),
                cutsceneKind = ShowcaseCutsceneKind.Stage1Intro,
                stageNumber = 1,
                audioThemeIndex = 0,
                isMainMenu = false
            },
            new Week09CutsceneDefinition
            {
                scenePath = SrcSpring,
                objName = "Cutscene_03_Spring_Stage2Intro",
                cutsceneTitle = "3/4 : Spring (Stage 2 Intro) — วิ่งไล่กวดหมาป่า",
                detailSummary = "RunChaseCutsceneRoutine | หมาป่าวิ่งหนีตาตั้ง นำหน้าลูกหมู 1, 2 และแม่หมู",
                accent = new Color(0.36f, 0.72f, 0.34f, 1f),
                cutsceneKind = ShowcaseCutsceneKind.ChaseIntro,
                stageNumber = 2,
                audioThemeIndex = 1,
                isMainMenu = false
            },
            new Week09CutsceneDefinition
            {
                scenePath = SrcRainy,
                objName = "Cutscene_04_Rainy_Stage4Clear",
                cutsceneTitle = "4/4 : Rainy (Stage 4 Clear) — ลดกระเช้า & รวมตัวเข้าโบนัส",
                detailSummary = "StageClearReunionRoutine | กระเช้าพร้อมเชือกจริงลดลงพื้น -> แม่หมู+ลูกหมูวิ่งเข้าโบนัส",
                accent = new Color(0.20f, 0.52f, 0.72f, 1f),
                cutsceneKind = ShowcaseCutsceneKind.ClearReunion,
                stageNumber = 4,
                audioThemeIndex = 4,
                isMainMenu = false
            }
        };

        var openedScenes = new List<Scene>();

        try
        {
            const float worldCenterX = 0.00f;
            const float viewportY = 0.58f;
            const float stageScale = 0.61f;
            const float boothW = 10.75f;
            const float boothH = 5.65f;
            const float focusSrcX = 0.00f;
            const float focusSrcY = 0.00f;

            GameObject boothsRoot = new GameObject("[Week09_CutscenesGalleryBooth]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            GameObject boothObj = new GameObject("Booth_01_AllCutscenesGallery");
            boothObj.transform.SetParent(boothsRoot.transform, false);
            boothObj.transform.position = new Vector3(worldCenterX, viewportY, 0f);

            CreateBoothFrameSprites(boothObj.transform, panelSprite, boothW, boothH, spec.accent);

            GameObject viewportRoot = new GameObject("ViewportRoot");
            viewportRoot.transform.SetParent(boothObj.transform, false);
            viewportRoot.AddComponent<SortingGroup>().sortingOrder = 10;

            GameObject maskObj = new GameObject("BoothMask");
            maskObj.transform.SetParent(viewportRoot.transform, false);
            maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
            maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

            Material ropeMat = Resources.Load<Material>("Material/RopeMaterial");
            var slots = new List<ShowcaseCutsceneSlot>();

            for (int i = 0; i < defs.Length; i++)
            {
                Week09CutsceneDefinition def = defs[i];
                if (!File.Exists(def.scenePath))
                {
                    Debug.LogWarning("[Pooyan 13-Week] ข้าม Cutscene Scene ที่ไม่พบ: " + def.scenePath);
                    continue;
                }

                Scene srcScene = EditorSceneManager.OpenScene(def.scenePath, OpenSceneMode.Additive);
                openedScenes.Add(srcScene);

                bool isFirst = slots.Count == 0;
                ShowcaseCutsceneSlot slot = def.isMainMenu
                    ? CloneMainMenuCutsceneSlot(srcScene, viewportRoot.transform, def, stageScale, boothH, focusSrcX, focusSrcY, isFirst)
                    : CloneStageCutsceneSlot(srcScene, viewportRoot.transform, def, stageScale, focusSrcX, focusSrcY, ropeMat, isFirst);

                if (slot != null)
                    slots.Add(slot);
            }

            var driver = boothObj.AddComponent<WeekBoothDriver>();
            driver.boothIndex = 1;
            driver.channelTitle = "ระบบ Cutscene จริงทั้งหมด (MainMenu -> Clear Reunion)";
            driver.accentColor = spec.accent;
            driver.programmerText = spec.prog;
            driver.soundText = spec.sound;
            driver.vfxText = spec.vfx;
            driver.focusCameraPos = new Vector3(worldCenterX, viewportY, -10f);
            driver.focusOrthoSize = 3.20f;

            driver.mode = WeekBoothMode.CutscenesGallery;
            driver.boothViewportRoot = viewportRoot.transform;
            driver.stageScale = stageScale;
            driver.groundLocalY = -3.75f;
            driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
            driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
            driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;
            driver.cutsceneInterludeDelay = 0.70f;
            driver.cutsceneSlots = slots.ToArray();

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = spec.title;
            stageCtrl.cartoonFont = FindMatchaSquishyFont();
            stageCtrl.headerAccentColor = spec.accent;
            stageCtrl.overviewCamPos = new Vector3(0f, 0f, -10f);
            stageCtrl.overviewOrthoSize = 5.0f;
            stageCtrl.booths = new[] { driver };
            EditorUtility.SetDirty(stageCtrl);
        }
        finally
        {
            for (int i = 0; i < openedScenes.Count; i++)
            {
                if (openedScenes[i].IsValid() && openedScenes[i].isLoaded)
                    EditorSceneManager.CloseScene(openedScenes[i], true);
            }
        }

        EditorSceneManager.MarkSceneDirty(destScene);
        EditorSceneManager.SaveScene(destScene, targetPath);

        if (!openAfterBuild)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 09 (Complete Cutscene System Gallery) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static ShowcaseCutsceneSlot CloneMainMenuCutsceneSlot(
        Scene srcScene,
        Transform viewportRoot,
        Week09CutsceneDefinition def,
        float stageScale,
        float boothH,
        float focusSrcX,
        float focusSrcY,
        bool isInitialActive)
    {
        GameObject themeRoot = new GameObject(def.objName);
        themeRoot.transform.SetParent(viewportRoot, false);
        themeRoot.transform.position = Vector3.zero;
        themeRoot.transform.localScale = Vector3.one;

        StageCutsceneController srcCutscene = null;

        foreach (GameObject root in srcScene.GetRootGameObjects())
        {
            if (root == null) continue;
            if (root.GetComponent<Camera>() != null || root.GetComponent<AudioManager>() != null)
                continue;
            if (root.GetComponent<UnityEngine.EventSystems.EventSystem>() != null)
                continue;

            if (srcCutscene == null)
                srcCutscene = root.GetComponentInChildren<StageCutsceneController>(true);

            // ไม่ต้อง Clone Object ที่ถือ StageCutsceneController เปล่า (จะคัดลอก Component ไปยัง Holder เฉพาะด้านล่าง)
            if (root.GetComponent<StageCutsceneController>() != null && root.GetComponentInChildren<Canvas>(true) == null && root.GetComponentInChildren<SpriteRenderer>(true) == null)
                continue;

            GameObject clonedRoot = Object.Instantiate(root, themeRoot.transform, true);
            clonedRoot.name = root.name;

            // เอา AudioListener, StageCutsceneController เดิม, Raycaster และ Standalone Managers ออก
            foreach (var al in clonedRoot.GetComponentsInChildren<AudioListener>(true)) Object.DestroyImmediate(al);
            foreach (var cam in clonedRoot.GetComponentsInChildren<Camera>(true)) Object.DestroyImmediate(cam.gameObject);
            foreach (var cs in clonedRoot.GetComponentsInChildren<StageCutsceneController>(true)) Object.DestroyImmediate(cs);
            foreach (var am in clonedRoot.GetComponentsInChildren<AudioManager>(true)) Object.DestroyImmediate(am.gameObject);
            foreach (var lb in clonedRoot.GetComponentsInChildren<LeaderboardUI>(true)) lb.enabled = false;
            foreach (var gr in clonedRoot.GetComponentsInChildren<GraphicRaycaster>(true)) gr.enabled = false;
        }

        // แปลง Canvas ของ MainMenu เป็น WorldSpace เพื่อแสดง Logo + 1 PLAYER / 2 PLAYERS + BalloonCursor ในกรอบ 16:9 อย่างแม่นยำ
        MainMenuController clonedMenuCtrl = themeRoot.GetComponentInChildren<MainMenuController>(true);
        if (clonedMenuCtrl != null)
        {
            clonedMenuCtrl.isShowcaseMode = true;
            clonedMenuCtrl.PrepareForShowcaseCutsceneReplay();
            EditorUtility.SetDirty(clonedMenuCtrl);
        }

        foreach (var canvas in themeRoot.GetComponentsInChildren<Canvas>(true))
        {
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null) scaler.enabled = false;

            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvas.overrideSorting = true;
            canvas.sortingLayerName = "Default";
            canvas.sortingOrder = 6;

            RectTransform crt = canvas.GetComponent<RectTransform>();
            if (crt != null)
            {
                Vector2 refSize = crt.sizeDelta;
                if (refSize.y < 100f) refSize = new Vector2(1920f, 1080f);
                crt.sizeDelta = refSize;
                crt.anchorMin = new Vector2(0.5f, 0.5f);
                crt.anchorMax = new Vector2(0.5f, 0.5f);
                crt.pivot = new Vector2(0.5f, 0.5f);
                crt.localPosition = Vector3.zero;
                crt.localRotation = Quaternion.identity;
                float worldCanvasScale = 10.0f / refSize.y;
                crt.localScale = new Vector3(worldCanvasScale, worldCanvasScale, 1f);

                // คลิปขอบบน/ล่างให้พอดีกรอบ boothH
                var mask2D = canvas.GetComponent<RectMask2D>();
                if (mask2D == null) mask2D = canvas.gameObject.AddComponent<RectMask2D>();
                float visibleWorldH = boothH / stageScale;
                float trimY = Mathf.Max(0f, (10.0f - visibleWorldH) * 0.5f * (refSize.y / 10.0f));
                mask2D.padding = new Vector4(0f, trimY, 0f, trimY);
            }
        }

        StripWeek08GameplayStraysKeepWeather(themeRoot.transform, viewportRoot.position.x);

        StageCutsceneController clonedCutscene = CloneCutsceneComponent(srcCutscene, themeRoot.transform);

        themeRoot.transform.localPosition = new Vector3(-focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        themeRoot.transform.localScale = new Vector3(stageScale, stageScale, 1f);

        ApplyMaskAndParticleHierarchyScaling(themeRoot.transform);

        if (clonedCutscene != null)
        {
            clonedCutscene.ConfigureForShowcaseBooth(themeRoot.transform, null, null, clonedMenuCtrl, audioEnabled: false);
            EditorUtility.SetDirty(clonedCutscene);
        }

        themeRoot.SetActive(isInitialActive);

        return new ShowcaseCutsceneSlot
        {
            cutsceneTitle = def.cutsceneTitle,
            detailSummary = def.detailSummary,
            themeAccent = def.accent,
            stageRoot = themeRoot,
            cutsceneController = clonedCutscene,
            cutsceneKind = def.cutsceneKind,
            stageNumber = def.stageNumber,
            playerRef = null,
            elevatorRope = null,
            mainMenuRef = clonedMenuCtrl,
            audioThemeIndex = def.audioThemeIndex
        };
    }

    private static ShowcaseCutsceneSlot CloneStageCutsceneSlot(
        Scene srcScene,
        Transform viewportRoot,
        Week09CutsceneDefinition def,
        float stageScale,
        float focusSrcX,
        float focusSrcY,
        Material ropeMat,
        bool isInitialActive)
    {
        ExtractedAutumnRefs refs = ExtractAutumnRefs(srcScene);

        GameObject themeRoot = new GameObject(def.objName);
        themeRoot.transform.SetParent(viewportRoot, false);
        themeRoot.transform.position = Vector3.zero;
        themeRoot.transform.localScale = Vector3.one;

        CloneAutumnSceneryOnly(srcScene, refs, themeRoot.transform);
        StripWeek08GameplayStraysKeepWeather(themeRoot.transform, viewportRoot.position.x);

        // คัดลอก WolfSpawner (Inactive) เพื่อให้ StageCutsceneController.ExtractSampleVisuals ดึง WolfPrefab ประจำฤดูได้ 100%
        WolfSpawner srcSpawner = null;
        StageCutsceneController srcCutscene = null;
        foreach (GameObject root in srcScene.GetRootGameObjects())
        {
            if (srcSpawner == null) srcSpawner = root.GetComponentInChildren<WolfSpawner>(true);
            if (srcCutscene == null) srcCutscene = root.GetComponentInChildren<StageCutsceneController>(true);
        }

        if (srcSpawner != null)
        {
            var wolfRefObj = new GameObject("[ShowcaseWolfSpawnerRef]");
            wolfRefObj.transform.SetParent(themeRoot.transform, false);
            ComponentUtility.CopyComponent(srcSpawner);
            var copiedSpawner = wolfRefObj.AddComponent<WolfSpawner>();
            ComponentUtility.PasteComponentValues(copiedSpawner);
            copiedSpawner.enabled = false;
            wolfRefObj.SetActive(false);
        }

        // โคลน Player & ระบบเชือกรอกจริง (จำเป็นสำหรับ StageClearReunion และ ExtractSampleVisuals)
        PlayerController clonedPc = null;
        ElevatorRope clonedRope = null;
        bool isReunion = def.cutsceneKind == ShowcaseCutsceneKind.ClearReunion;

        if (refs.player != null)
        {
            GameObject clonedPlayer = Object.Instantiate(refs.player.gameObject, themeRoot.transform, true);
            clonedPlayer.name = refs.player.gameObject.name;
            clonedPc = clonedPlayer.GetComponent<PlayerController>();

            DisablePlayerCombatAndPhysicsForBooth(clonedPlayer);
            var clonedShooter = clonedPlayer.GetComponent<ArrowShooter>();
            if (clonedShooter != null) clonedShooter.enabled = false;

            clonedRope = clonedPlayer.GetComponent<ElevatorRope>();
            if (clonedRope != null)
            {
                clonedRope.enabled = true;
                CloneAndWirePigletRopeSystem(refs, themeRoot.transform, clonedRope);
            }

            // ซ่อน SpriteRenderers บน Player ในคัทซีน Intro/Chase (เหมือนเกมจริงที่ซ่อน Player & เชือกไว้ก่อนเริ่มเล่น)
            if (!isReunion)
            {
                foreach (var sr in clonedPlayer.GetComponentsInChildren<SpriteRenderer>(true))
                    sr.enabled = false;
                if (clonedRope != null) clonedRope.SetRopeVisible(false);
            }

            // ซ่อนลูกหมูที่ยืนรอบนชานชาลาด้านบนระหว่างคัทซีน (เพราะคัทซีนมี Cutscene_Piglet วิ่งข้างล่างแทน)
            // แต่คง SpriteRenderer ไว้เพื่อให้ ExtractSampleVisuals ดึงสไปรต์ลูกหมูประจำฤดูได้
            foreach (var sr in themeRoot.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr != null && sr.name.Contains("Piglet") && sr.transform != clonedPlayer.transform && !sr.transform.IsChildOf(clonedPlayer.transform))
                    sr.enabled = false;
            }
        }

        StageCutsceneController clonedCutscene = CloneCutsceneComponent(srcCutscene, themeRoot.transform);

        themeRoot.transform.localPosition = new Vector3(-focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        themeRoot.transform.localScale = new Vector3(stageScale, stageScale, 1f);

        if (clonedRope != null)
        {
            float worldPulleyY = themeRoot.transform.position.y + refs.pulleyY * stageScale;
            float scaledOffset = refs.gondolaOffset * stageScale;
            float scaledWidth = Mathf.Max(0.036f, refs.ropeWidth * stageScale);
            float scaledRadius = refs.cornerRadius * stageScale;
            clonedRope.ConfigureForShowcaseBooth(worldPulleyY, scaledOffset, scaledWidth, scaledRadius, null, audioEnabled: false);
            PersistRopeBoothSerializedValues(clonedRope, worldPulleyY, scaledOffset, scaledWidth, scaledRadius);

            LineRenderer ropeLr = clonedRope.LineRenderer;
            if (ropeLr != null)
            {
                if (ropeMat != null) ropeLr.sharedMaterial = ropeMat;
                ropeLr.textureMode = LineTextureMode.Tile;
                ropeLr.startColor = Color.white;
                ropeLr.endColor = Color.white;
                ropeLr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                if (!isReunion) ropeLr.enabled = false;
            }

            if (!isReunion) clonedRope.SetRopeVisible(false);
        }

        ApplyMaskAndParticleHierarchyScaling(themeRoot.transform);

        if (clonedCutscene != null)
        {
            clonedCutscene.ConfigureForShowcaseBooth(themeRoot.transform, clonedPc, clonedRope, null, audioEnabled: false);
            EditorUtility.SetDirty(clonedCutscene);
        }

        themeRoot.SetActive(isInitialActive);

        return new ShowcaseCutsceneSlot
        {
            cutsceneTitle = def.cutsceneTitle,
            detailSummary = def.detailSummary,
            themeAccent = def.accent,
            stageRoot = themeRoot,
            cutsceneController = clonedCutscene,
            cutsceneKind = def.cutsceneKind,
            stageNumber = def.stageNumber,
            playerRef = clonedPc,
            elevatorRope = clonedRope,
            mainMenuRef = null,
            audioThemeIndex = def.audioThemeIndex
        };
    }

    private static StageCutsceneController CloneCutsceneComponent(StageCutsceneController srcCutscene, Transform parent)
    {
        if (srcCutscene == null || parent == null) return null;

        GameObject holder = new GameObject("[StageCutsceneController]");
        holder.transform.SetParent(parent, false);
        holder.transform.localPosition = Vector3.zero;
        holder.transform.localRotation = Quaternion.identity;
        holder.transform.localScale = Vector3.one;

        ComponentUtility.CopyComponent(srcCutscene);
        var cloned = holder.AddComponent<StageCutsceneController>();
        ComponentUtility.PasteComponentValues(cloned);
        cloned.enableCutscenes = true;
        cloned.isShowcaseMode = true;
        return cloned;
    }
}
#endif
