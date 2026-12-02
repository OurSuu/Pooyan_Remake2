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
    private const string SrcWinter = "Assets/Scenes/3_Winter/Scene/Winter.unity";
    private const string RainyBossWolfPrefabPath = "Assets/Scenes/4_Rainy/Prefab/Wolf/RainyBossWolf.prefab";
    private const string FallbackFruitPrefabPath = "Assets/Scenes/2_Spring/Prefab/Stage/Fruit.prefab";

    private static bool BuildWeek06MultiBoothScene(WeekSpec spec, string targetPath, bool openAfterBuild)
    {
        if (!File.Exists(SrcRainy) || !File.Exists(SrcWinter))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ Rainy.unity หรือ Winter.unity ต้นฉบับ");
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

        Scene rainyScene = default;
        Scene winterScene = default;
        var drivers = new List<WeekBoothDriver>();

        try
        {
            rainyScene = EditorSceneManager.OpenScene(SrcRainy, OpenSceneMode.Additive);
            winterScene = EditorSceneManager.OpenScene(SrcWinter, OpenSceneMode.Additive);

            ExtractedAutumnRefs rainyRefs = ExtractAutumnRefs(rainyScene);
            Week03ExtraRefs rainyExtra = ExtractWeek03ExtraRefs(rainyScene, rainyRefs);

            ExtractedAutumnRefs winterRefs = ExtractAutumnRefs(winterScene);
            Week03ExtraRefs winterExtra = ExtractWeek03ExtraRefs(winterScene, winterRefs);

            BossWolf rainyBossPrefab = null;
            foreach (GameObject root in rainyScene.GetRootGameObjects())
            {
                var sp = root.GetComponentInChildren<WolfSpawner>(true);
                if (sp != null)
                {
                    var soSp = new SerializedObject(sp);
                    rainyBossPrefab = soSp.FindProperty("bossWolfPrefab")?.objectReferenceValue as BossWolf;
                    if (rainyBossPrefab != null) break;
                }
            }
            if (rainyBossPrefab == null)
                rainyBossPrefab = AssetDatabase.LoadAssetAtPath<BossWolf>(RainyBossWolfPrefabPath);

            TreeTopBossWolf srcTreeBoss = null;
            foreach (GameObject root in winterScene.GetRootGameObjects())
            {
                srcTreeBoss = root.GetComponentInChildren<TreeTopBossWolf>(true);
                if (srcTreeBoss != null) break;
            }

            GameObject fruitPrefab = null;
            if (srcTreeBoss != null)
            {
                var soTb = new SerializedObject(srcTreeBoss);
                fruitPrefab = soTb.FindProperty("fruitPrefab")?.objectReferenceValue as GameObject;
            }
            if (fruitPrefab == null)
                fruitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackFruitPrefabPath);

            Wolf autumnWolfPrefab = AssetDatabase.LoadAssetAtPath<Wolf>(AutumnWolfPrefabPath);

            // Layout 5 ช่องสมมาตร: แถวบน 3 ช่อง + แถวล่าง 2 ช่องกว้าง (BorderAccent สีเทา)
            const float boothWTop = 5.30f;
            const float boothWBottom = 8.15f;
            const float boothH = 2.45f;
            const float row1Y = 3.116f;
            const float row2Y = -1.588f;
            const float stageScale = 0.285f;
            const float focusSrcX = 0.00f;
            const float focusSrcY = -0.10f;

            float[] colX = { -5.75f, 0.00f, +5.75f };
            float[] row2X = { -4.325f, +4.325f };

            GameObject boothsRoot = new GameObject("[Week06_5BossBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            // ช่อง 1 : BossWolf ด่านคู่ (โล่ 5 นัด + กระพริบ bossFlash + ยิงแตก)
            drivers.Add(BuildWeek06GridBooth(
                rainyScene, boothsRoot.transform, rainyRefs, rainyExtra,
                rainyBossPrefab, null, null, fruitPrefab, panelSprite,
                index: 1, objName: "Booth_01_BossShield5Hits", title: "ช่อง 1 : BossWolf (เกราะ 5 นัด + กระพริบ)",
                accent: new Color(0.86f, 0.30f, 0.56f, 1f),
                worldCenterX: colX[0], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BossShield5Hits,
                prog: "BossWolf.TryTakeArrowHit: โล่กัน 5 นัด + ลดสปีดเล็กน้อย → แตก",
                sound: "seShieldBlock (ปะทะโล่) + seBalloonPop + seWolfFall",
                vfx: "ลูกโป่งบอสกระพริบ (bossFlash) + BiteArrow + WolfBiteArrowFX"));

            // ช่อง 2 : ปาเนื้อ 1 ทีทะลุโล่ + บอสหลุดผาบวกโควตา
            drivers.Add(BuildWeek06GridBooth(
                rainyScene, boothsRoot.transform, rainyRefs, rainyExtra,
                rainyBossPrefab, null, null, fruitPrefab, panelSprite,
                index: 2, objName: "Booth_02_BossMeatAndEscape", title: "ช่อง 2 : ปาเนื้อทะลุโล่ & บอสหลุดผา",
                accent: new Color(0.88f, 0.44f, 0.22f, 1f),
                worldCenterX: colX[1], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BossMeatBypassEscape,
                prog: "OnMeatHit (เนื้อ 1 ก้อนตายทันที) ↔ OnReachedCliff (+โควตา)",
                sound: "seMeatThrow + seMeatHit + seWolfFall",
                vfx: "MeatWeapon เจาะเกราะบอส 1 ทีร่วง ↔ บอสลอยพ้นผา"));

            // ช่อง 3 : TreeTopBossWolf (Winter) วิ่งบนยอดไม้ปาผลไม้ & ยิงสกัดผลไม้
            drivers.Add(BuildWeek06GridBooth(
                winterScene, boothsRoot.transform, winterRefs, winterExtra,
                null, null, srcTreeBoss, fruitPrefab, panelSprite,
                index: 3, objName: "Booth_03_TreeTopBoss", title: "ช่อง 3 : TreeTopBoss (บอสยอดไม้)",
                accent: new Color(0.24f, 0.68f, 0.54f, 1f),
                worldCenterX: colX[2], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.TreeTopBossFruit,
                prog: "TreeTopBossWolf: วิ่งขอบยอดไม้ (ด่านคี่ 3+) → ทิ้งผลไม้",
                sound: "seFruitDrop (ปล่อยผลไม้) + seFruitHit (ยิงสกัดผลไม้)",
                vfx: "ท่า Run ↔ ThrowRock ยอดไม้ + ผลไม้เรืองแสง (GlowAura)"));

            // ช่อง 4 (กว้าง) : LevelManager + LevelConfig สเกลความยากตามด่าน 1 → 8
            drivers.Add(BuildWeek06GridBooth(
                rainyScene, boothsRoot.transform, rainyRefs, rainyExtra,
                rainyExtra.wolfPrefab, autumnWolfPrefab, null, fruitPrefab, panelSprite,
                index: 4, objName: "Booth_04_LevelScaling", title: "ช่อง 4 : LevelManager Scaling (ด่าน 1 → 8 : +4 ตัว & สปีด)",
                accent: new Color(0.32f, 0.56f, 0.88f, 1f),
                worldCenterX: row2X[0], viewportY: row2Y, boothW: boothWBottom, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.LevelScalingStages,
                prog: "ApplyScaling: จำนวน 32 + (Stage-1)*4, สปีด, โล่/หิน, Odd 1HP ↔ Even 4HP",
                sound: "seBalloonInflate (สเตอริโอ) ปรับ Pitch ตามชนิดหมาป่า/บอส",
                vfx: "สลับคลื่นลูกโป่งด่านคี่ 1 HP (โรยลง) ↔ ด่านคู่ 4 HP (ลอยขึ้น)"));

            // ช่อง 5 (กว้าง) : ซูม Particle FX บอส & ผลไม้ (0.50x Macro)
            drivers.Add(BuildWeek06ParticlesZoomBooth(
                rainyScene, boothsRoot.transform, rainyRefs, rainyExtra,
                rainyBossPrefab, fruitPrefab, panelSprite,
                index: 5, worldCenterX: row2X[1], viewportY: row2Y, boothW: boothWBottom, boothH: boothH));

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = "WEEK 06 — BossWolf, TreeTopBoss & Level Scaling (5 ช่อง)";
            stageCtrl.cartoonFont = FindMatchaSquishyFont();
            stageCtrl.headerAccentColor = spec.accent;
            stageCtrl.overviewCamPos = new Vector3(0f, 0f, -10f);
            stageCtrl.overviewOrthoSize = 5.0f;
            stageCtrl.booths = drivers.ToArray();
            EditorUtility.SetDirty(stageCtrl);
        }
        finally
        {
            if (winterScene.IsValid() && winterScene.isLoaded)
                EditorSceneManager.CloseScene(winterScene, true);
            if (rainyScene.IsValid() && rainyScene.isLoaded)
                EditorSceneManager.CloseScene(rainyScene, true);
        }

        EditorSceneManager.MarkSceneDirty(destScene);
        EditorSceneManager.SaveScene(destScene, targetPath);

        if (!openAfterBuild)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 06 แบบ 5 ช่อง (BossWolf / MeatBypass / TreeTopBoss / Scaling / Macro FX) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static WeekBoothDriver BuildWeek06GridBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        Wolf primaryWolfPrefab,
        Wolf altWolfPrefab,
        TreeTopBossWolf srcTreeBoss,
        GameObject fruitPrefab,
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
        viewportRoot.AddComponent<SortingGroup>().sortingOrder = index * 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;

        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);
        StripWeatherAndStrayBossesFromBooth(stageContent.transform);

        // Clone Player แท้จากฉากนั้น (Rainy หรือ Winter)
        GameObject clonedPlayer = Object.Instantiate(refs.player.gameObject, stageContent.transform, true);
        clonedPlayer.name = refs.player.gameObject.name;
        var clonedPc = clonedPlayer.GetComponent<PlayerController>();
        Animator mamaAnim = clonedPc != null && clonedPc.MamaPigRenderer != null
            ? clonedPc.MamaPigRenderer.GetComponent<Animator>()
            : clonedPlayer.GetComponentInChildren<Animator>(true);

        DisablePlayerCombatAndPhysicsForBooth(clonedPlayer);
        var clonedRope = clonedPlayer.GetComponent<ElevatorRope>();
        if (clonedRope != null) clonedRope.enabled = false;
        LineRenderer verticalRope = CreateSimpleVerticalRope(stageContent.transform, refs.ropeLine, refs.ropeWidth);

        var clonedShooter = clonedPlayer.GetComponent<ArrowShooter>();
        if (clonedShooter != null)
        {
            clonedShooter.enabled = (mode == WeekBoothMode.BossShield5Hits || mode == WeekBoothMode.TreeTopBossFruit);
            clonedShooter.showcaseFxScale = stageScale;
            clonedShooter.showcaseFxParent = viewportRoot.transform;
        }

        Transform clonedMeatPoint = null;
        GameObject clonedHeldMeat = null;
        if (mode == WeekBoothMode.BossMeatBypassEscape)
        {
            if (clonedPc != null && clonedPc.MeatSpawnPoint != null && clonedPc.MeatSpawnPoint.IsChildOf(refs.player.transform))
            {
                string rel = AnimationUtility.CalculateTransformPath(clonedPc.MeatSpawnPoint, refs.player.transform);
                clonedMeatPoint = clonedPlayer.transform.Find(rel);
            }
            clonedHeldMeat = clonedPc != null ? clonedPc.HeldMeatVisual : null;
            if (clonedHeldMeat != null) clonedHeldMeat.SetActive(false);
        }

        // Clone TreeTopBossWolf แท้ในช่อง 3
        TreeTopBossWolf clonedTreeBoss = null;
        if (mode == WeekBoothMode.TreeTopBossFruit && srcTreeBoss != null)
        {
            GameObject tbObj = Object.Instantiate(srcTreeBoss.gameObject, stageContent.transform, true);
            tbObj.name = srcTreeBoss.gameObject.name;
            tbObj.SetActive(true);
            clonedTreeBoss = tbObj.GetComponent<TreeTopBossWolf>();
        }

        Wolf primaryTemplate = null;
        if (primaryWolfPrefab != null)
        {
            primaryTemplate = Object.Instantiate(primaryWolfPrefab, stageContent.transform);
            primaryTemplate.name = "[ShowcaseWeek06WolfTemplate]";
            primaryTemplate.gameObject.SetActive(false);
        }

        Wolf altTemplate = null;
        if (altWolfPrefab != null)
        {
            altTemplate = Object.Instantiate(altWolfPrefab, stageContent.transform);
            altTemplate.name = "[ShowcaseWeek06AltWolfTemplate]";
            altTemplate.gameObject.SetActive(false);
        }

        stageContent.transform.localPosition = new Vector3(-focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        stageContent.transform.localScale = new Vector3(stageScale, stageScale, 1f);

        if (verticalRope != null)
        {
            float scaledWidth = Mathf.Max(0.028f, refs.ropeWidth * stageScale);
            verticalRope.startWidth = scaledWidth;
            verticalRope.endWidth = scaledWidth;
        }

        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = title;
        driver.accentColor = accent;
        driver.programmerText = prog;
        driver.soundText = sound;
        driver.vfxText = vfx;
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY - 0.50f, -10f);
        driver.focusOrthoSize = 2.55f;

        driver.mode = mode;
        driver.actorTransform = clonedPlayer.transform;
        driver.mamaAnimator = mamaAnim;
        driver.playerControllerRef = clonedPc;
        driver.simpleVerticalRope = verticalRope;
        driver.arrowShooter = clonedShooter;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;
        driver.wolfTemplate = primaryTemplate;
        driver.wolfTemplateAlt = altTemplate;
        driver.treeTopBossRef = clonedTreeBoss;
        driver.fruitPrefab = fruitPrefab;
        driver.meatPrefab = extra.meatPrefab;
        driver.meatSpawnPoint = clonedMeatPoint != null ? clonedMeatPoint : clonedPlayer.transform;
        driver.heldMeatVisual = clonedHeldMeat;
        driver.rockPrefab = extra.rockPrefab;
        driver.arrowPrefab = extra.arrowPrefab;

        driver.stageScale = stageScale;
        driver.minLocalY = refs.minY;
        driver.maxLocalY = refs.maxY;
        driver.moveSpeed = refs.moveSpeed;
        driver.pulleyLocalY = refs.pulleyY;
        driver.gondolaLocalOffset = refs.gondolaOffset;
        driver.groundLocalY = -3.65f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;
        driver.shootAnimName = refs.shootAnim;
        driver.idleAnimName = refs.idleAnim;
        driver.deadAnimName = refs.deadAnim;
        driver.shootSpriteTime = refs.shootSpriteTime;

        return driver;
    }

    private static WeekBoothDriver BuildWeek06ParticlesZoomBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        BossWolf bossPrefab,
        GameObject fruitPrefab,
        Sprite panelSprite,
        int index,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH)
    {
        Color fxAccent = new Color(0.68f, 0.34f, 0.88f, 1f);
        GameObject boothObj = new GameObject("Booth_05_Week06ParticlesZoom");
        boothObj.transform.SetParent(boothsRoot, false);
        boothObj.transform.position = new Vector3(worldCenterX, viewportY, 0f);

        CreateBoothFrameSprites(boothObj.transform, panelSprite, boothW, boothH, fxAccent);

        GameObject viewportRoot = new GameObject("ViewportRoot");
        viewportRoot.transform.SetParent(boothObj.transform, false);
        viewportRoot.AddComponent<SortingGroup>().sortingOrder = index * 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

        const float fxScale = 0.50f;
        const float focusSrcX = 0.0f;
        const float focusSrcY = -1.10f;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;
        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);
        StripWeatherAndStrayBossesFromBooth(stageContent.transform);

        Wolf fxBossTemplate = null;
        if (bossPrefab != null)
        {
            fxBossTemplate = Object.Instantiate(bossPrefab, stageContent.transform);
            fxBossTemplate.name = "[MicroscopeBossWolfTemplate]";
            fxBossTemplate.gameObject.SetActive(false);
        }

        stageContent.transform.localPosition = new Vector3(-focusSrcX * fxScale, -focusSrcY * fxScale, 0f);
        stageContent.transform.localScale = new Vector3(fxScale, fxScale, 1f);
        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        Transform dummyActor = new GameObject("DummyBossFxOrigin").transform;
        dummyActor.SetParent(stageContent.transform, false);

        Transform spotLeft = new GameObject("Spot_BossShieldPopFX").transform;
        spotLeft.SetParent(viewportRoot.transform, false);
        spotLeft.localPosition = new Vector3(-2.05f, -0.25f, 0f);

        Transform spotRight = new GameObject("Spot_GlowFruitHitFX").transform;
        spotRight.SetParent(viewportRoot.transform, false);
        spotRight.localPosition = new Vector3(+1.85f, +0.15f, 0f);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = "ช่อง 5 : ซูม Particle FX บอส & ผลไม้ (Macro)";
        driver.accentColor = fxAccent;
        driver.programmerText = "BossFlash + โล่ปัดธนู WolfBiteArrowFX & ผลไม้ GlowAura + Sparkle";
        driver.soundText = "seShieldBlock + seBalloonPop + seFruitHit";
        driver.vfxText = "bossFlash + WolfBiteArrowFX + GlowAura + SparkleTrail";
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY - 0.50f, -10f);
        driver.focusOrthoSize = 2.55f;

        driver.mode = WeekBoothMode.Week06ParticlesZoom;
        driver.actorTransform = dummyActor;
        driver.wolfTemplate = fxBossTemplate;
        driver.fruitPrefab = fruitPrefab;
        driver.arrowPrefab = extra.arrowPrefab;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;
        driver.fxSpotB = spotLeft;
        driver.fxSpotC = spotRight;
        driver.stageScale = fxScale;
        driver.groundLocalY = -3.65f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;

        return driver;
    }

    private static void StripWeatherAndStrayBossesFromBooth(Transform stageContent)
    {
        if (stageContent == null) return;
        foreach (var rain in stageContent.GetComponentsInChildren<RainWeatherFX>(true))
        {
            if (rain != null) Object.DestroyImmediate(rain.gameObject);
        }
        foreach (var tb in stageContent.GetComponentsInChildren<TreeTopBossWolf>(true))
        {
            if (tb != null) Object.DestroyImmediate(tb.gameObject);
        }
        foreach (var ps in stageContent.GetComponentsInChildren<ParticleSystem>(true))
        {
            if (ps != null && ps.gameObject.name.IndexOf("Rain", System.StringComparison.OrdinalIgnoreCase) >= 0)
                Object.DestroyImmediate(ps.gameObject);
        }
    }
}
#endif
