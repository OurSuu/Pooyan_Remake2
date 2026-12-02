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
    private const string AutumnWolfPrefabPath = "Assets/Scenes/1_Autumn/Prefab/Wolf/Wolf.prefab";

    private static bool BuildWeek04MultiBoothScene(WeekSpec spec, string targetPath, bool openAfterBuild)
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
            Wolf springWolfPrefab = null;
            foreach (GameObject root in srcScene.GetRootGameObjects())
            {
                var spawner = root.GetComponentInChildren<WolfSpawner>(true);
                if (spawner != null && spawner.WolfPrefab != null)
                {
                    springWolfPrefab = spawner.WolfPrefab;
                    break;
                }
            }
            Wolf autumnWolfPrefab = AssetDatabase.LoadAssetAtPath<Wolf>(AutumnWolfPrefabPath);

            // Layout 2 แถว x 3 คอลัมน์ = 6 ช่องชัดเจน + การ์ดใต้แต่ละช่องพอดีพิกเซล 1920x1080
            const float boothW = 5.30f;
            const float boothH = 2.45f;
            const float row1Y = 3.116f;
            const float row2Y = -1.588f;
            const float stageScale = 0.285f;
            const float focusSrcX = 0.00f;
            const float focusSrcY = -0.10f;

            float[] colX = { -5.75f, 0.00f, +5.75f };

            GameObject boothsRoot = new GameObject("[Week04_6SystemBooths]");
            SceneManager.MoveGameObjectToScene(boothsRoot, destScene);

            // ช่อง 1 : Pattern 1 - Single (เกิดเดี่ยวทีละตัว)
            drivers.Add(BuildWeek04GridBooth(
                srcScene, boothsRoot.transform, refs, springWolfPrefab, autumnWolfPrefab, panelSprite,
                index: 1, objName: "Booth_01_PatternSingle", title: "ช่อง 1 : Pattern Single (เดี่ยว)",
                accent: new Color(0.24f, 0.68f, 0.44f, 1f),
                worldCenterX: colX[0], viewportY: row1Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.WolfPatterns4Wave, fixedPatternIndex: 0,
                prog: "WolfSpawner: เกิดทีละ 1 ตัว วิ่งซ้าย→ขวาไปตามเลน",
                sound: "balloonInflateVoices + seGroundRun วิ่งหญ้า",
                vfx: "SpringWolf (Run→BlowBalloon→Float) + ลูกโป่งฟ้า"));

            // ช่อง 2 : Pattern 2 - Stack (ซ้อนเลนเดียวกัน)
            drivers.Add(BuildWeek04GridBooth(
                srcScene, boothsRoot.transform, refs, springWolfPrefab, autumnWolfPrefab, panelSprite,
                index: 2, objName: "Booth_02_PatternStack", title: "ช่อง 2 : Pattern Stack (ซ้อนเลน)",
                accent: new Color(0.20f, 0.58f, 0.86f, 1f),
                worldCenterX: colX[1], viewportY: row1Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.WolfPatterns4Wave, fixedPatternIndex: 1,
                prog: "Stack Wave: ปล่อย 2 ตัวลงเลนเดิม ซ้อนแนวตั้ง",
                sound: "balloonInflate Sweep 2 จังหวะต่อเนื่อง",
                vfx: "หมาป่า 2 ตัวซ้อนคอลัมน์เดียว (ปูทางคอมโบธนู)"));

            // ช่อง 3 : Pattern 3 - Diagonal (เรียงทแยง 3 ตัว)
            drivers.Add(BuildWeek04GridBooth(
                srcScene, boothsRoot.transform, refs, springWolfPrefab, autumnWolfPrefab, panelSprite,
                index: 3, objName: "Booth_03_PatternDiagonal", title: "ช่อง 3 : Pattern Diagonal (ทแยง)",
                accent: new Color(0.90f, 0.48f, 0.20f, 1f),
                worldCenterX: colX[2], viewportY: row1Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.WolfPatterns4Wave, fixedPatternIndex: 2,
                prog: "Diagonal: สลับ 3 เลนเป็นขั้นบันไดทแยงมุม",
                sound: "Stereo Panning เสียงเป่าไล่ซ้าย→ขวา 3 เลน",
                vfx: "ขบวนหมาป่า 3 ตัวขึ้นไล่ระดับเป็นขั้นบันได"));

            // ช่อง 4 : Pattern 4 - Horizontal Sync (หน้ากระดานพร้อมกัน)
            drivers.Add(BuildWeek04GridBooth(
                srcScene, boothsRoot.transform, refs, springWolfPrefab, autumnWolfPrefab, panelSprite,
                index: 4, objName: "Booth_04_PatternHorizontal", title: "ช่อง 4 : Pattern Horizontal (แถว)",
                accent: new Color(0.84f, 0.34f, 0.56f, 1f),
                worldCenterX: colX[0], viewportY: row2Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.WolfPatterns4Wave, fixedPatternIndex: 3,
                prog: "Horizontal Sync: วิ่งและปล่อยลูกโป่งพร้อมกัน 3 ตัว",
                sound: "4-Voice Pooling ไม่ตีกันตอนเป่าพร้อมกัน",
                vfx: "แผงหน้ากระดาน 3 ตัวลอยขึ้นพร้อมกัน"));

            // ช่อง 5 : สลับคู่/คี่ Parity (โรยลง ↓ vs บินขึ้น ↑)
            drivers.Add(BuildWeek04GridBooth(
                srcScene, boothsRoot.transform, refs, springWolfPrefab, autumnWolfPrefab, panelSprite,
                index: 5, objName: "Booth_05_OddEvenParity", title: "ช่อง 5 : สลับทิศ บินขึ้น ↑ / โรยลง ↓",
                accent: new Color(0.32f, 0.46f, 0.88f, 1f),
                worldCenterX: colX[1], viewportY: row2Y, boothW: boothW, boothH: boothH,
                stageScale: stageScale, focusSrcX: focusSrcX, focusSrcY: focusSrcY,
                mode: WeekBoothMode.OddEvenParityDemo, fixedPatternIndex: -1,
                prog: "สลับ Parity: ด่านคี่โรยตัวลง ↓ ↔ ด่านคู่บินขึ้น ↑",
                sound: "แยก Pitch & Panning ซ้าย (ด่านคี่) / ขวา (ด่านคู่)",
                vfx: "ซ้าย: Wolf Autumn (แดง 1 HP ↓) | ขวา: Spring (ฟ้า 3 HP ↑)"));

            // ช่อง 6 : ซูม Animation + Particle FX ระยะใกล้ (0.48x)
            drivers.Add(BuildWeek04ParticlesZoomGridBooth(
                srcScene, boothsRoot.transform, refs, springWolfPrefab, panelSprite,
                index: 6, worldCenterX: colX[2], viewportY: row2Y, boothW: boothW, boothH: boothH));

            GameObject controllerObj = new GameObject("[WeekPresentation]");
            SceneManager.MoveGameObjectToScene(controllerObj, destScene);
            var stageCtrl = controllerObj.AddComponent<WeekBoothStageController>();
            stageCtrl.weekId = spec.id;
            stageCtrl.weekTitle = "WEEK 04 — Wolf Spawner 4 Patterns, บินขึ้น/โรยลง Parity & FX (6 ช่อง)";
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

        Debug.Log($"[Pooyan 13-Week] สร้าง Week 04 แบบ 6 ช่อง (4 Patterns + ขึ้น/ลง Parity + FX Zoom) เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static WeekBoothDriver BuildWeek04GridBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Wolf springWolfPrefab,
        Wolf autumnWolfPrefab,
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
        int fixedPatternIndex,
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

        Wolf primaryTemplate = null;
        if (springWolfPrefab != null)
        {
            primaryTemplate = Object.Instantiate(springWolfPrefab, stageContent.transform);
            primaryTemplate.name = "[ShowcaseSpringWolfTemplate]";
            primaryTemplate.gameObject.SetActive(false);
        }

        Wolf altTemplate = null;
        if (mode == WeekBoothMode.OddEvenParityDemo && autumnWolfPrefab != null)
        {
            altTemplate = Object.Instantiate(autumnWolfPrefab, stageContent.transform);
            altTemplate.name = "[ShowcaseAutumnWolfTemplate]";
            altTemplate.gameObject.SetActive(false);
        }

        stageContent.transform.localPosition = new Vector3(-focusSrcX * stageScale, -focusSrcY * stageScale, 0f);
        stageContent.transform.localScale = new Vector3(stageScale, stageScale, 1f);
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
        driver.fixedPatternIndex = fixedPatternIndex;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;
        driver.wolfTemplate = primaryTemplate;
        driver.wolfTemplateAlt = altTemplate;
        driver.stageScale = stageScale;
        driver.groundLocalY = -3.65f;
        driver.maxLocalY = +3.55f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;

        return driver;
    }

    private static WeekBoothDriver BuildWeek04ParticlesZoomGridBooth(
        Scene srcScene,
        Transform boothsRoot,
        ExtractedAutumnRefs refs,
        Wolf springWolfPrefab,
        Sprite panelSprite,
        int index,
        float worldCenterX,
        float viewportY,
        float boothW,
        float boothH)
    {
        Color fxAccent = new Color(0.68f, 0.34f, 0.88f, 1f);
        GameObject boothObj = new GameObject("Booth_06_Week04ParticlesZoom");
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

        const float fxScale = 0.48f;
        const float focusSrcX = -0.35f;
        const float focusSrcY = -2.25f;

        GameObject stageContent = new GameObject("StageContent");
        stageContent.transform.SetParent(viewportRoot.transform, false);
        stageContent.transform.position = Vector3.zero;
        stageContent.transform.localScale = Vector3.one;
        CloneAutumnSceneryOnly(srcScene, refs, stageContent.transform);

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

        Transform spotBlow = new GameObject("Spot_BlowBalloon").transform;
        spotBlow.SetParent(viewportRoot.transform, false);
        spotBlow.localPosition = new Vector3(-0.95f, -0.55f, 0f);

        Transform spotImpact = new GameObject("Spot_GroundDustImpact").transform;
        spotImpact.SetParent(viewportRoot.transform, false);
        spotImpact.localPosition = new Vector3(+1.05f, 0.15f, 0f);

        var driver = boothObj.AddComponent<WeekBoothDriver>();
        driver.boothIndex = index;
        driver.channelTitle = "ช่อง 6 : ซูม Animation + FX ใกล้";
        driver.accentColor = fxAccent;
        driver.programmerText = "จังหวะเป่าลูกโป่ง & ตอนตกพื้น WolfTracker + Particle ใกล้ๆ";
        driver.soundText = "seGroundRun + PlayBalloonInflateAt + seWolfFall";
        driver.vfxText = "BlowBalloon + CartoonBalloon + GroundDustImpactFX";
        driver.focusCameraPos = new Vector3(worldCenterX, viewportY - 0.50f, -10f);
        driver.focusOrthoSize = 2.55f;

        driver.mode = WeekBoothMode.Week04ParticlesZoom;
        driver.boothViewportRoot = viewportRoot.transform;
        driver.stageContentTransform = stageContent.transform;
        driver.wolfTemplate = fxWolfTemplate;
        driver.fxSpotB = spotBlow;
        driver.fxSpotC = spotImpact;
        driver.stageScale = fxScale;
        driver.groundLocalY = -3.65f;
        driver.maxLocalY = +3.55f;
        driver.arrowLeftBoundWorldX = worldCenterX - (boothW * 0.5f) - 0.15f;
        driver.arrowRightBoundWorldX = worldCenterX + (boothW * 0.5f) + 0.15f;
        driver.arrowBottomBoundWorldY = viewportY - (boothH * 0.5f) - 0.35f;

        return driver;
    }
}
#endif
