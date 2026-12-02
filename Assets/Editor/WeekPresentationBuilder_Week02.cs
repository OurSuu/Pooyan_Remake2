#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static partial class WeekPresentationBuilder
{
    private const string PresentationPanelSpritePath = OutputFolder + "/PresWhite1x1.png";
    private const string AudioManagerPrefabPath = "Assets/Scenes/All/Common/Prefab/AudioManager.prefab";

    private struct ExtractedAutumnRefs
    {
        public PlayerController player;
        public ElevatorRope rope;
        public ArrowShooter shooter;
        public LineRenderer ropeLine;
        public Animator piglet1;
        public Animator piglet2;
        public Transform pigletHand;
        public ParticleSystem pulleyDustFx;
        public Vector3 playerPos;
        public float minY;
        public float maxY;
        public float moveSpeed;
        public float pulleyY;
        public float gondolaOffset;
        public float ropeWidth;
        public float cornerRadius;
        public string shootAnim;
        public string idleAnim;
        public string deadAnim;
        public float shootSpriteTime;
    }

    private struct BoothDefinition
    {
        public int index;
        public string objName;
        public string title;
        public Color accent;
        public float worldCenterX;
        public float focusSrcX;
        public WeekBoothMode mode;
        public string prog;
        public string sound;
        public string vfx;
    }

    private static bool BuildWeek02MultiBoothScene(WeekSpec spec, string targetPath, bool openAfterBuild)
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
        var createdDrivers = new List<WeekBoothDriver>();

        try
        {
            srcScene = EditorSceneManager.OpenScene(SrcAutumn, OpenSceneMode.Additive);
            ExtractedAutumnRefs refs = ExtractAutumnRefs(srcScene);
            if (refs.player == null)
            {
                Debug.LogError("[Pooyan 13-Week] ไม่พบ PlayerController ใน Autumn.unity");
                return false;
            }

            float rightPigletX = refs.piglet2 != null
                ? refs.piglet2.transform.position.x
                : (refs.pigletHand != null ? refs.pigletHand.position.x + 1.4f : refs.playerPos.x + 2.4f);

            const float viewportY = 1.75f;
            const float boothW = 5.20f;
            const float boothH = 4.20f;
            const float stageScale = 0.40f;
            const float focusSrcY = 0.35f;

            BoothDefinition[] defs =
            {
                new BoothDefinition
                {
                    index = 1,
                    objName = "Booth_01_MamaElevator",
                    title = "ช่อง 1 : ระบบแม่หมูขึ้นลง",
                    accent = new Color(0.24f, 0.58f, 0.90f, 1f),
                    worldCenterX = -5.75f,
                    focusSrcX = refs.playerPos.x - 1.25f,
                    mode = WeekBoothMode.MamaElevator,
                    prog = "• PlayerController คุมกระเช้าเลื่อนขึ้นลงตาม MinY–MaxY พร้อมแอนิเมชัน Idle ↔ Fall",
                    sound = "• sePlayerFall (ทดสอบตอนสลับท่าตก)\n• แยกฟังทีละช่องได้จากปุ่ม เสียง มุมบนขวาของการ์ด",
                    vfx = "• MamaPig Sprite & Animator จริงจากด่าน Autumn\n• AutumnSunbeams + FallingLeavesFX + เชือกแนวตั้ง"
                },
                new BoothDefinition
                {
                    index = 2,
                    objName = "Booth_02_PigletRope",
                    title = "ช่อง 2 : ระบบลูกหมูดึงเชือก",
                    accent = new Color(0.18f, 0.68f, 0.46f, 1f),
                    worldCenterX = 0.00f,
                    focusSrcX = (refs.playerPos.x + rightPigletX) * 0.5f - 0.10f,
                    mode = WeekBoothMode.PigletRopePulley,
                    prog = "• ElevatorRope.cs วาดเชือกรอบรอกโค้ง 90° (Quarter Circle Arc 6 Segments) เชื่อมมือลูกหมู 1–2",
                    sound = "• seRopePull เล่น Loop ผ่าน ropeLoopSource อัตโนมัติเฉพาะตอนกระเช้าขยับ (หยุดเมื่อ Idle)",
                    vfx = "• RopeMaterial.mat เลื่อน UV ลายเกลียวเชือกตาม deltaY\n• อนุภาคฝุ่น RopePulleyFX + สลับท่า Piglet_Idle ↔ Piglet_RobePull"
                },
                new BoothDefinition
                {
                    index = 3,
                    objName = "Booth_03_ArrowPool",
                    title = "ช่อง 3 : ระบบยิงธนู & Arrow Pool",
                    accent = new Color(0.92f, 0.45f, 0.22f, 1f),
                    worldCenterX = +5.75f,
                    focusSrcX = refs.playerPos.x - 4.00f,
                    mode = WeekBoothMode.MamaArrowPool,
                    prog = "• ArrowShooter.cs + Object Pool 4 ดอก (จำกัด 2 ดอกบนจอ + Rapid/Reload Cooldown)",
                    sound = "• seArrowFire ยิงซิงก์ท่าง้างธนูของแม่หมู (กดปุ่ม เสียง เพื่อฟังช่องนี้เฉพาะ)",
                    vfx = "• ท่ายิง Shoot ↔ Idle ของแม่หมู + ArrowWind_Autumn\n• หางลม ArrowTrailEffect + CartoonFXHelper Muzzle Gust"
                }
            };

            GameObject boothsRoot = new GameObject("[Week02_SystemBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            for (int i = 0; i < defs.Length; i++)
            {
                var driver = BuildSingleBoothFromAutumn(
                    destScene,
                    boothsRoot.transform,
                    srcScene,
                    refs,
                    defs[i],
                    panelSprite,
                    viewportY,
                    boothW,
                    boothH,
                    stageScale,
                    focusSrcY);
                createdDrivers.Add(driver);
            }

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = "WEEK 02 — ระบบแม่หมู, ลูกหมูดึงรอก & ยิงธนู (แยกช่องตามระบบ + Sound/VFX)";
            stageCtrl.cartoonFont = FindMatchaSquishyFont();
            stageCtrl.headerAccentColor = spec.accent;
            stageCtrl.overviewCamPos = new Vector3(0f, 0f, -10f);
            stageCtrl.overviewOrthoSize = 5.0f;
            stageCtrl.booths = createdDrivers.ToArray();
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

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 02 แบบ 3 ช่อง (Clone จาก Autumn.unity จริง) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static void SetupBoothGalleryCameraAndAudio(Scene destScene)
    {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(0f, 0f, -10f);
        var cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.0f;
        cam.backgroundColor = new Color(0.15f, 0.13f, 0.21f, 1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        SceneManager.MoveGameObjectToScene(camObj, destScene);

        GameObject audioPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(AudioManagerPrefabPath);
        if (audioPrefab != null)
        {
            GameObject audioObj = PrefabUtility.InstantiatePrefab(audioPrefab, destScene) as GameObject;
            if (audioObj != null)
            {
                audioObj.name = "AudioManager";
                foreach (var listener in audioObj.GetComponentsInChildren<AudioListener>(true))
                    UnityEngine.Object.DestroyImmediate(listener);
            }
        }
    }

    private static ExtractedAutumnRefs ExtractAutumnRefs(Scene srcScene)
    {
        ExtractedAutumnRefs r = new ExtractedAutumnRefs
        {
            minY = -3.5f,
            maxY = 3.5f,
            moveSpeed = 2.8f,
            pulleyY = 4.5f,
            gondolaOffset = 0.5f,
            ropeWidth = 0.12f,
            cornerRadius = 0.25f,
            shootAnim = "Shoot",
            idleAnim = "Idle",
            deadAnim = "Fall",
            shootSpriteTime = 0.15f
        };

        foreach (GameObject root in srcScene.GetRootGameObjects())
        {
            if (r.player == null)
                r.player = root.GetComponentInChildren<PlayerController>(true);
        }

        if (r.player != null)
        {
            r.playerPos = r.player.transform.position;
            r.minY = r.player.MinY;
            r.maxY = r.player.MaxY;
            r.moveSpeed = r.player.MoveSpeed;
            r.shootAnim = r.player.ShootAnimName;
            r.idleAnim = r.player.IdleAnimName;
            r.deadAnim = r.player.deadAnimName;
            r.shootSpriteTime = r.player.ShootSpriteTime;

            r.shooter = r.player.GetComponent<ArrowShooter>();
            r.rope = r.player.GetComponent<ElevatorRope>();
            if (r.rope != null)
            {
                r.pulleyY = r.rope.PulleyY;
                r.gondolaOffset = r.rope.GondolaOffset;
                r.ropeWidth = r.rope.RopeWidth;
                r.cornerRadius = r.rope.CornerRadius;
                r.ropeLine = r.rope.LineRenderer;
                r.piglet1 = r.rope.Piglet1;
                r.piglet2 = r.rope.Piglet2;
                r.pigletHand = r.rope.PigletHand;
                r.pulleyDustFx = r.rope.PulleyDustFX;
            }
        }

        return r;
    }

    private static WeekBoothDriver BuildSingleBoothFromAutumn(
        Scene destScene,
        Transform boothsRoot,
        Scene srcScene,
        ExtractedAutumnRefs refs,
        BoothDefinition def,
        Sprite panelSprite,
        float viewportY,
        float boothW,
        float boothH,
        float stageScale,
        float focusSrcY)
    {
        GameObject boothObj = new GameObject(def.objName);
        boothObj.transform.SetParent(boothsRoot, false);
        boothObj.transform.position = new Vector3(def.worldCenterX, viewportY, 0f);

        CreateBoothFrameSprites(boothObj.transform, panelSprite, boothW, boothH, def.accent);

        GameObject viewportRoot = new GameObject("ViewportRoot");
        viewportRoot.transform.SetParent(boothObj.transform, false);
        viewportRoot.transform.localPosition = Vector3.zero;

        var sg = viewportRoot.AddComponent<SortingGroup>();
        sg.sortingOrder = def.index * 10;

        GameObject maskObj = new GameObject("BoothMask");
        maskObj.transform.SetParent(viewportRoot.transform, false);
        maskObj.transform.localScale = new Vector3(boothW, boothH, 1f);
        var spriteMask = maskObj.AddComponent<SpriteMask>();
        spriteMask.sprite = panelSprite;

        // สร้าง StageContent ที่ (0,0,0) scale (1,1,1) ก่อน เพื่อ Clone ทุกชิ้นด้วยพิกัดโลกจาก Autumn.unity เป๊ะ 100%
        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;

        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);

        // Clone Player (แม่หมู + กระเช้า + เกราะ + Animator เดิมทุกชิ้น) ด้วยพิกัด/สเกลจริง
        GameObject clonedPlayer = UnityEngine.Object.Instantiate(refs.player.gameObject, stageContent.transform, true);
        clonedPlayer.name = refs.player.gameObject.name;

        var clonedPc = clonedPlayer.GetComponent<PlayerController>();
        Animator mamaAnim = clonedPc != null && clonedPc.MamaPigRenderer != null
            ? clonedPc.MamaPigRenderer.GetComponent<Animator>()
            : null;
        if (mamaAnim == null)
            mamaAnim = clonedPlayer.GetComponentInChildren<Animator>(true);

        DisablePlayerCombatAndPhysicsForBooth(clonedPlayer);
        ElevatorRope clonedRope = clonedPlayer.GetComponent<ElevatorRope>();
        ArrowShooter clonedShooter = clonedPlayer.GetComponent<ArrowShooter>();

        LineRenderer verticalRopeForBooth1 = null;

        if (def.mode == WeekBoothMode.MamaElevator)
        {
            if (clonedShooter != null) clonedShooter.enabled = false;
            if (clonedRope != null) clonedRope.enabled = false;
            verticalRopeForBooth1 = CreateSimpleVerticalRope(stageContent.transform, refs.ropeLine, refs.ropeWidth);
        }
        else if (def.mode == WeekBoothMode.PigletRopePulley)
        {
            if (clonedShooter != null) clonedShooter.enabled = false;
            if (clonedRope != null)
            {
                clonedRope.enabled = true;
                CloneAndWirePigletRopeSystem(refs, stageContent.transform, clonedRope);
            }
        }
        else if (def.mode == WeekBoothMode.MamaArrowPool)
        {
            if (clonedRope != null) clonedRope.enabled = false;
            if (clonedShooter != null)
            {
                clonedShooter.enabled = true;
                clonedShooter.showcaseFxScale = stageScale;
                clonedShooter.showcaseFxParent = viewportRoot.transform;
            }
        }

        // ย่อส่วน StageContent ทั้งชุดพร้อมกัน -> ตำแหน่ง+ขนาดทุกชิ้นสัมพันธ์กันเหมือนด่านจริง 100%
        stageContent.transform.localPosition = new Vector3(-def.focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        stageContent.transform.localScale = new Vector3(stageScale, stageScale, 1f);

        // ปรับ Rope metrics เป็นพิกัดโลกของช่องนี้ (หลัง StageContent ถูกย่อ-ย้ายเรียบร้อยแล้ว)
        if (def.mode == WeekBoothMode.PigletRopePulley && clonedRope != null)
        {
            float worldPulleyY = stageContent.transform.position.y + refs.pulleyY * stageScale;
            float scaledOffset = refs.gondolaOffset * stageScale;
            float scaledWidth = Mathf.Max(0.032f, refs.ropeWidth * stageScale);
            float scaledRadius = refs.cornerRadius * stageScale;
            clonedRope.ConfigureForShowcaseBooth(worldPulleyY, scaledOffset, scaledWidth, scaledRadius, null, audioEnabled: false);
            PersistRopeBoothSerializedValues(clonedRope, worldPulleyY, scaledOffset, scaledWidth, scaledRadius);
        }
        else if (def.mode == WeekBoothMode.MamaElevator && verticalRopeForBooth1 != null)
        {
            float scaledWidth = Mathf.Max(0.032f, refs.ropeWidth * stageScale);
            verticalRopeForBooth1.startWidth = scaledWidth;
            verticalRopeForBooth1.endWidth = scaledWidth;
        }

        ApplyMaskAndParticleHierarchyScaling(stageContent.transform);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = def.index;
        driver.channelTitle = def.title;
        driver.accentColor = def.accent;
        driver.programmerText = def.prog;
        driver.soundText = def.sound;
        driver.vfxText = def.vfx;
        driver.focusCameraPos = new Vector3(def.worldCenterX, 0.65f, -10f);
        driver.focusOrthoSize = 3.85f;

        driver.mode = def.mode;
        driver.actorTransform = clonedPlayer.transform;
        driver.mamaAnimator = mamaAnim;
        driver.elevatorRope = clonedRope;
        driver.simpleVerticalRope = verticalRopeForBooth1;
        driver.arrowShooter = clonedShooter;
        driver.boothViewportRoot = viewportRoot.transform;

        driver.stageScale = stageScale;
        driver.minLocalY = refs.minY;
        driver.maxLocalY = refs.maxY;
        driver.moveSpeed = refs.moveSpeed;
        driver.pulleyLocalY = refs.pulleyY;
        driver.gondolaLocalOffset = refs.gondolaOffset;
        driver.arrowLeftBoundWorldX = def.worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = def.worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.shootAnimName = refs.shootAnim;
        driver.idleAnimName = refs.idleAnim;
        driver.deadAnimName = refs.deadAnim;
        driver.shootSpriteTime = refs.shootSpriteTime;

        return driver;
    }

    private static void CreateBoothFrameSprites(Transform boothParent, Sprite panelSprite, float w, float h, Color accentColor)
    {
        // พื้นหลังสีเข้มของแต่ละช่อง (อยู่ในสุด)
        GameObject bgObj = new GameObject("ViewportBackdrop");
        bgObj.transform.SetParent(boothParent, false);
        bgObj.transform.localScale = new Vector3(w, h, 1f);
        var bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = panelSprite;
        bgSr.color = new Color(0.09f, 0.08f, 0.14f, 1f);
        bgSr.sortingOrder = -200;

        // กรอบสีการ์ตูนรอบ 4 ด้าน (Overlay บนขอบสุด)
        const float outerT = 0.13f;
        const float innerT = 0.06f;
        CreateBorderStrip(boothParent, panelSprite, "BorderOuter_Top", new Vector3(0f, (h * 0.5f) + (outerT * 0.5f), 0f), new Vector3(w + outerT * 2f, outerT, 1f), new Color(0.23f, 0.13f, 0.09f, 1f), 45);
        CreateBorderStrip(boothParent, panelSprite, "BorderOuter_Bot", new Vector3(0f, -(h * 0.5f) - (outerT * 0.5f), 0f), new Vector3(w + outerT * 2f, outerT, 1f), new Color(0.23f, 0.13f, 0.09f, 1f), 45);
        CreateBorderStrip(boothParent, panelSprite, "BorderOuter_Left", new Vector3(-(w * 0.5f) - (outerT * 0.5f), 0f, 0f), new Vector3(outerT, h, 1f), new Color(0.23f, 0.13f, 0.09f, 1f), 45);
        CreateBorderStrip(boothParent, panelSprite, "BorderOuter_Right", new Vector3((w * 0.5f) + (outerT * 0.5f), 0f, 0f), new Vector3(outerT, h, 1f), new Color(0.23f, 0.13f, 0.09f, 1f), 45);

        Color grayBorderAccent = new Color(0.58f, 0.60f, 0.65f, 1f);
        CreateBorderStrip(boothParent, panelSprite, "BorderAccent_Top", new Vector3(0f, (h * 0.5f) + (innerT * 0.5f), 0f), new Vector3(w + innerT * 2f, innerT, 1f), grayBorderAccent, 46);
        CreateBorderStrip(boothParent, panelSprite, "BorderAccent_Bot", new Vector3(0f, -(h * 0.5f) - (innerT * 0.5f), 0f), new Vector3(w + innerT * 2f, innerT, 1f), grayBorderAccent, 46);
        CreateBorderStrip(boothParent, panelSprite, "BorderAccent_Left", new Vector3(-(w * 0.5f) - (innerT * 0.5f), 0f, 0f), new Vector3(innerT, h, 1f), grayBorderAccent, 46);
        CreateBorderStrip(boothParent, panelSprite, "BorderAccent_Right", new Vector3((w * 0.5f) + (innerT * 0.5f), 0f, 0f), new Vector3(innerT, h, 1f), grayBorderAccent, 46);
    }

    private static void CreateBorderStrip(Transform parent, Sprite sprite, string name, Vector3 localPos, Vector3 localScale, Color col, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = col;
        sr.sortingOrder = sortingOrder;
    }

    private static void CloneAutumnSceneryOnly(Scene srcScene, ExtractedAutumnRefs refs, Transform stageContent)
    {
        HashSet<GameObject> skipExactObjects = new HashSet<GameObject>();
        if (refs.player != null) skipExactObjects.Add(refs.player.gameObject);
        if (refs.piglet1 != null) skipExactObjects.Add(refs.piglet1.gameObject);
        if (refs.piglet2 != null) skipExactObjects.Add(refs.piglet2.gameObject);
        if (refs.pigletHand != null) skipExactObjects.Add(refs.pigletHand.gameObject);
        if (refs.ropeLine != null) skipExactObjects.Add(refs.ropeLine.gameObject);
        if (refs.pulleyDustFx != null) skipExactObjects.Add(refs.pulleyDustFx.gameObject);

        foreach (GameObject root in srcScene.GetRootGameObjects())
        {
            if (IsNonSceneryRoot(root, skipExactObjects))
                continue;

            GameObject copy = UnityEngine.Object.Instantiate(root, stageContent, true);
            copy.name = root.name;
            StripGameplayObjectsInsideClone(copy, skipExactObjects);
        }
    }

    private static bool IsNonSceneryRoot(GameObject root, HashSet<GameObject> skipExact)
    {
        if (root == null) return true;
        if (skipExact.Contains(root)) return true;

        if (root.GetComponent<Camera>() != null || root.GetComponent<Canvas>() != null || root.GetComponent<AudioManager>() != null)
            return true;

        if (root.GetComponent<PlayerController>() != null || root.GetComponent<WolfSpawner>() != null ||
            root.GetComponent<Wolf>() != null || root.GetComponent<BossWolf>() != null ||
            root.GetComponent<GameManager>() != null || root.GetComponent<ScoreManager>() != null ||
            root.GetComponent<StageFlowController>() != null || root.GetComponent<StageCutsceneController>() != null ||
            root.GetComponent<BoulderSystem>() != null || root.GetComponent<LadderSystem>() != null ||
            root.GetComponent<BonusStageManager>() != null)
            return true;

        string n = root.name;
        if (n.IndexOf("EventSystem", StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Canvas", StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Cutscene", StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Wolf", StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Spawner", StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Manager", StringComparison.OrdinalIgnoreCase) >= 0)
            return true;

        return false;
    }

    private static void StripGameplayObjectsInsideClone(GameObject copyRoot, HashSet<GameObject> srcSkipSet)
    {
        // ลบ MonoBehaviour/Child ของศัตรู, ระบบเกม และตัวละครที่จะโคลนแยกต่างหาก (เทียบจากชื่อถ้าเป็น Hierarchy เดียวกัน)
        HashSet<string> skipNames = new HashSet<string>();
        foreach (var go in srcSkipSet)
        {
            if (go != null) skipNames.Add(go.name);
        }

        var toDestroy = new List<GameObject>();
        foreach (Transform t in copyRoot.GetComponentsInChildren<Transform>(true))
        {
            if (t == null || t.gameObject == copyRoot) continue;
            if (skipNames.Contains(t.gameObject.name) ||
                t.GetComponent<Wolf>() != null ||
                t.GetComponent<BossWolf>() != null ||
                t.GetComponent<WolfSpawner>() != null ||
                t.GetComponent<StageCutsceneController>() != null ||
                t.GetComponent<BoulderSystem>() != null ||
                t.GetComponent<LadderSystem>() != null ||
                t.GetComponent<Camera>() != null ||
                t.GetComponent<Canvas>() != null ||
                t.GetComponent<AudioListener>() != null)
            {
                toDestroy.Add(t.gameObject);
            }
        }

        for (int i = 0; i < toDestroy.Count; i++)
        {
            if (toDestroy[i] != null)
                UnityEngine.Object.DestroyImmediate(toDestroy[i]);
        }

        foreach (var col in copyRoot.GetComponentsInChildren<Collider2D>(true))
            col.enabled = false;

        foreach (var listener in copyRoot.GetComponentsInChildren<AudioListener>(true))
            UnityEngine.Object.DestroyImmediate(listener);

        foreach (var src in copyRoot.GetComponentsInChildren<AudioSource>(true))
            UnityEngine.Object.DestroyImmediate(src);
    }

    private static void DisablePlayerCombatAndPhysicsForBooth(GameObject clonedPlayer)
    {
        var pc = clonedPlayer.GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        var meatInd = clonedPlayer.GetComponentInChildren<MeatPickupIndicator>(true);
        if (meatInd != null) meatInd.gameObject.SetActive(false);

        foreach (var col in clonedPlayer.GetComponentsInChildren<Collider2D>(true))
            col.enabled = false;

        foreach (var rb in clonedPlayer.GetComponentsInChildren<Rigidbody2D>(true))
            rb.simulated = false;
    }

    private static LineRenderer CreateSimpleVerticalRope(Transform stageContent, LineRenderer templateLine, float ropeWidth)
    {
        GameObject ropeObj = new GameObject("VerticalRope_Booth1");
        ropeObj.transform.SetParent(stageContent, false);
        var lr = ropeObj.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.textureMode = LineTextureMode.Tile;
        lr.sortingOrder = templateLine != null ? templateLine.sortingOrder : -5;
        lr.sharedMaterial = templateLine != null && templateLine.sharedMaterial != null
            ? templateLine.sharedMaterial
            : Resources.Load<Material>("Material/RopeMaterial");
        lr.startColor = Color.white;
        lr.endColor = Color.white;
        lr.startWidth = ropeWidth;
        lr.endWidth = ropeWidth;
        return lr;
    }

    private static void CloneAndWirePigletRopeSystem(ExtractedAutumnRefs refs, Transform stageContent, ElevatorRope targetRope)
    {
        Animator clonedP1 = null;
        Animator clonedP2 = null;
        Transform clonedHand = null;
        LineRenderer clonedLine = null;
        ParticleSystem clonedDust = null;

        if (refs.piglet1 != null)
        {
            GameObject p1Obj = UnityEngine.Object.Instantiate(refs.piglet1.gameObject, stageContent, true);
            p1Obj.name = refs.piglet1.gameObject.name;
            clonedP1 = p1Obj.GetComponent<Animator>();

            if (refs.pigletHand != null && refs.pigletHand.IsChildOf(refs.piglet1.transform))
            {
                string rel = AnimationUtility.CalculateTransformPath(refs.pigletHand, refs.piglet1.transform);
                clonedHand = p1Obj.transform.Find(rel);
            }
        }

        if (refs.piglet2 != null)
        {
            GameObject p2Obj = UnityEngine.Object.Instantiate(refs.piglet2.gameObject, stageContent, true);
            p2Obj.name = refs.piglet2.gameObject.name;
            clonedP2 = p2Obj.GetComponent<Animator>();

            if (clonedHand == null && refs.pigletHand != null && refs.pigletHand.IsChildOf(refs.piglet2.transform))
            {
                string rel = AnimationUtility.CalculateTransformPath(refs.pigletHand, refs.piglet2.transform);
                clonedHand = p2Obj.transform.Find(rel);
            }
        }

        if (clonedHand == null && refs.pigletHand != null)
        {
            GameObject handObj = UnityEngine.Object.Instantiate(refs.pigletHand.gameObject, stageContent, true);
            handObj.name = refs.pigletHand.gameObject.name;
            clonedHand = handObj.transform;
        }

        if (refs.ropeLine != null)
        {
            GameObject lineObj = UnityEngine.Object.Instantiate(refs.ropeLine.gameObject, stageContent, true);
            lineObj.name = refs.ropeLine.gameObject.name;
            clonedLine = lineObj.GetComponent<LineRenderer>();
        }

        if (refs.pulleyDustFx != null)
        {
            GameObject fxObj = UnityEngine.Object.Instantiate(refs.pulleyDustFx.gameObject, stageContent, true);
            fxObj.name = refs.pulleyDustFx.gameObject.name;
            clonedDust = fxObj.GetComponent<ParticleSystem>();
        }
        else
        {
            GameObject fxPrefab = Resources.Load<GameObject>("FX/RopePulleyFX");
            if (fxPrefab != null)
            {
                GameObject fxObj = UnityEngine.Object.Instantiate(fxPrefab, stageContent);
                fxObj.name = "RopePulleyFX";
                fxObj.transform.position = new Vector3(refs.playerPos.x, refs.pulleyY, 0f);
                clonedDust = fxObj.GetComponent<ParticleSystem>();
            }
        }

        var so = new SerializedObject(targetRope);
        so.FindProperty("lineRenderer").objectReferenceValue = clonedLine;
        so.FindProperty("pigletHand").objectReferenceValue = clonedHand;
        so.FindProperty("piglet1").objectReferenceValue = clonedP1;
        so.FindProperty("piglet2").objectReferenceValue = clonedP2;
        so.FindProperty("pulleyDustFX").objectReferenceValue = clonedDust;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void PersistRopeBoothSerializedValues(ElevatorRope rope, float worldPulleyY, float scaledOffset, float scaledWidth, float scaledRadius)
    {
        var so = new SerializedObject(rope);
        so.FindProperty("pulleyY").floatValue = worldPulleyY;
        so.FindProperty("gondolaOffset").floatValue = scaledOffset;
        so.FindProperty("ropeWidth").floatValue = scaledWidth;
        so.FindProperty("cornerRadius").floatValue = scaledRadius;
        so.FindProperty("isShowcaseBooth").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ApplyMaskAndParticleHierarchyScaling(Transform root)
    {
        foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true))
        {
            if (ps == null) continue;
            var main = ps.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        }
    }

    private static Sprite EnsurePresentationPanelSprite()
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(PresentationPanelSpritePath);
        if (existing != null) return existing;

        EnsureFolder(OutputFolder);
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        Color[] cols = new Color[16 * 16];
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();

        File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), PresentationPanelSpritePath), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(PresentationPanelSpritePath, ImportAssetOptions.ForceUpdate);

        var importer = AssetImporter.GetAtPath(PresentationPanelSpritePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(PresentationPanelSpritePath);
    }
}
#endif
