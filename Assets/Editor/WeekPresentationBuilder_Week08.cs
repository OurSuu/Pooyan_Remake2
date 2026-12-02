#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static partial class WeekPresentationBuilder
{
    private struct Week08ThemeDefinition
    {
        public string scenePath;
        public string objName;
        public string stageTitle;
        public string skinSummary;
        public Color accent;
        public int audioThemeIndex;
        public bool isDescendingStage;
    }

    private static bool BuildWeek08ThemeGalleryScene(WeekSpec spec, string targetPath, bool openAfterBuild)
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

        // เฉพาะด่านหลักทั้ง 5 ฤดูของเกมหลักเท่านั้น (ไม่รวมด่าน Bonus)
        Week08ThemeDefinition[] defs =
        {
            new Week08ThemeDefinition
            {
                scenePath = SrcAutumn,
                objName = "Theme_01_Autumn",
                stageTitle = "1/5 : ด่าน 1 — Autumn (ฤดูใบไม้ร่วง)",
                skinSummary = "สกิน Autumn: ลำแสง Sunbeams + ใบไม้ร่วง + แม่หมู ลูกหมูดึงเชือก & หมาป่าโรยลง ↓",
                accent = new Color(0.84f, 0.44f, 0.16f, 1f),
                audioThemeIndex = 0,
                isDescendingStage = true
            },
            new Week08ThemeDefinition
            {
                scenePath = SrcSpring,
                objName = "Theme_02_Spring",
                stageTitle = "2/5 : ด่าน 2 — Spring (ฤดูใบไม้ผลิ)",
                skinSummary = "สกิน Spring: ป่าซากุระ + กลีบดอกไม้ปลิว + แม่หมู ลูกหมูรอก & หมาป่าบินขึ้น ↑",
                accent = new Color(0.90f, 0.44f, 0.66f, 1f),
                audioThemeIndex = 1,
                isDescendingStage = false
            },
            new Week08ThemeDefinition
            {
                scenePath = SrcWinter,
                objName = "Theme_03_Winter",
                stageTitle = "3/5 : ด่าน 3 — Winter (ฤดูหนาว)",
                skinSummary = "สกิน Winter: ฉากหิมะโปรยปราย + แม่หมู ลูกหมูชุดกันหนาว & หมาป่าโรยลง ↓",
                accent = new Color(0.26f, 0.64f, 0.90f, 1f),
                audioThemeIndex = 3,
                isDescendingStage = true
            },
            new Week08ThemeDefinition
            {
                scenePath = SrcRainy,
                objName = "Theme_04_Rainy",
                stageTitle = "4/5 : ด่าน 4 — Rainy (ฤดูฝน)",
                skinSummary = "สกิน Rainy: ฝนตกเฉียง RainWeatherFX + แม่หมู ลูกหมู & หมาป่ากันฝนบินขึ้น ↑",
                accent = new Color(0.20f, 0.52f, 0.72f, 1f),
                audioThemeIndex = 4,
                isDescendingStage = false
            },
            new Week08ThemeDefinition
            {
                scenePath = SrcSummer,
                objName = "Theme_05_Summer",
                stageTitle = "5/5 : ด่าน 5 — Summer (ฤดูร้อน)",
                skinSummary = "สกิน Summer: ต้นทานตะวัน & Sunbeams + แม่หมู ลูกหมู & หมาป่า Summer โรยลง ↓",
                accent = new Color(0.92f, 0.58f, 0.14f, 1f),
                audioThemeIndex = 6,
                isDescendingStage = true
            }
        };

        var openedScenes = new List<Scene>();

        try
        {
            // สัดส่วน 16:9 ตรงกับกล้องเกมหลัก ([-8.81..+8.81]) เพื่อไม่ให้เห็นภาพอ้างอิงที่วางไว้นอกจอ!
            const float worldCenterX = 0.00f;
            const float viewportY = 0.58f;
            const float stageScale = 0.61f;
            const float boothW = 10.75f;
            const float boothH = 5.65f;
            const float focusSrcX = 0.00f;
            const float focusSrcY = 0.00f;

            GameObject boothsRoot = new GameObject("[Week08_ThemeGalleryBooth]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            GameObject boothObj = new GameObject("Booth_01_AllStagesThemeGallery");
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
            var slots = new List<ShowcaseStageThemeSlot>();

            for (int i = 0; i < defs.Length; i++)
            {
                Week08ThemeDefinition def = defs[i];
                if (!File.Exists(def.scenePath))
                {
                    Debug.LogWarning("[Pooyan 13-Week] ข้าม Scene ที่ไม่พบ: " + def.scenePath);
                    continue;
                }

                Scene srcScene = EditorSceneManager.OpenScene(def.scenePath, OpenSceneMode.Additive);
                openedScenes.Add(srcScene);

                ShowcaseStageThemeSlot slot = CloneThemeSlotFromScene(
                    srcScene,
                    viewportRoot.transform,
                    def,
                    stageScale,
                    focusSrcX,
                    focusSrcY,
                    ropeMat,
                    isInitialActive: slots.Count == 0);

                if (slot != null)
                    slots.Add(slot);
            }

            var driver = boothObj.AddComponent<WeekBoothDriver>();
            driver.boothIndex = 1;
            driver.channelTitle = "สวิตช์สลับ Theme & Skin ทั้ง 5 ด่าน";
            driver.accentColor = spec.accent;
            driver.programmerText = spec.prog;
            driver.soundText = spec.sound;
            driver.vfxText = spec.vfx;
            driver.focusCameraPos = new Vector3(worldCenterX, viewportY, -10f);
            driver.focusOrthoSize = 3.20f;

            driver.mode = WeekBoothMode.StageThemesGallery;
            driver.boothViewportRoot = viewportRoot.transform;
            driver.stageScale = stageScale;
            driver.groundLocalY = -3.65f;
            driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
            driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
            driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;
            driver.themeSwitchInterval = 5.8f;
            driver.themeSlots = slots.ToArray();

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

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 08 (Single-Booth 5-Season Theme & Skin Switcher + Real ElevatorRope) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static ShowcaseStageThemeSlot CloneThemeSlotFromScene(
        Scene srcScene,
        Transform viewportRoot,
        Week08ThemeDefinition def,
        float stageScale,
        float focusSrcX,
        float focusSrcY,
        Material ropeMat,
        bool isInitialActive)
    {
        ExtractedAutumnRefs refs = ExtractAutumnRefs(srcScene);
        Week03ExtraRefs extra = ExtractWeek03ExtraRefs(srcScene, refs);

        GameObject themeRoot = new GameObject(def.objName);
        themeRoot.transform.SetParent(viewportRoot, false);
        themeRoot.transform.position = Vector3.zero;
        themeRoot.transform.localScale = Vector3.one;

        CloneAutumnSceneryOnly(srcScene, refs, themeRoot.transform);
        StripWeek08GameplayStraysKeepWeather(themeRoot.transform, viewportRoot.position.x);

        // ดึงพิกัดจุดเกิด (TopSpawn / BottomSpawn) และจุด Drop/Fly จาก WolfSpawner จริงของด่านนี้เป๊ะๆ
        Vector2 wolfSpawnLocalPos = def.isDescendingStage ? new Vector2(-8.0f, 3.40f) : new Vector2(-8.0f, -3.65f);
        float wolfGroundLocalY = -3.65f;
        float wolfCliffLocalY = refs.maxY;
        float[] wolfLaneLocalX = { -5.4f, -3.7f, -2.0f, -0.3f, +1.4f };

        WolfSpawner srcSpawner = null;
        foreach (GameObject root in srcScene.GetRootGameObjects())
        {
            srcSpawner = root.GetComponentInChildren<WolfSpawner>(true);
            if (srcSpawner != null) break;
        }
        if (srcSpawner != null)
        {
            Transform targetArea = def.isDescendingStage ? srcSpawner.TopSpawnArea : srcSpawner.BottomSpawnArea;
            if (targetArea != null)
                wolfSpawnLocalPos = new Vector2(targetArea.position.x, targetArea.position.y);
            if (srcSpawner.BottomSpawnArea != null)
                wolfGroundLocalY = srcSpawner.BottomSpawnArea.position.y;
            if (srcSpawner.TopSpawnArea != null)
                wolfCliffLocalY = srcSpawner.TopSpawnArea.position.y;

            if (def.isDescendingStage)
            {
                var soSpawner = new SerializedObject(srcSpawner);
                SerializedProperty dropProp = soSpawner.FindProperty("dropPoints");
                if (dropProp != null && dropProp.isArray && dropProp.arraySize > 0)
                {
                    var xs = new List<float>();
                    for (int k = 0; k < dropProp.arraySize; k++)
                    {
                        var tr = dropProp.GetArrayElementAtIndex(k).objectReferenceValue as Transform;
                        if (tr != null) xs.Add(tr.position.x);
                    }
                    if (xs.Count > 0) wolfLaneLocalX = xs.ToArray();
                }
            }
            else if (srcSpawner.FlyPoints != null && srcSpawner.FlyPoints.Length > 0)
            {
                var xs = new List<float>();
                for (int k = 0; k < srcSpawner.FlyPoints.Length; k++)
                {
                    if (srcSpawner.FlyPoints[k] != null) xs.Add(srcSpawner.FlyPoints[k].position.x);
                }
                if (xs.Count > 0) wolfLaneLocalX = xs.ToArray();
            }
        }

        // โคลน Player & ระบบเชือกรอกจริงจากฉากหลักทั้งชุด (แม่หมู + กระเช้า + ลูกหมู 1-2 + LineRenderer + ฝุ่นรอก)
        Transform playerTf = null;
        Animator mamaAnim = null;
        ElevatorRope clonedRope = null;

        if (refs.player != null)
        {
            GameObject clonedPlayer = Object.Instantiate(refs.player.gameObject, themeRoot.transform, true);
            clonedPlayer.name = refs.player.gameObject.name;
            var clonedPc = clonedPlayer.GetComponent<PlayerController>();
            mamaAnim = clonedPc != null && clonedPc.MamaPigRenderer != null
                ? clonedPc.MamaPigRenderer.GetComponent<Animator>()
                : clonedPlayer.GetComponentInChildren<Animator>(true);

            DisablePlayerCombatAndPhysicsForBooth(clonedPlayer);
            var clonedShooter = clonedPlayer.GetComponent<ArrowShooter>();
            if (clonedShooter != null) clonedShooter.enabled = false;

            clonedRope = clonedPlayer.GetComponent<ElevatorRope>();
            if (clonedRope != null)
            {
                clonedRope.enabled = true;
                CloneAndWirePigletRopeSystem(refs, themeRoot.transform, clonedRope);
            }

            playerTf = clonedPlayer.transform;
        }

        Wolf wolfTemplate = null;
        if (extra.wolfPrefab != null)
        {
            wolfTemplate = Object.Instantiate(extra.wolfPrefab, themeRoot.transform);
            wolfTemplate.name = "[ThemeWolfTemplate]";
            wolfTemplate.gameObject.SetActive(false);
        }

        // ย่อส่วนทั้ง ThemeRoot พร้อมกันเพื่อรักษาสัดส่วนและตำแหน่งจริงทุกชิ้น 100%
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
            }
        }

        ApplyMaskAndParticleHierarchyScaling(themeRoot.transform);
        themeRoot.SetActive(isInitialActive);

        return new ShowcaseStageThemeSlot
        {
            stageTitle = def.stageTitle,
            skinSummary = def.skinSummary,
            themeAccent = def.accent,
            stageRoot = themeRoot,
            playerTransform = playerTf,
            mamaAnimator = mamaAnim,
            elevatorRope = clonedRope,
            minLocalY = refs.minY,
            maxLocalY = refs.maxY,
            moveSpeed = refs.moveSpeed,
            wolfTemplate = wolfTemplate,
            audioThemeIndex = def.audioThemeIndex,
            isDescendingStage = def.isDescendingStage,
            wolfSpawnLocalPos = wolfSpawnLocalPos,
            wolfLaneLocalX = wolfLaneLocalX,
            wolfGroundLocalY = wolfGroundLocalY,
            wolfCliffLocalY = wolfCliffLocalY
        };
    }

    private static void StripWeek08GameplayStraysKeepWeather(Transform themeRoot, float viewportCenterX)
    {
        if (themeRoot == null) return;

        // ตัด Sprite ที่วางไว้นอกกรอบกล้อง 16:9 จริง (เช่น ภาพตัวอย่างจาก iPad ที่วางพักอยู่นอกจอด้านขวา)
        foreach (var sr in themeRoot.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr == null) continue;
            float relMinX = sr.bounds.min.x - viewportCenterX;
            float relMaxX = sr.bounds.max.x - viewportCenterX;
            if (relMinX > 9.10f || relMaxX < -9.10f)
                Object.DestroyImmediate(sr.gameObject);
        }

        // รักษา RainWeatherFX ไว้โชว์บรรยากาศฝน แต่ปิดการสร้าง Collider อัตโนมัติออกนอกกรอบ
        foreach (var rain in themeRoot.GetComponentsInChildren<RainWeatherFX>(true))
        {
            if (rain != null) rain.autoCreateRainColliders = false;
        }
        foreach (var tb in themeRoot.GetComponentsInChildren<TreeTopBossWolf>(true))
        {
            if (tb != null) Object.DestroyImmediate(tb.gameObject);
        }
        foreach (var bb in themeRoot.GetComponentsInChildren<BonusBossWolf>(true))
        {
            if (bb != null) Object.DestroyImmediate(bb.gameObject);
        }
        foreach (var bt in themeRoot.GetComponentsInChildren<BonusWolfThrower>(true))
        {
            if (bt != null) Object.DestroyImmediate(bt.gameObject);
        }
        foreach (var bf in themeRoot.GetComponentsInChildren<BonusFruit>(true))
        {
            if (bf != null) Object.DestroyImmediate(bf.gameObject);
        }
        foreach (var bm in themeRoot.GetComponentsInChildren<BonusStageManager>(true))
        {
            if (bm != null) Object.DestroyImmediate(bm.gameObject);
        }
        foreach (var sfc in themeRoot.GetComponentsInChildren<StageFlowController>(true))
        {
            if (sfc != null) Object.DestroyImmediate(sfc.gameObject);
        }
        foreach (var wt in themeRoot.GetComponentsInChildren<WolfTracker>(true))
        {
            if (wt != null) Object.DestroyImmediate(wt.gameObject);
        }
        foreach (var gb in themeRoot.GetComponentsInChildren<GameBootstrap>(true))
        {
            if (gb != null) Object.DestroyImmediate(gb.gameObject);
        }
    }
}
#endif
