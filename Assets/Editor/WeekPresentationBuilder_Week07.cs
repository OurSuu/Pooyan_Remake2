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
    private const string FallbackBalloonPrefabPath = "Assets/Scenes/1_Autumn/Prefab/Stage/Balloon.prefab";

    private static bool BuildWeek07MultiBoothScene(WeekSpec spec, string targetPath, bool openAfterBuild)
    {
        if (!File.Exists(SrcSpringBonus))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ Spring_Bonus.unity ต้นฉบับ: " + SrcSpringBonus);
            return false;
        }
        if (!File.Exists(SrcRainyBonus))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ Rainy_Bonus.unity ต้นฉบับ: " + SrcRainyBonus);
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

        Scene springBonusScene = default;
        Scene rainyBonusScene = default;
        var drivers = new List<WeekBoothDriver>();

        try
        {
            // โหลดทั้ง 2 ด่านโบนัสจริงของโปรเจกต์: Spring_Bonus (ปาเนื้อ) และ Rainy_Bonus (บอสปาผลไม้)
            springBonusScene = EditorSceneManager.OpenScene(SrcSpringBonus, OpenSceneMode.Additive);
            ExtractedAutumnRefs springRefs = ExtractAutumnRefs(springBonusScene);
            Week03ExtraRefs springExtra = ExtractWeek03ExtraRefs(springBonusScene, springRefs);

            rainyBonusScene = EditorSceneManager.OpenScene(SrcRainyBonus, OpenSceneMode.Additive);
            ExtractedAutumnRefs rainyRefs = ExtractAutumnRefs(rainyBonusScene);
            Week03ExtraRefs rainyExtra = ExtractWeek03ExtraRefs(rainyBonusScene, rainyRefs);

            Wolf springMeatWolfPrefab = springExtra.wolfPrefab;
            BonusStageManager springBonusMgr = null;
            foreach (GameObject root in springBonusScene.GetRootGameObjects())
            {
                if (springBonusMgr == null)
                    springBonusMgr = root.GetComponentInChildren<BonusStageManager>(true);
            }
            if (springBonusMgr != null)
            {
                var soSpringBm = new SerializedObject(springBonusMgr);
                Wolf mgrWolf = soSpringBm.FindProperty("wolfPrefab")?.objectReferenceValue as Wolf;
                if (mgrWolf != null) springMeatWolfPrefab = mgrWolf;
            }

            BonusStageManager rainyBonusMgr = null;
            BonusBossWolf rainyBonusBoss = null;
            foreach (GameObject root in rainyBonusScene.GetRootGameObjects())
            {
                if (rainyBonusMgr == null)
                    rainyBonusMgr = root.GetComponentInChildren<BonusStageManager>(true);
                if (rainyBonusBoss == null)
                    rainyBonusBoss = root.GetComponentInChildren<BonusBossWolf>(true);
            }

            GameObject fruitPrefab = null;
            if (rainyBonusMgr != null)
            {
                var soRainyBm = new SerializedObject(rainyBonusMgr);
                fruitPrefab = soRainyBm.FindProperty("fruitPrefab")?.objectReferenceValue as GameObject;
                if (rainyBonusBoss == null)
                    rainyBonusBoss = soRainyBm.FindProperty("bossWolf")?.objectReferenceValue as BonusBossWolf;
            }
            if (fruitPrefab == null)
                fruitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackFruitPrefabPath);

            GameObject standaloneBalloonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackBalloonPrefabPath);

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

            GameObject boothsRoot = new GameObject("[Week07_5BonusBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            // ช่อง 1 : Spring Bonus — โบนัสปาเนื้อล้วน (หมาป่าบินขึ้น + แม่หมูปาเนื้ออย่างเดียว 0 ลูกธนู)
            drivers.Add(BuildWeek07GridBooth(
                springBonusScene, boothsRoot.transform, springRefs, springExtra,
                null, springMeatWolfPrefab, fruitPrefab, standaloneBalloonPrefab, panelSprite,
                index: 1, objName: "Booth_01_SpringMeatBonus", title: "ช่อง 1 : Spring Bonus (ปาเนื้อล้วน)",
                accent: new Color(0.24f, 0.64f, 0.88f, 1f),
                worldCenterX: colX[0], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BonusMeatBonusStage,
                prog: "Spring_Bonus + SetMeatBonusMode(true): หมาป่าบินขึ้น ปาเนื้อล้วน (0 ลูกธนู)",
                sound: "seMeatPickup + seMeatThrow + seMeatHit + bgmBonusMeat",
                vfx: "HeldMeatVisual ในมือแม่หมู + MeatWeapon + SpringWolf (ลูกโป่งฟ้า 1 HP)"));

            // ช่อง 2 : Spring Bonus — ปาเนื้อเด้งลูกโป่งเปล่า (SpawnStandaloneBalloon + seMeatBounce)
            drivers.Add(BuildWeek07GridBooth(
                springBonusScene, boothsRoot.transform, springRefs, springExtra,
                null, springMeatWolfPrefab, fruitPrefab, standaloneBalloonPrefab, panelSprite,
                index: 2, objName: "Booth_02_SpringMeatBounce", title: "ช่อง 2 : Spring Bonus (เนื้อเด้งลูกโป่งเปล่า)",
                accent: new Color(0.32f, 0.72f, 0.56f, 1f),
                worldCenterX: colX[1], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BonusMeatBalloonBounce,
                prog: "ทุก 2 ตัวปล่อยลูกโป่งเปล่า (SpawnStandaloneBalloon) → เนื้อเด้งสอยตัวบน",
                sound: "seMeatBounce (ชนลูกโป่งเปล่าเด้งขึ้น) + seMeatHit",
                vfx: "ลูกโป่งเปล่าลอยขึ้น + เนื้อเด้งเชิดหัว (MeatAuraEffect.OnBounce)"));

            // ช่อง 3 : Rainy Bonus — BonusBossWolf เดินด้านบนปาผลไม้ & Nakamoto Chain (100 -> 8,000)
            drivers.Add(BuildWeek07GridBooth(
                rainyBonusScene, boothsRoot.transform, rainyRefs, rainyExtra,
                rainyBonusBoss, null, fruitPrefab, standaloneBalloonPrefab, panelSprite,
                index: 3, objName: "Booth_03_RainyBossFruitChain", title: "ช่อง 3 : Rainy Bonus (บอสปาผลไม้ & Chain)",
                accent: new Color(0.82f, 0.36f, 0.64f, 1f),
                worldCenterX: colX[2], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BonusFamicomNakamoto,
                prog: "Rainy_Bonus + BonusBossWolf (RaineyBossGPX) ปาผลไม้ → Nakamoto Chain 100→8,000",
                sound: "seFruitDrop + seFruitHit + bgmBonusFruit (พลาด = รีเซ็ต Chain)",
                vfx: "BonusBossWolf เดินบนกิ่งไม้ฉาก Rainy + ผลไม้เรืองแสงตอนหล่น"));

            // ช่อง 4 (กว้าง) : Rainy Bonus — ผลไม้ 3 ชนิด (Strawberry / Cherry / Peach) & Perfect +10,000
            drivers.Add(BuildWeek07GridBooth(
                rainyBonusScene, boothsRoot.transform, rainyRefs, rainyExtra,
                null, null, fruitPrefab, standaloneBalloonPrefab, panelSprite,
                index: 4, objName: "Booth_04_RainyThreeFruitsPerfect", title: "ช่อง 4 : Rainy Bonus — ผลไม้ 3 ชนิด (Strawberry / Cherry / Peach) & Perfect +10,000",
                accent: new Color(0.90f, 0.28f, 0.44f, 1f),
                worldCenterX: row2X[0], viewportY: row2Y, boothW: boothWBottom, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BonusFruitsThreeTypes,
                prog: "BonusFruit 3 ชนิด: Strawberry 100 / Cherry 200 / Peach 300 & ครบ 20 ลูก = +10,000",
                sound: "seFruitHit เรียงคิวครบชุดผลไม้ 3 ชนิด",
                vfx: "สี GlowAura & SparkleTrail แยกตามชนิดผลไม้ + FruitPopFX ตอนแตก"));

            // ช่อง 5 (กว้าง) : ซูม Particle FX ด่านโบนัส (0.50x Macro — Fruit PopFX + Meat Bounce)
            drivers.Add(BuildWeek07ParticlesZoomBooth(
                rainyBonusScene, boothsRoot.transform, rainyRefs, springExtra,
                fruitPrefab, standaloneBalloonPrefab, panelSprite,
                index: 5, worldCenterX: row2X[1], viewportY: row2Y, boothW: boothWBottom, boothH: boothH));

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = "WEEK 07 — Bonus Stages (Spring ปาเนื้อ & Rainy ยิงผลไม้ — 5 ช่อง)";
            stageCtrl.cartoonFont = FindMatchaSquishyFont();
            stageCtrl.headerAccentColor = spec.accent;
            stageCtrl.overviewCamPos = new Vector3(0f, 0f, -10f);
            stageCtrl.overviewOrthoSize = 5.0f;
            stageCtrl.booths = drivers.ToArray();
            EditorUtility.SetDirty(stageCtrl);
        }
        finally
        {
            if (rainyBonusScene.IsValid() && rainyBonusScene.isLoaded)
                EditorSceneManager.CloseScene(rainyBonusScene, true);
            if (springBonusScene.IsValid() && springBonusScene.isLoaded)
                EditorSceneManager.CloseScene(springBonusScene, true);
        }

        EditorSceneManager.MarkSceneDirty(destScene);
        EditorSceneManager.SaveScene(destScene, targetPath);

        if (!openAfterBuild)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 07 แบบ 5 ช่อง (Spring Meat Bonus & Rainy Fruit Boss Bonus) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static WeekBoothDriver BuildWeek07GridBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        BonusBossWolf srcBonusBoss,
        Wolf meatWolfPrefab,
        GameObject fruitPrefab,
        GameObject standaloneBalloonPrefab,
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
        StripWeek07BonusEntitiesFromBooth(stageContent.transform);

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

        bool isMeatBooth = mode == WeekBoothMode.BonusMeatBonusStage || mode == WeekBoothMode.BonusMeatBalloonBounce;
        var clonedShooter = clonedPlayer.GetComponent<ArrowShooter>();
        if (clonedShooter != null)
        {
            clonedShooter.enabled = (mode == WeekBoothMode.BonusFamicomNakamoto);
            clonedShooter.showcaseFxScale = stageScale;
            clonedShooter.showcaseFxParent = viewportRoot.transform;
        }

        Transform clonedMeatPoint = null;
        GameObject clonedHeldMeat = null;
        if (isMeatBooth)
        {
            if (clonedPc != null && clonedPc.MeatSpawnPoint != null && clonedPc.MeatSpawnPoint.IsChildOf(refs.player.transform))
            {
                string rel = AnimationUtility.CalculateTransformPath(clonedPc.MeatSpawnPoint, refs.player.transform);
                clonedMeatPoint = clonedPlayer.transform.Find(rel);
            }
            clonedHeldMeat = clonedPc != null ? clonedPc.HeldMeatVisual : null;
            if (clonedHeldMeat != null) clonedHeldMeat.SetActive(false);
        }

        BonusBossWolf clonedBonusBoss = null;
        if (mode == WeekBoothMode.BonusFamicomNakamoto && srcBonusBoss != null)
        {
            GameObject bbObj = Object.Instantiate(srcBonusBoss.gameObject, stageContent.transform, true);
            bbObj.name = srcBonusBoss.gameObject.name;
            bbObj.SetActive(true);
            clonedBonusBoss = bbObj.GetComponent<BonusBossWolf>();
        }

        Wolf wolfTemplate = null;
        if (meatWolfPrefab != null)
        {
            wolfTemplate = Object.Instantiate(meatWolfPrefab, stageContent.transform);
            wolfTemplate.name = "[ShowcaseBonusWolfTemplate]";
            wolfTemplate.gameObject.SetActive(false);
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
        driver.bonusBossWolfRef = clonedBonusBoss;
        driver.wolfTemplate = wolfTemplate;
        driver.fruitPrefab = fruitPrefab;
        driver.standaloneBalloonPrefab = standaloneBalloonPrefab;
        driver.meatPrefab = extra.meatPrefab;
        driver.meatSpawnPoint = clonedMeatPoint != null ? clonedMeatPoint : clonedPlayer.transform;
        driver.heldMeatVisual = clonedHeldMeat;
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

    private static WeekBoothDriver BuildWeek07ParticlesZoomBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs springExtra,
        GameObject fruitPrefab,
        GameObject standaloneBalloonPrefab,
        Sprite panelSprite,
        int index,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH)
    {
        Color fxAccent = new Color(0.68f, 0.34f, 0.88f, 1f);
        GameObject boothObj = new GameObject("Booth_05_Week07ParticlesZoom");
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
        const float focusSrcY = -0.90f;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;
        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);
        StripWeek07BonusEntitiesFromBooth(stageContent.transform);

        stageContent.transform.localPosition = new Vector3(-focusSrcX * fxScale, -focusSrcY * fxScale, 0f);
        stageContent.transform.localScale = new Vector3(fxScale, fxScale, 1f);
        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        Transform dummyActor = new GameObject("DummyBonusFxOrigin").transform;
        dummyActor.SetParent(stageContent.transform, false);

        Transform spotLeft = new GameObject("Spot_BonusFruitPopFX").transform;
        spotLeft.SetParent(viewportRoot.transform, false);
        spotLeft.localPosition = new Vector3(-2.05f, +0.05f, 0f);

        Transform spotRight = new GameObject("Spot_MeatBounceBalloonFX").transform;
        spotRight.SetParent(viewportRoot.transform, false);
        spotRight.localPosition = new Vector3(+1.85f, -0.05f, 0f);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = "ช่อง 5 : ซูม Particle FX ด่านโบนัส (Macro)";
        driver.accentColor = fxAccent;
        driver.programmerText = "Rainy Fruit (GlowAura+Sparkle+PopFX) & Spring เนื้อเด้งลูกโป่งเปล่า";
        driver.soundText = "seFruitHit + seMeatBounce";
        driver.vfxText = "GlowAura + SparkleTrail + FruitPopFX + MeatAura OnBounce";
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY - 0.50f, -10f);
        driver.focusOrthoSize = 2.55f;

        driver.mode = WeekBoothMode.Week07ParticlesZoom;
        driver.actorTransform = dummyActor;
        driver.fruitPrefab = fruitPrefab;
        driver.standaloneBalloonPrefab = standaloneBalloonPrefab;
        driver.meatPrefab = springExtra.meatPrefab;
        driver.arrowPrefab = springExtra.arrowPrefab;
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

    private static void StripWeek07BonusEntitiesFromBooth(Transform stageContent)
    {
        if (stageContent == null) return;
        StripWeatherAndStrayBossesFromBooth(stageContent);
        foreach (var bb in stageContent.GetComponentsInChildren<BonusBossWolf>(true))
        {
            if (bb != null) Object.DestroyImmediate(bb.gameObject);
        }
        foreach (var bt in stageContent.GetComponentsInChildren<BonusWolfThrower>(true))
        {
            if (bt != null) Object.DestroyImmediate(bt.gameObject);
        }
        foreach (var bf in stageContent.GetComponentsInChildren<BonusFruit>(true))
        {
            if (bf != null) Object.DestroyImmediate(bf.gameObject);
        }
        foreach (var bm in stageContent.GetComponentsInChildren<BonusStageManager>(true))
        {
            if (bm != null) Object.DestroyImmediate(bm.gameObject);
        }
    }
}
#endif
