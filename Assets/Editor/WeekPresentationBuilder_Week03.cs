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
    private const string FallbackRockPrefabPath = "Assets/Scenes/1_Autumn/Prefab/Wolf/Rock.prefab";

    private struct Week03ExtraRefs
    {
        public Wolf wolfPrefab;
        public GameObject meatPrefab;
        public GameObject rockPrefab;
        public GameObject arrowPrefab;
        public Material parryRingMaterial;
    }

    private static bool BuildWeek03MultiBoothScene(WeekSpec spec, string targetPath, bool openAfterBuild)
    {
        if (!File.Exists(SrcAutumn))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ Autumn.unity ต้นฉบับ: " + SrcAutumn);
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
            srcScene = EditorSceneManager.OpenScene(SrcAutumn, OpenSceneMode.Additive);
            ExtractedAutumnRefs refs = ExtractAutumnRefs(srcScene);
            if (refs.player == null)
            {
                Debug.LogError("[Pooyan 13-Week] ไม่พบ PlayerController ใน Autumn.unity");
                return false;
            }

            Week03ExtraRefs extra = ExtractWeek03ExtraRefs(srcScene, refs);

            const float viewportY = 1.75f;
            const float boothW = 3.95f;
            const float boothH = 4.20f;
            const float stageScale = 0.36f;
            const float focusSrcY = 0.35f;

            float[] worldCenters = { -6.495f, -2.165f, +2.165f, +6.495f };

            GameObject boothsRoot = new GameObject("[Week03_SystemBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            // -----------------------------------------------------------------
            // ช่อง 1 : ระบบปาเนื้อ & คอมโบ (MeatWeapon 2-Phase + Soft Homing)
            // -----------------------------------------------------------------
            drivers.Add(BuildWeek03GameplayBooth(
                srcScene,
                boothsRoot.transform,
                refs,
                extra,
                panelSprite,
                index: 1,
                objName: "Booth_01_MeatCombo",
                title: "ช่อง 1 : ปาเนื้อ & คอมโบ",
                accent: new Color(0.88f, 0.38f, 0.28f, 1f),
                worldCenterX: worldCenters[0],
                viewportY: viewportY,
                boothW: boothW,
                boothH: boothH,
                stageScale: stageScale,
                focusSrcY: focusSrcY,
                mode: WeekBoothMode.MeatParabolicCombo,
                prog: "• MeatWeapon.cs วิถีโค้ง 2-Phase Parabolic\n• Soft Homing & Chain-Steering กวาดหมาป่าต่อกัน",
                sound: "• seMeatPickup (หยิบเนื้อจากรอก)\n• seMeatThrow / seMeatHit / seWolfFall",
                vfx: "• HeldMeatVisual ในมือแม่หมู + MeatAutumn Aura\n• หมาป่าปล่อยลูกโป่งลอยขึ้น & ฝุ่นตกพื้น"));

            // -----------------------------------------------------------------
            // ช่อง 2 : ระบบเกราะกระเช้ากันหิน (TopArmor / BottomArmor)
            // -----------------------------------------------------------------
            drivers.Add(BuildWeek03GameplayBooth(
                srcScene,
                boothsRoot.transform,
                refs,
                extra,
                panelSprite,
                index: 2,
                objName: "Booth_02_BasketArmor",
                title: "ช่อง 2 : เกราะกันหิน",
                accent: new Color(0.24f, 0.58f, 0.88f, 1f),
                worldCenterX: worldCenters[1],
                viewportY: viewportY,
                boothW: boothW,
                boothH: boothH,
                stageScale: stageScale,
                focusSrcY: focusSrcY,
                mode: WeekBoothMode.BasketArmorShield,
                prog: "• TopArmor & BottomArmor (Tag \"Shield\")\n• WolfProjectile.DeflectDown สะท้อนหินออกจากกระเช้า",
                sound: "• seRockThrow (เสียงปาหิน)\n• seRockHit (เสียงหินกระทบเกราะกระเช้า)",
                vfx: "• Rock.prefab หมุนปะทะขอบบน-ล่างกระเช้า\n• ประกาย RockHitBasketFX + ท่า ThrowRock"));

            // -----------------------------------------------------------------
            // ช่อง 3 : ระบบธนูโดนปัด & ปักพื้น (DeflectDown -> StickIntoGround)
            // -----------------------------------------------------------------
            drivers.Add(BuildWeek03GameplayBooth(
                srcScene,
                boothsRoot.transform,
                refs,
                extra,
                panelSprite,
                index: 3,
                objName: "Booth_03_ArrowDeflect",
                title: "ช่อง 3 : ธนูโดนปัด/ปักพื้น",
                accent: new Color(0.20f, 0.66f, 0.44f, 1f),
                worldCenterX: worldCenters[2],
                viewportY: viewportY,
                boothW: boothW,
                boothH: boothH,
                stageScale: stageScale,
                focusSrcY: focusSrcY,
                mode: WeekBoothMode.ArrowDeflectStick,
                prog: "• Arrow.DeflectDown จัดแนวคอลัมน์ → ดิ่งลงพื้น\n• StickIntoGround (สั่น 0.15s + ปัก 1s + จางหาย)",
                sound: "• seArrowFire ตอนยิงธนู\n• seRockHit ตอนปลายธนูปักลงพื้นดิน",
                vfx: "• ท่า BiteArrow งับธนู + WolfBiteArrowFX\n• GroundDustImpactFX ฟุ้งตอนธนูปักพื้น"));

            // -----------------------------------------------------------------
            // ช่อง 4 : เจาะลึก Particle Effects & Shaders (Zoom 1:1!)
            // -----------------------------------------------------------------
            drivers.Add(BuildWeek03ParticleMicroscopeBooth(
                srcScene,
                boothsRoot.transform,
                refs,
                extra,
                panelSprite,
                index: 4,
                worldCenterX: worldCenters[3],
                viewportY: viewportY,
                boothW: boothW,
                boothH: boothH));

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = "WEEK 03 — ปาเนื้อคอมโบ, เกราะกันหิน, ธนูโดนปัด + ช่องซูม Particle FX (4 ช่อง)";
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

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 03 แบบ 4 ช่อง (+ ช่อง Particle Zoom 1:1) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static Week03ExtraRefs ExtractWeek03ExtraRefs(Scene srcScene, ExtractedAutumnRefs refs)
    {
        Week03ExtraRefs extra = new Week03ExtraRefs();

        foreach (GameObject root in srcScene.GetRootGameObjects())
        {
            var spawner = root.GetComponentInChildren<WolfSpawner>(true);
            if (spawner != null && spawner.WolfPrefab != null)
            {
                extra.wolfPrefab = spawner.WolfPrefab;
                break;
            }
        }

        if (refs.player != null)
            extra.meatPrefab = refs.player.MeatPrefab;

        if (extra.wolfPrefab != null)
        {
            var soWolf = new SerializedObject(extra.wolfPrefab);
            extra.rockPrefab = soWolf.FindProperty("rockPrefab")?.objectReferenceValue as GameObject;
        }
        if (extra.rockPrefab == null)
            extra.rockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackRockPrefabPath);

        if (refs.shooter != null)
        {
            var soShooter = new SerializedObject(refs.shooter);
            GameObject arrowPrefab = soShooter.FindProperty("arrowPrefab")?.objectReferenceValue as GameObject;
            extra.arrowPrefab = arrowPrefab;
            if (arrowPrefab != null)
            {
                var arrowComp = arrowPrefab.GetComponent<Arrow>();
                if (arrowComp != null)
                {
                    var soArrow = new SerializedObject(arrowComp);
                    extra.parryRingMaterial = soArrow.FindProperty("parryRingMaterial")?.objectReferenceValue as Material;
                }
            }
        }

        return extra;
    }

    private static WeekBoothDriver BuildWeek03GameplayBooth(
        Scene srcScene,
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

        var sg = viewportRoot.AddComponent<SortingGroup>();
        sg.sortingOrder = index * 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;

        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);

        // Clone Player แท้
        GameObject clonedPlayer = UnityEngine.Object.Instantiate(refs.player.gameObject, stageContent.transform, true);
        clonedPlayer.name = refs.player.gameObject.name;

        var clonedPc = clonedPlayer.GetComponent<PlayerController>();
        Animator mamaAnim = clonedPc != null && clonedPc.MamaPigRenderer != null
            ? clonedPc.MamaPigRenderer.GetComponent<Animator>()
            : clonedPlayer.GetComponentInChildren<Animator>(true);

        Transform clonedMeatSpawn = clonedPc != null ? clonedPc.MeatSpawnPoint : null;
        GameObject clonedHeldMeat = clonedPc != null ? clonedPc.HeldMeatVisual : null;
        if (clonedHeldMeat != null && extra.meatPrefab != null)
        {
            var hmvSr = clonedHeldMeat.GetComponent<SpriteRenderer>();
            var prefabSr = extra.meatPrefab.GetComponent<SpriteRenderer>();
            if (hmvSr != null && prefabSr != null && prefabSr.sprite != null)
            {
                hmvSr.sprite = prefabSr.sprite;
                hmvSr.color = Color.white;
                clonedHeldMeat.transform.localScale = new Vector3(1.8f, 0.9f, 1f);
            }
            clonedHeldMeat.SetActive(false);
        }

        // Disable PlayerController + ElevatorRope (ใช้เชือกแนวตั้งเบาๆ แทน)
        DisablePlayerCombatAndPhysicsForBooth(clonedPlayer);

        var clonedRope = clonedPlayer.GetComponent<ElevatorRope>();
        if (clonedRope != null) clonedRope.enabled = false;
        LineRenderer verticalRope = CreateSimpleVerticalRope(stageContent.transform, refs.ropeLine, refs.ropeWidth);

        var clonedShooter = clonedPlayer.GetComponent<ArrowShooter>();
        if (clonedShooter != null)
        {
            clonedShooter.enabled = (mode == WeekBoothMode.ArrowDeflectStick);
            clonedShooter.showcaseFxScale = stageScale;
            clonedShooter.showcaseFxParent = viewportRoot.transform;
        }

        Collider2D topArmorCol = null;
        Collider2D bottomArmorCol = null;
        if (mode == WeekBoothMode.BasketArmorShield)
        {
            // เปิดใช้งาน Collider2D เฉพาะชิ้นเกราะ Tag "Shield" และเปิด Kinematic RB ให้ Trigger ทำงานแน่นอน
            var rb = clonedPlayer.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                rb.simulated = true;
            }

            float maxY = float.MinValue;
            float minY = float.MaxValue;
            foreach (var col in clonedPlayer.GetComponentsInChildren<Collider2D>(true))
            {
                if (col == null || col.gameObject == clonedPlayer) continue;
                bool isShield = col.CompareTag(GameConstants.TagShield) || col.name.IndexOf("Armor", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (!isShield) continue;

                col.enabled = true;
                col.isTrigger = true;
                if (col.transform.localPosition.y > maxY) { maxY = col.transform.localPosition.y; topArmorCol = col; }
                if (col.transform.localPosition.y < minY) { minY = col.transform.localPosition.y; bottomArmorCol = col; }
            }
        }

        // ปรับตำแหน่ง MamaPig ให้เหมาะกับแต่ละช่อง
        Vector3 actorLocalPos = clonedPlayer.transform.localPosition;
        if (mode == WeekBoothMode.MeatParabolicCombo)
            actorLocalPos.y = 1.65f;
        else if (mode == WeekBoothMode.BasketArmorShield)
            actorLocalPos.y = 0.05f;
        else if (mode == WeekBoothMode.ArrowDeflectStick)
            actorLocalPos.y = 1.15f;
        clonedPlayer.transform.localPosition = actorLocalPos;

        // Clone Wolf Template (ปิดไว้สำหรับเสกใน Booth 1 และ Booth 3)
        Wolf clonedWolfTemplate = null;
        if ((mode == WeekBoothMode.MeatParabolicCombo || mode == WeekBoothMode.ArrowDeflectStick) && extra.wolfPrefab != null)
        {
            clonedWolfTemplate = UnityEngine.Object.Instantiate(extra.wolfPrefab, stageContent.transform);
            clonedWolfTemplate.name = "[ShowcaseWolfTemplate]";
            clonedWolfTemplate.gameObject.SetActive(false);
        }

        // Wolf ปาหินฝั่งซ้ายในช่อง 2
        Animator throwerAnim = null;
        if (mode == WeekBoothMode.BasketArmorShield && extra.wolfPrefab != null)
        {
            Wolf thrower = UnityEngine.Object.Instantiate(extra.wolfPrefab, stageContent.transform);
            thrower.name = "WolfRockThrower_Showcase";
            thrower.transform.localPosition = new Vector3(actorLocalPos.x - 5.9f, actorLocalPos.y + 1.0f, 0f);
            thrower.Initialize(null, descending: true, speed: 0f, shield: false, rockThrow: false, overrideBalloonHP: 1, overrideColorType: BalloonColorType.PinkRed);
            thrower.ConfigureForShowcaseBooth(stationaryHover: true, shieldEnabled: false, scale: stageScale, customDeadGroundY: -3.5f, customTopDestroyY: 10f, audioEnabled: false);
            foreach (var c in thrower.GetComponentsInChildren<Collider2D>(true)) c.enabled = false;
            throwerAnim = thrower.GetComponentInChildren<Animator>(true);
        }

        // จัดวาง StageContent เพื่อให้ Mama Pig อยู่ขวาของช่อง เปิดพื้นที่ซ้ายกว้างสำหรับวิถีเนื้อ/หิน/ธนู
        float focusSrcX = refs.playerPos.x - 2.95f;
        stageContent.transform.localPosition = new Vector3(-focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        stageContent.transform.localScale = new Vector3(stageScale, stageScale, 1f);

        if (verticalRope != null)
        {
            float scaledWidth = Mathf.Max(0.03f, refs.ropeWidth * stageScale);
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
        driver.focusCameraPos = new Vector3(worldCenterX, 0.65f, -10f);
        driver.focusOrthoSize = 3.85f;

        driver.mode = mode;
        driver.actorTransform = clonedPlayer.transform;
        driver.mamaAnimator = mamaAnim;
        driver.playerControllerRef = clonedPc;
        driver.simpleVerticalRope = verticalRope;
        driver.arrowShooter = clonedShooter;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;

        driver.meatPrefab = extra.meatPrefab;
        driver.meatSpawnPoint = clonedMeatSpawn;
        driver.heldMeatVisual = clonedHeldMeat;
        driver.rockPrefab = extra.rockPrefab;
        driver.arrowPrefab = extra.arrowPrefab;
        driver.wolfTemplate = clonedWolfTemplate;
        driver.throwerWolfAnimator = throwerAnim;
        driver.topArmorCollider = topArmorCol;
        driver.bottomArmorCollider = bottomArmorCol;
        driver.parryRingMaterial = extra.parryRingMaterial;

        driver.stageScale = stageScale;
        driver.minLocalY = refs.minY;
        driver.maxLocalY = refs.maxY;
        driver.moveSpeed = refs.moveSpeed;
        driver.pulleyLocalY = refs.pulleyY;
        driver.gondolaLocalOffset = refs.gondolaOffset;
        driver.groundLocalY = -3.50f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;
        driver.shootAnimName = refs.shootAnim;
        driver.idleAnimName = refs.idleAnim;
        driver.deadAnimName = refs.deadAnim;
        driver.shootSpriteTime = refs.shootSpriteTime;

        return driver;
    }

    private static WeekBoothDriver BuildWeek03ParticleMicroscopeBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Week03ExtraRefs extra,
        Sprite panelSprite,
        int index,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH)
    {
        Color fxAccent = new Color(0.68f, 0.34f, 0.88f, 1f);
        GameObject boothObj = new GameObject("Booth_04_ParticlesZoom");
        boothObj.transform.SetParent(boothsRoot, false);
        boothObj.transform.position = new Vector3(worldCenterX, viewportY, 0f);

        CreateBoothFrameSprites(boothObj.transform, panelSprite, boothW, boothH, fxAccent);

        GameObject viewportRoot = new GameObject("ViewportRoot");
        viewportRoot.transform.SetParent(boothObj.transform, false);

        var sg = viewportRoot.AddComponent<SortingGroup>();
        sg.sortingOrder = index * 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        maskObj.AddComponent<SpriteMask>().sprite = panelSprite;

        const float fxStageScale = 0.72f;
        const float focusSrcY = -1.97f;

        // ฉาก Autumn จริงแบบ Zoom ใกล้ (0.72x) ให้เห็นพื้นหญ้าจริงด้านล่างและท้องฟ้าด้านบนชัดเจน
        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;
        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);

        // Clone Player สำหรับเหตุการณ์หินปะทะเกราะบนกระเช้าจริง (TopArmor) มุมขวาบนของช่อง 4
        GameObject basketDemoPlayer = UnityEngine.Object.Instantiate(refs.player.gameObject, stageContent.transform, true);
        basketDemoPlayer.name = "Microscope_BasketArmorActor";
        DisablePlayerCombatAndPhysicsForBooth(basketDemoPlayer);
        var bRope = basketDemoPlayer.GetComponent<ElevatorRope>();
        if (bRope != null) bRope.enabled = false;
        var bShooter = basketDemoPlayer.GetComponent<ArrowShooter>();
        if (bShooter != null) bShooter.enabled = false;

        var bRb = basketDemoPlayer.GetComponent<Rigidbody2D>();
        if (bRb != null)
        {
            bRb.bodyType = RigidbodyType2D.Kinematic;
            bRb.gravityScale = 0f;
            bRb.linearVelocity = Vector2.zero;
            bRb.simulated = true;
        }

        Collider2D topArmorCol = null;
        float bestArmorY = float.MinValue;
        foreach (var col in basketDemoPlayer.GetComponentsInChildren<Collider2D>(true))
        {
            if (col == null || col.gameObject == basketDemoPlayer) continue;
            bool isShield = col.CompareTag(GameConstants.TagShield) || col.name.IndexOf("Armor", System.StringComparison.OrdinalIgnoreCase) >= 0;
            if (!isShield) continue;
            if (col.transform.localPosition.y > bestArmorY)
            {
                bestArmorY = col.transform.localPosition.y;
                topArmorCol = col;
            }
        }
        if (topArmorCol != null)
        {
            topArmorCol.enabled = true;
            topArmorCol.isTrigger = true;
        }

        // Wolf Template สำหรับเหตุการณ์โล่ปัดธนูและงับธนูในช่อง 4
        Wolf fxWolfTemplate = null;
        if (extra.wolfPrefab != null)
        {
            fxWolfTemplate = UnityEngine.Object.Instantiate(extra.wolfPrefab, stageContent.transform);
            fxWolfTemplate.name = "[MicroscopeWolfTemplate]";
            fxWolfTemplate.gameObject.SetActive(false);
        }

        stageContent.transform.localPosition = new Vector3(0f, -focusSrcY * fxStageScale, 0f);
        stageContent.transform.localScale = new Vector3(fxStageScale, fxStageScale, 1f);

        // จัดตำแหน่งมุมขวาบนของช่อง 4 ให้ Basket & TopArmor ชัดพอดีกรอบ (World: centerX + 1.25, viewportY + 0.85)
        basketDemoPlayer.transform.position = new Vector3(worldCenterX + 1.25f, viewportY + 0.85f, 0f);

        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        // ปรับสีพื้นหลังเบาลงเล็กน้อยเพื่อให้แสงและอนุภาค Particle ตัดกันเด่นชัดเจน (ยกเว้นตัว Player)
        foreach (var sr in stageContent.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null && !sr.transform.IsChildOf(basketDemoPlayer.transform))
                sr.color = sr.color * new Color(0.75f, 0.75f, 0.80f, 1f);
        }

        // โชว์ MeatAutumn (MeatAura + CometTrail FX) ลอยหมุนมุมซ้ายบนของช่อง 4
        Transform meatTransform = null;
        MeatAuraEffect meatAura = null;
        if (extra.meatPrefab != null)
        {
            GameObject showcaseMeat = UnityEngine.Object.Instantiate(extra.meatPrefab, viewportRoot.transform);
            showcaseMeat.name = "Microscope_MeatAura";
            showcaseMeat.transform.localPosition = new Vector3(-1.05f, 1.05f, 0f);
            showcaseMeat.transform.localScale = showcaseMeat.transform.localScale * 0.85f;
            var mw = showcaseMeat.GetComponent<MeatWeapon>();
            if (mw != null) UnityEngine.Object.DestroyImmediate(mw);
            var rb = showcaseMeat.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;
            foreach (var col in showcaseMeat.GetComponentsInChildren<Collider2D>(true)) col.enabled = false;
            foreach (var tr in showcaseMeat.GetComponentsInChildren<TrailRenderer>(true))
                if (tr != null) tr.widthMultiplier *= 0.85f;
            ApplyMaskAndParticleHierarchyScaling(showcaseMeat.transform);
            foreach (var psr in showcaseMeat.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (psr != null)
                {
                    psr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                    psr.sortingOrder = Mathf.Max(psr.sortingOrder, 12);
                }
            }
            meatTransform = showcaseMeat.transform;
            meatAura = showcaseMeat.GetComponentInChildren<MeatAuraEffect>(true);
        }

        // จุดเกิดเหตุการณ์จริงระยะใกล้ (Bottom = ลูกธนูร่วงปักพื้นเกิดฝุ่น / Top-Center = หมาป่ารับธนู)
        Transform spotB = new GameObject("FX_Spot_ArrowFallGroundDust").transform;
        spotB.SetParent(viewportRoot.transform, false);
        spotB.localPosition = new Vector3(-0.65f, -0.30f, 0f);

        Transform spotC = new GameObject("FX_Spot_WolfShieldBite").transform;
        spotC.SetParent(viewportRoot.transform, false);
        spotC.localPosition = new Vector3(0.05f, 0.55f, 0f);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = "ช่อง 4 : ซูม Particle + เหตุการณ์จริง";
        driver.accentColor = fxAccent;
        driver.programmerText = "• ยกตัวละคร & อาวุธจริงมาเล่นจังหวะปะทะระยะใกล้ เพื่อโชว์ Particle ของระบบ Week 3 ชัดๆ";
        driver.soundText = "• ซิงก์เสียง seRockThrow, seRockHit ตามจังหวะปะทะในช่องนี้";
        driver.vfxText = "• เนื้อหมุน(MeatAura) + หินชนกระเช้า(RockHitBasket)\n• งับธนู(WolfBiteFX) + ธนูร่วงปักพื้น(GroundDust)";
        driver.focusCameraPos = new Vector3(worldCenterX, 0.65f, -10f);
        driver.focusOrthoSize = 3.85f;

        driver.mode = WeekBoothMode.Week03ParticlesZoom;
        driver.actorTransform = basketDemoPlayer.transform;
        driver.playerControllerRef = basketDemoPlayer.GetComponent<PlayerController>();
        driver.topArmorCollider = topArmorCol;
        driver.wolfTemplate = fxWolfTemplate;
        driver.rockPrefab = extra.rockPrefab;
        driver.arrowPrefab = extra.arrowPrefab;
        driver.microscopeMeatTransform = meatTransform;
        driver.microscopeMeatAura = meatAura;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;
        driver.fxSpotB = spotB;
        driver.fxSpotC = spotC;
        driver.parryRingMaterial = extra.parryRingMaterial;
        driver.stageScale = fxStageScale;
        driver.groundLocalY = -3.50f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;

        return driver;
    }
}
#endif
