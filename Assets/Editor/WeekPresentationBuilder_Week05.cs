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
    private static bool BuildWeek05MultiBoothScene(WeekSpec spec, string targetPath, bool openAfterBuild)
    {
        if (!File.Exists(SrcSpring))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ Spring.unity ต้นฉบับ: " + SrcSpring);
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

        Scene srcScene = default;
        var drivers = new List<WeekBoothDriver>();

        try
        {
            srcScene = EditorSceneManager.OpenScene(SrcSpring, OpenSceneMode.Additive);
            ExtractedAutumnRefs refs = ExtractAutumnRefs(srcScene);
            Week03ExtraRefs extra = ExtractWeek03ExtraRefs(srcScene, refs);

            Wolf springWolfPrefab = extra.wolfPrefab;
            Wolf autumnWolfPrefab = AssetDatabase.LoadAssetAtPath<Wolf>(AutumnWolfPrefabPath);

            LadderSystem srcLadder = null;
            BoulderSystem srcBoulder = null;
            foreach (GameObject root in srcScene.GetRootGameObjects())
            {
                if (srcLadder == null) srcLadder = root.GetComponentInChildren<LadderSystem>(true);
                if (srcBoulder == null) srcBoulder = root.GetComponentInChildren<BoulderSystem>(true);
            }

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

            GameObject boothsRoot = new GameObject("[Week05_5SystemBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            // ช่อง 1 : ลูกโป่ง 1 HP (ด่านคี่ แดง) vs Multi-HP 3 HP (ด่านคู่ ฟ้า หดตัว+ลดสปีด)
            drivers.Add(BuildWeek05GridBooth(
                srcScene, boothsRoot.transform, refs, extra, springWolfPrefab, autumnWolfPrefab, srcLadder, srcBoulder, panelSprite,
                index: 1, objName: "Booth_01_Balloons_1vs3HP", title: "ช่อง 1 : ลูกโป่ง 1 HP vs 3 HP (หดตัว)",
                accent: new Color(0.20f, 0.56f, 0.86f, 1f),
                worldCenterX: colX[0], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.OddVsEvenBalloonTough,
                prog: "1 HP นัดเดียวแตก (ซ้าย) ↔ 3 HP หดตัว+ลดสปีด (ขวา)",
                sound: "seBalloonDamage (ยิงตอด) + seBalloonPop (แตก) + seArrowFire",
                vfx: "CartoonBalloon หดขนาด (100%→72%→44%) + BalloonHitFX + PopFX"));

            // ช่อง 2 : หมาป่าปาหินใส่แม่หมู → ร่วงเด้งออกหน้ากระเช้าเหมือนเกมจริง
            drivers.Add(BuildWeek05GridBooth(
                srcScene, boothsRoot.transform, refs, extra, springWolfPrefab, autumnWolfPrefab, srcLadder, srcBoulder, panelSprite,
                index: 2, objName: "Booth_02_WolfThrowRock", title: "ช่อง 2 : หมาป่าปาหิน → แม่หมูร่วง",
                accent: new Color(0.88f, 0.44f, 0.22f, 1f),
                worldCenterX: colX[1], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.WolfThrowRockIntercept,
                prog: "Wolf.ThrowRock → ชนตัวแม่หมู → TakeDamage + DeathBounce",
                sound: "seRockThrow + sePlayerFall (เสียงร่วงตกกระเช้า)",
                vfx: "ท่า ThrowRock + แม่หมูเด้งตกหน้ากระเช้า (Fall) แล้วเกิดใหม่"));

            // ช่อง 3 : หมาป่าปีนบันได & ท่าค้าง WaitLadder + BiteRobe (ใช้ Wolf จริงจากด่านคี่ที่มีอนิเมชัน Climb & BiteRobe ครบ)
            drivers.Add(BuildWeek05GridBooth(
                srcScene, boothsRoot.transform, refs, extra, springWolfPrefab, autumnWolfPrefab, srcLadder, srcBoulder, panelSprite,
                index: 3, objName: "Booth_03_LadderClimb", title: "ช่อง 3 : ปีนบันได & ท่าค้าง WaitLadder",
                accent: new Color(0.24f, 0.68f, 0.44f, 1f),
                worldCenterX: colX[2], viewportY: row1Y, boothW: boothWTop, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.LadderClimbHoldBite,
                prog: "LadderSystem: จองขั้น → เล่นท่า Climb จริง → ค้างในล็อค → BiteRobe",
                sound: "seLadderClimb + seGroundRun + seWolfBite ตอนงับ",
                vfx: "Climb.anim → ค้าง spriteWaitLadder ในล็อค → BiteRobe.anim + WolfBiteLadderFX"));

            // ช่อง 4 (กว้าง) : หมาป่าผลักหินยักษ์ & ท่าค้าง spritePushIdle + BoulderFall
            drivers.Add(BuildWeek05GridBooth(
                srcScene, boothsRoot.transform, refs, extra, springWolfPrefab, autumnWolfPrefab, srcLadder, srcBoulder, panelSprite,
                index: 4, objName: "Booth_04_BoulderPush", title: "ช่อง 4 : ผลักหินยักษ์ (Push ↔ PushIdle) → BoulderFall",
                accent: new Color(0.54f, 0.44f, 0.82f, 1f),
                worldCenterX: row2X[0], viewportY: row2Y, boothW: boothWBottom, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.BoulderPushHoldDrop,
                prog: "BoulderSystem: ต่อคิวผา → ดันหิน (Push) → ท่าค้าง → หินถล่มใส่แม่หมู",
                sound: "seBoulderPush + seBoulderFall + seBoulderHit",
                vfx: "ท่า Push สลับท่าค้าง spritePushIdle จริง + หินร่วงใส่แม่หมู"));

            // ช่อง 5 (กว้าง) : ซูม Particle FX + เหตุการณ์จริงระยะใกล้ (~0.50x Macro)
            drivers.Add(BuildWeek05ParticlesZoomBooth(
                srcScene, boothsRoot.transform, refs, extra, springWolfPrefab, panelSprite,
                index: 5, worldCenterX: row2X[1], viewportY: row2Y, boothW: boothWBottom, boothH: boothH));

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = "WEEK 05 — Multi-HP Balloon, ปาหิน, ปีนบันได & ผลักหินยักษ์ (5 ช่อง)";
            stageCtrl.cartoonFont = FindMatchaSquishyFont();
            stageCtrl.headerAccentColor = spec.accent;
            stageCtrl.overviewCamPos = new Vector3(0f, 0f, -10f);
            stageCtrl.overviewOrthoSize = 5.0f;
            stageCtrl.booths = drivers.ToArray();
            EditorUtility.SetDirty(stageCtrl);
        }
        finally
        {
            if (srcScene.IsValid() && srcScene.isLoaded)
            {
                EditorSceneManager.CloseScene(srcScene, true);
            }
        }

        EditorSceneManager.MarkSceneDirty(destScene);
        EditorSceneManager.SaveScene(destScene, targetPath);

        if (!openAfterBuild)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 05 แบบ 5 ช่อง (3+2 Layout: Balloon 1v3HP / ปาหิน→ร่วง / บันได / หินยักษ์ / Macro FX) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static WeekBoothDriver BuildWeek05GridBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        Wolf springWolfPrefab,
        Wolf autumnWolfPrefab,
        LadderSystem srcLadder,
        BoulderSystem srcBoulder,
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

        // ลบ Boulder เก่าที่ติดมากับ Scenery ออกก่อน (ช่อง 4 จะ Clone ตัวจริงที่ผูกกับ BoulderSystem มาใหม่ ไม่ซ้ำ 2 ก้อน)
        foreach (var sr in stageContent.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null && sr.gameObject.name.IndexOf("Boulder", System.StringComparison.OrdinalIgnoreCase) >= 0)
                Object.DestroyImmediate(sr.gameObject);
        }

        // Clone Player แท้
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
            clonedShooter.enabled = (mode == WeekBoothMode.MultiHpBalloonShrink || mode == WeekBoothMode.OddVsEvenBalloonTough);
            clonedShooter.showcaseFxScale = stageScale;
            clonedShooter.showcaseFxParent = viewportRoot.transform;
        }

        Collider2D topArmorCol = null;
        Collider2D bottomArmorCol = null;
        if (mode == WeekBoothMode.WolfThrowRockIntercept)
        {
            clonedPlayer.tag = GameConstants.TagPlayer;
            var rb = clonedPlayer.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                rb.simulated = true;
            }
            foreach (var col in clonedPlayer.GetComponentsInChildren<Collider2D>(true))
            {
                if (col == null) continue;
                bool isShield = col.CompareTag(GameConstants.TagShield) || col.name.IndexOf("Armor", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (isShield)
                {
                    col.enabled = false;
                }
                else
                {
                    col.enabled = true;
                    col.isTrigger = true;
                    col.gameObject.tag = GameConstants.TagPlayer;
                }
            }
        }

        // Clone LadderSystem + stepTransforms[] แท้ทั้งหมดในช่อง 3
        LadderSystem clonedLadder = null;
        if (mode == WeekBoothMode.LadderClimbHoldBite && srcLadder != null)
        {
            GameObject ladderObj = Object.Instantiate(srcLadder.gameObject, stageContent.transform, true);
            ladderObj.name = srcLadder.gameObject.name;
            clonedLadder = ladderObj.GetComponent<LadderSystem>();

            var soOrigL = new SerializedObject(srcLadder);
            var soNewL = new SerializedObject(clonedLadder);
            var origStepsProp = soOrigL.FindProperty("stepTransforms");
            var newStepsProp = soNewL.FindProperty("stepTransforms");
            if (origStepsProp != null && newStepsProp != null && origStepsProp.arraySize > 0)
            {
                newStepsProp.arraySize = origStepsProp.arraySize;
                for (int s = 0; s < origStepsProp.arraySize; s++)
                {
                    Transform origStep = origStepsProp.GetArrayElementAtIndex(s).objectReferenceValue as Transform;
                    if (origStep != null && !origStep.IsChildOf(srcLadder.transform))
                    {
                        GameObject stepCopy = Object.Instantiate(origStep.gameObject, stageContent.transform, true);
                        stepCopy.name = origStep.gameObject.name;
                        newStepsProp.GetArrayElementAtIndex(s).objectReferenceValue = stepCopy.transform;
                    }
                }
            }
            soNewL.FindProperty("isShowcaseMode").boolValue = true;
            soNewL.ApplyModifiedPropertiesWithoutUndo();
        }

        // Clone BoulderSystem + CliffSlots + หินยักษ์แท้ในช่อง 4
        BoulderSystem clonedBoulder = null;
        if (mode == WeekBoothMode.BoulderPushHoldDrop && srcBoulder != null)
        {
            GameObject bSysObj = Object.Instantiate(srcBoulder.gameObject, stageContent.transform, true);
            bSysObj.name = srcBoulder.gameObject.name;
            clonedBoulder = bSysObj.GetComponent<BoulderSystem>();

            // เช็กเผื่อ boulder & cliffWolfSlots ใน Spring.unity เป็นอ็อบเจกต์แยกนอก Hierarchy ของ BoulderSystem
            var soOrigB = new SerializedObject(srcBoulder);
            var origBoulderTr = soOrigB.FindProperty("boulder")?.objectReferenceValue as Transform;
            var origSlotsProp = soOrigB.FindProperty("cliffWolfSlots");

            var soNewB = new SerializedObject(clonedBoulder);
            if (origBoulderTr != null && !origBoulderTr.IsChildOf(srcBoulder.transform))
            {
                GameObject clonedRockBoulder = Object.Instantiate(origBoulderTr.gameObject, stageContent.transform, true);
                clonedRockBoulder.name = origBoulderTr.gameObject.name;
                soNewB.FindProperty("boulder").objectReferenceValue = clonedRockBoulder.transform;
            }

            if (origSlotsProp != null && origSlotsProp.arraySize > 0)
            {
                var newSlotsProp = soNewB.FindProperty("cliffWolfSlots");
                newSlotsProp.arraySize = origSlotsProp.arraySize;
                for (int s = 0; s < origSlotsProp.arraySize; s++)
                {
                    Transform origSlot = origSlotsProp.GetArrayElementAtIndex(s).objectReferenceValue as Transform;
                    if (origSlot != null && !origSlot.IsChildOf(srcBoulder.transform))
                    {
                        GameObject slotCopy = Object.Instantiate(origSlot.gameObject, stageContent.transform, true);
                        slotCopy.name = origSlot.gameObject.name;
                        newSlotsProp.GetArrayElementAtIndex(s).objectReferenceValue = slotCopy.transform;
                    }
                }
            }

            soNewB.FindProperty("isShowcaseMode").boolValue = true;
            soNewB.FindProperty("showcaseScale").floatValue = stageScale;
            soNewB.FindProperty("showcasePlayerTarget").objectReferenceValue = clonedPlayer.transform;
            soNewB.ApplyModifiedPropertiesWithoutUndo();
        }

        Wolf preferredPrimary = (mode == WeekBoothMode.LadderClimbHoldBite && autumnWolfPrefab != null)
            ? autumnWolfPrefab
            : springWolfPrefab;

        Wolf primaryTemplate = null;
        if (preferredPrimary != null)
        {
            primaryTemplate = Object.Instantiate(preferredPrimary, stageContent.transform);
            primaryTemplate.name = mode == WeekBoothMode.LadderClimbHoldBite
                ? "[ShowcaseLadderWolfTemplate]"
                : "[ShowcaseSpringWolfTemplate]";
            primaryTemplate.gameObject.SetActive(false);
        }

        Wolf altTemplate = null;
        if (mode == WeekBoothMode.OddVsEvenBalloonTough && autumnWolfPrefab != null)
        {
            altTemplate = Object.Instantiate(autumnWolfPrefab, stageContent.transform);
            altTemplate.name = "[ShowcaseAutumnWolfTemplate]";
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
        driver.ladderSystemRef = clonedLadder;
        driver.boulderSystemRef = clonedBoulder;
        driver.rockPrefab = extra.rockPrefab;
        driver.arrowPrefab = extra.arrowPrefab;
        driver.topArmorCollider = topArmorCol;
        driver.bottomArmorCollider = bottomArmorCol;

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

    private static WeekBoothDriver BuildWeek05ParticlesZoomBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        Wolf springWolfPrefab,
        Sprite panelSprite,
        int index,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH)
    {
        Color fxAccent = new Color(0.68f, 0.34f, 0.88f, 1f);
        GameObject boothObj = new GameObject("Booth_05_Week05ParticlesZoom");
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
        const float focusSrcY = -1.25f;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;
        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);
        foreach (var sr in stageContent.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null && sr.gameObject.name.IndexOf("Boulder", System.StringComparison.OrdinalIgnoreCase) >= 0)
                sr.gameObject.SetActive(false);
        }

        Wolf fxWolfTemplate = null;
        if (springWolfPrefab != null)
        {
            fxWolfTemplate = Object.Instantiate(springWolfPrefab, stageContent.transform);
            fxWolfTemplate.name = "[MicroscopeSpringWolfTemplate]";
            fxWolfTemplate.gameObject.SetActive(false);
        }

        stageContent.transform.localPosition = new Vector3(-focusSrcX * fxScale, -focusSrcY * fxScale, 0f);
        stageContent.transform.localScale = new Vector3(fxScale, fxScale, 1f);
        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        Transform dummyActor = new GameObject("DummyShooterOrigin").transform;
        dummyActor.SetParent(stageContent.transform, false);

        Transform spotLeft = new GameObject("Spot_BalloonHitPop").transform;
        spotLeft.SetParent(viewportRoot.transform, false);
        spotLeft.localPosition = new Vector3(-2.10f, -0.25f, 0f);

        Transform spotRight = new GameObject("Spot_RockBreakMidAir").transform;
        spotRight.SetParent(viewportRoot.transform, false);
        spotRight.localPosition = new Vector3(+1.75f, +0.10f, 0f);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = "ช่อง 5 : ซูม Particle FX (Macro)";
        driver.accentColor = fxAccent;
        driver.programmerText = "ยิงตอดลูกโป่ง 3 HP & สกัดหินกลางอากาศด้วยตัวแสดงจริง";
        driver.soundText = "seBalloonDamage + seBalloonPop + seRockDestroy";
        driver.vfxText = "BalloonHitFX + BalloonHitRing + BalloonPopFX + RockBreak";
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY - 0.50f, -10f);
        driver.focusOrthoSize = 2.55f;

        driver.mode = WeekBoothMode.Week05ParticlesZoom;
        driver.actorTransform = dummyActor;
        driver.wolfTemplate = fxWolfTemplate;
        driver.rockPrefab = extra.rockPrefab;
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
}
#endif
