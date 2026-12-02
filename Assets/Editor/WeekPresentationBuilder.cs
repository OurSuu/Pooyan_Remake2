#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// เครื่องมือสร้าง Scene นำเสนอ 13 สัปดาห์ (Presentation_13Weeks) โดย Copy จากฉากเกมจริงทั้งชุด
/// ไม่แก้ตำแหน่ง Prefab/Animation เอง และไม่ใช้ [InitializeOnLoad] เพื่อไม่ให้ Unity ค้างหรือ Crash
/// </summary>
public static partial class WeekPresentationBuilder
{
    private const string OutputFolder = "Assets/Scenes/Presentation_13Weeks";

    // Source real scenes (verified in ProjectSettings/EditorBuildSettings.asset & PortfolioShowcaseBuilder.cs)
    private const string SrcMainMenu = "Assets/Scenes/All/Common/Scene/MainMenu.unity";
    private const string SrcAutumn = "Assets/Scenes/1_Autumn/Scene/Autumn.unity";
    private const string SrcSpring = "Assets/Scenes/2_Spring/Scene/Spring.unity";
    private const string SrcSpringBonus = "Assets/Scenes/2_Spring/Scene/Spring_Bonus.unity";
    private const string SrcRainy = "Assets/Scenes/4_Rainy/Scene/Rainy.unity";
    private const string SrcRainyBonus = "Assets/Scenes/4_Rainy/Scene/Rainy_Bonus.unity";
    private const string SrcSummer = "Assets/Scenes/5_Summer/Scene/Summer.unity";
    private const string SrcShowcaseVfx = "Assets/Scenes/Portfolio_Showcase/03_Showcase_VFX_Shaders.unity";
    private const string SrcShowcaseAudio = "Assets/Scenes/Portfolio_Showcase/04_Showcase_Audio_Soundboard.unity";

    private const string MatchaFontFallbackGuid = "08dcdf43cb8258549af2df92e4270264";

    private struct WeekSpec
    {
        public PresentationWeekId id;
        public string sourceScene;
        public string targetFileName;
        public string title;
        public Color accent;
        public bool keepCutscenes;
        public bool startMinimized;
        public string prog;
        public string sound;
        public string vfx;
        public string hint;
    }

    private static readonly WeekSpec[] Specs =
    {
        new WeekSpec
        {
            id = PresentationWeekId.Week01_MainMenu_CoreLoop,
            sourceScene = SrcMainMenu,
            targetFileName = "Week_01_MainMenu_CoreLoop.unity",
            title = "WEEK 01 — Core Loop, MainMenu & HighScore",
            accent = new Color(0.95f, 0.39f, 0.54f, 1f),
            keepCutscenes = false,
            prog = "• GameManager, GameState, GameConstants, GameBootstrap\n• ScoreManager + LeaderboardUI (PlayerPrefs Top 5)\n• MainMenuController (1P/2P Cursor & Attract Mode 8s)",
            sound = "• โครงสร้าง AudioManager (แยก bgmSource / sfxSource)\n• bgmMainMenu + seButtonClick ตอนสลับตัวเลือก",
            vfx = "• องค์ประกอบภาพและพื้นหลัง MainMenu จริงครบชุด\n• Balloon Cursor & หน้า Title / Leaderboard UI",
            hint = "• กดปุ่ม +200 / +2,000 / Save TopScore เพื่อเทส ScoreManager สดๆ\n• กด Title / Top 5 เพื่อสลับดูหน้า Leaderboard\n• Shift / ↑↓ เลือก 1P-2P (ได้ยิน UI Click) | H ซ่อนกรอบ"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week02_MamaPig_Rope_Arrow,
            sourceScene = SrcAutumn,
            targetFileName = "Week_02_MamaPig_Rope_Arrow.unity",
            title = "WEEK 02 — Mama Pig, Elevator Rope & Arrow",
            accent = new Color(0.24f, 0.58f, 0.88f, 1f),
            keepCutscenes = false,
            prog = "• PlayerController คุมกระเช้าแม่หมูขึ้น-ลง\n• ArrowShooter + Arrow Pool (สูงสุด 2 นัดบนจอ)\n• ElevatorRope เชือกโค้ง 90° + แอนิเมชันลูกหมูดึงรอก",
            sound = "• seArrowFire (ปรับบาลานซ์ไม่กลบเสียงเป้า)\n• seRopePull ผ่าน ropeLoopSource แยกอิสระตอนขยับลิฟต์",
            vfx = "• RopeMaterial.mat เลื่อน UV ตาม deltaY\n• RopePulleyFX ฝุ่นรอก + ArrowWind_Autumn + WindWisp",
            hint = "• W/S หรือ ↑↓ : ขยับกระเช้า (ดูเชือกโค้ง+ฝุ่นรอก+ลูกหมู)\n• Space : ยิงธนู (ดู Arrow Pool 2 ดอกและหางลม)\n• ปิดหมาป่าชั่วคราวเพื่อโฟกัสระบบแม่หมู & รอกโดยเฉพาะ"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week03_Meat_Armor_ArrowDeflect,
            sourceScene = SrcAutumn,
            targetFileName = "Week_03_Meat_Armor_ArrowDeflect.unity",
            title = "WEEK 03 — Meat, Basket Armor & Arrow Deflect",
            accent = new Color(0.86f, 0.38f, 0.28f, 1f),
            keepCutscenes = false,
            prog = "• MeatWeapon (2-Phase Parabolic + Soft Homing + คอมโบ)\n• TopArmor / BottomArmor (Tag \"Shield\") กันหิน\n• Arrow DeflectDown -> StickIntoGround (สั่น+จางหาย)",
            sound = "• seMeatPickup, seMeatThrow, seMeatHit, seMeatBounce\n• seRockHit (หินโดนเกราะ) / sePlayerFall / seExtraLife",
            vfx = "• RockHitBasket + ShieldParryRing ประกายไฟกันหิน\n• GroundDustImpactFX ฝุ่นตอนธนูปักพื้น + ออร่าก้อนเนื้อ",
            hint = "• ขึ้นบนสุดหยิบเนื้อ (หรือกด Give Meat Now) แล้ว Space ปาใส่หมาป่า\n• ลองรับหินด้วยขอบบน/ล่างกระเช้า (เกราะป้องกัน)\n• ยิงโดนโล่/ตัวหมาป่า ดูธนูดิ่งปักพื้นและเจาะลูกโป่งล่างต่อ"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week04_Wolves_Patterns_Parity,
            sourceScene = SrcSpring,
            targetFileName = "Week_04_Wolves_Patterns_Parity.unity",
            title = "WEEK 04 — Wolf Spawner, 4 Patterns & Parity",
            accent = new Color(0.24f, 0.68f, 0.44f, 1f),
            keepCutscenes = false,
            prog = "• WolfSpawner 5 เลน: Single / Stack / Diagonal / Horizontal\n• สลับทิศด่านคี่ (โรยลง ↓) ↔ ด่านคู่ (ลอยขึ้น ↑)\n• WolfTracker & StageFlowController คุมโควตาการเกิด",
            sound = "• balloonInflateVoices (4 Voices + Sweep Pitch + Panning)\n• seWolfFall ตอนหมาป่าร่วงลงพื้น",
            vfx = "• Animation Loop หมาป่าจริง (Walk / BlowBalloon / Float / Fall)\n• GroundDustImpactFX ฝุ่นกระแทกพื้น",
            hint = "• กดปุ่มสลับแพตเทิร์นด้านล่าง (All 4 / Single / Stack / Diagonal / Sync)\n• ฟังเสียงเป่าลูกโป่ง Stereo Panning ซ้าย-ขวาตามตำแหน่งเกิด"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week05_Balloon_Shield_Ladder_Boulder,
            sourceScene = SrcSpring,
            targetFileName = "Week_05_Balloon_Shield_Ladder_Boulder.unity",
            title = "WEEK 05 — Multi-HP Balloon, Ladder & Boulder",
            accent = new Color(0.20f, 0.56f, 0.72f, 1f),
            keepCutscenes = false,
            prog = "• Balloon Multi-HP + Wolf.OnBalloonDamaged ลดสปีด\n• Wolf กางโล่ / ปาหิน (WolfProjectile)\n• LadderSystem ปีนบันได & BoulderSystem ดันหินยักษ์",
            sound = "• seBalloonPop, seBalloonDamage, seShieldBlock, seLadderClimb\n• seRockThrow, seRockDestroy, seBoulderPush / Fall / Hit",
            vfx = "• Shader CartoonBalloon (เปลี่ยนสี+หดตัวเมื่อ HP ลด)\n• BalloonPopFX, BalloonHitFX และ RockBreak",
            hint = "• ยิงตอดลูกโป่งด่านคู่ ดูการหดตัว-เปลี่ยนสี-ช้าลง\n• ปล่อยให้หมาป่ารอดถึงพื้น/ผา ดูระบบปีนบันไดและดันหินยักษ์"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week06_BossSystems_Scaling,
            sourceScene = SrcRainy,
            targetFileName = "Week_06_BossSystems_Scaling.unity",
            title = "WEEK 06 — BossWolf & Level Scaling",
            accent = new Color(0.86f, 0.30f, 0.56f, 1f),
            keepCutscenes = false,
            prog = "• BossWolf ด่านคู่ (Boss Quota Lock, เกราะ 5 นัด, เนื้อ 1 ที)\n• TreeTopBossWolf (บอสยอดไม้ด่านคี่) & บทลงโทษหลุดผา\n• LevelManager + LevelConfig สเกลความยากตามด่าน",
            sound = "• seShieldBlock ปะทะเกราะบอส, seFruitDrop / seFruitHit\n• bgmStageClear (ปราบบอส) และ bgmGameOver",
            vfx = "• ลูกโป่งบอสกระพริบ (bossFlash) + โทนสีชมพู Pink Boss\n• Fruit + CartoonSparkleHDR",
            hint = "• ตั้งโควต้าทดสอบไว้ 4 ตัว (ยิง 3 ตัว -> บอสโผล่ทันที)\n• หรือกดปุ่ม Spawn Boss Now! เพื่อเรียก BossWolf ออกมาเลย"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week07_BonusStages,
            sourceScene = SrcSpringBonus,
            targetFileName = "Week_07_BonusStages.unity",
            title = "WEEK 07 — Bonus Stages (Spring Meat & Rainy Fruit)",
            accent = new Color(0.82f, 0.36f, 0.64f, 1f),
            keepCutscenes = false,
            prog = "• 2 ด่านโบนัสจริง: Spring Meat Bonus (ปาเนื้อล้วน) & Rainy Fruit Bonus (บอสปาผลไม้)\n• SetMeatBonusMode(true) ใช้ HeldMeat ล้วนไม่มีลูกธนู + เนื้อเด้งลูกโป่งเปล่า\n• Rainy BonusBossWolf ปาผลไม้ 3 ชนิด ไล่คอมโบ Nakamoto Chain (100 → 8,000) & Perfect +10,000",
            sound = "• แยกเพลงด่านโบนัสเฉพาะ: bgmBonus / bgmBonusMeat / bgmBonusFruit\n• เสียงยิงผลไม้แตก (seFruitHit), ปาเนื้อ & เนื้อเด้งลูกโป่งเปล่า (seMeatBounce)",
            vfx = "• Fruit จริง 3 ชนิด (Strawberry / Cherry / Peach) พร้อม GlowAura & SparkleTrail\n• PopFX & Meat Bounce Cartoon Sparks บน Macro Booth 0.50x",
            hint = "• ช่อง 1-2 คือ Spring Bonus (ปาเนื้อล้วน & เนื้อเด้งลูกโป่งเปล่า)\n• ช่อง 3-5 คือ Rainy Bonus (BonusBossWolf ปาผลไม้ 3 ชนิด + ซูม Particle FX)"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week08_Theme_Autumn_Spring,
            sourceScene = SrcAutumn,
            targetFileName = "Week_08_Theme_Autumn_Spring.unity",
            title = "WEEK 08 — All 5 Season Stage Themes & Skins Switcher",
            accent = new Color(0.84f, 0.44f, 0.16f, 1f),
            keepCutscenes = false,
            prog = "• รวมฉากหลักทั้ง 5 ฤดูไว้ในกรอบเดียว: Autumn → Spring → Winter → Rainy → Summer\n• Copy ตำแหน่ง เชือกรอก ElevatorRope ลูกหมูดึงเชือก แม่หมู หมาป่า และอนิเมชันจากเกมหลักจริง",
            sound = "• กดเปิดเสียงเพื่อฟัง BGM ประจำฤดูที่กำลังแสดง (bgmAutumn/Spring/Winter/Rainy/Summer)\n• พร้อมเสียงดึงเชือกรอกและเสียงบรรยากาศฝนในด่าน Rainy",
            vfx = "• โชว์บรรยากาศและสกินประจำฤดูครบ 5 ด่าน: Sunbeams, Sakura, Snow, RainWeatherFX, Summer Glow\n• พร้อมเชือกรอกโค้งมน RopeMaterial, ฝุ่นรอก และหมาป่าเดิน-เป่าลูกโป่ง-ลอยตามกติกาจริง",
            hint = "• ระบบจะสลับโชว์ทั้ง 5 ฤดูให้อัตโนมัติ (หรือกด [Space] / ปุ่มสลับด่านถัดไปได้เลย)"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week09_Theme_Winter_Rainy_Summer,
            sourceScene = SrcMainMenu,
            targetFileName = "Week_09_Theme_Winter_Rainy_Summer.unity",
            title = "WEEK 09 — Complete Cutscene System (MainMenu to Clear)",
            accent = new Color(0.26f, 0.56f, 0.84f, 1f),
            keepCutscenes = true,
            prog = "• เล่นคัทซีนจริงจาก StageCutsceneController ตั้งเเต่หน้า MainMenu\n• ตำเเหน่ง ความเร็ว ระยะเวลา เเละอนิเมชันตรงตามเกมจริง 100%",
            sound = "• bgmMainMenuCutscene / bgmStageIntro / bgmStage2Clear\n• เสียงลูกโป่งลอย + ฝีเท้าแยกบทบาท (Wolf / Mama / Piglets)",
            vfx = "• MainMenu: ลูกหมู 2 ปล่อยลูกโป่งลอยไปเป็นปุ่ม Select Cursor\n• Stage 1-4: ลักพาตัว วิ่งไล่กวด เเละลดกระเช้าแม่หมูลงพื้น",
            hint = "• สลับอัตโนมัติครบ 4 คัทซีน (MainMenu -> Autumn -> Spring -> Rainy)\n• กด [Space] / [Left/Right] เพื่อข้ามหรือย้อนดูเเต่ละคัทซีนได้"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week10_InScene_Cutscenes,
            sourceScene = SrcAutumn,
            targetFileName = "Week_10_InScene_Cutscenes.unity",
            title = "WEEK 10 — UI Systems, Scoring & End Screens (6 Booths)",
            accent = new Color(0.62f, 0.34f, 0.82f, 1f),
            keepCutscenes = false,
            prog = "• MainMenu UI (1P/2P + Attract) / Gameplay HUD (Lives, Wolves, Cliff)\n• ScoreManager (Combo & 1-Up) / StageClear / GameOver / NameEntry / Top 5",
            sound = "• seButtonClick / seArrowFire (Name Entry) / seExtraLife (30k/70k)\n• seBalloonPop / seMeatHit / bgmStageClear / bgmGameOver",
            vfx = "• Floating Score Popups (+200 / +400 / +800 / +1600 / 1-UP!)\n• NES Gold Bonus Transition Overlay & GameOver Scene Cleanup",
            hint = "• กดเลข 1–6 เพื่อโฟกัสแต่ละ UI (ช่อง 6 ใช้ ↑↓ / Space กรอกชื่อ 3 ตัวได้!)\n• กดปุ่ม Auto / Action ในการ์ดเพื่อเทส 1-Up, Combo, GameOver, NameEntry"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week11_ProceduralDSP_SpatialAudio,
            sourceScene = SrcShowcaseAudio,
            targetFileName = "Week_11_ProceduralDSP_SpatialAudio.unity",
            title = "WEEK 11 — Procedural C# DSP & Spatial Audio",
            accent = new Color(0.88f, 0.54f, 0.14f, 1f),
            keepCutscenes = false,
            startMinimized = true,
            prog = "• RetroSFXSynth (สังเคราะห์ 44.1kHz PCM จากโค้ด C# ล้วน)\n• Multi-Voice Footstep Pooling (4 ช่อง) ใน AudioManager",
            sound = "• Pulse/Triangle Wave + Noise + Crossfade Loop (12 คลิป Fallback)\n• Stereo Panning (-7.5..+7.5) & Pitch แยกตัวละคร 4 บทบาท",
            vfx = "• UI Soundboard Studio พร้อม Live 24-Band Audio Spectrum",
            hint = "• กด Play เพื่อเปิด Soundboard Studio เต็มจอ\n• กด [H] เพื่อเปิด/ปิดการ์ดสรุป Week 11 มุมขวาบน"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week12_PortfolioShowcase,
            sourceScene = SrcShowcaseVfx,
            targetFileName = "Week_12_PortfolioShowcase.unity",
            title = "WEEK 12 — Portfolio Showcase Architecture",
            accent = new Color(0.24f, 0.62f, 0.56f, 1f),
            keepCutscenes = false,
            startMinimized = true,
            prog = "• Editor Automation (PortfolioShowcaseBuilder + Stage + Demo)\n• รวมระบบ Showcase 4 Scenes พร้อมปุ่มสลับมุมกล้อง",
            sound = "• รวม Showcase 04: 6 Audio Groups จัดหมวดชัดเจน",
            vfx = "• 7-Block VFX Architecture ย่อส่วน 5 ฤดู + SpriteMask + Hierarchy Scale\n• 12 ช่องจำลองสถานการณ์ VFX อาวุธ/ศัตรูจากเกมจริง",
            hint = "• สำรวจบอร์ด 7-Block VFX & Shaders (กด H เปิด/ปิดการ์ดสรุป)"
        },
        new WeekSpec
        {
            id = PresentationWeekId.Week13_Polish_Balance,
            sourceScene = SrcRainy,
            targetFileName = "Week_13_Polish_Balance.unity",
            title = "WEEK 13 — Final Balance, Bug Fixes & Polish",
            accent = new Color(0.32f, 0.68f, 0.36f, 1f),
            keepCutscenes = true,
            prog = "• ปรับบาลานซ์ด่าน Rainy: BossWolf (สปีด 1.70–1.95, เกราะ 5 นัด)\n• ปรับ HP ลูกโป่งด่านคู่ (3–4 HP) และแก้ BiteArrow ไม่ Loop",
            sound = "• จูน Mix ระหว่าง BGM, Rain Ambience, Cutscene Fade & Combat SFX",
            vfx = "• ปรับการหดตัวลูกโป่ง (0.44f) ให้ยิงยุติธรรม & ตรวจ Polish ครบชุด",
            hint = "• เล่นด่าน Rainy ฉบับสมบูรณ์ (Cutscene → Wave → BossWolf)"
        }
    };

    [MenuItem("Tools/Pooyan 13-Week Presentation/Build All 13 Week Scenes (Safe Sequential)", priority = 0)]
    public static void BuildAll13Weeks()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        int built = 0;
        for (int i = 0; i < Specs.Length; i++)
        {
            if (BuildSingleWeek(Specs[i], openAfterBuild: false))
            {
                built++;
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[Pooyan 13-Week] สร้างครบทั้ง {built}/{Specs.Length} Week Scenes เรียบร้อยแล้วที่ {OutputFolder}");

        string week01Path = OutputFolder + "/" + Specs[0].targetFileName;
        if (File.Exists(week01Path))
        {
            EditorSceneManager.OpenScene(week01Path, OpenSceneMode.Single);
        }
    }

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 01 - MainMenu & Core Loop", priority = 20)]
    public static void BuildWeek01() => BuildByIndex(0);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 02 - Mama Pig, Rope & Arrow", priority = 21)]
    public static void BuildWeek02() => BuildByIndex(1);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 03 - Meat, Armor & Arrow Deflect", priority = 22)]
    public static void BuildWeek03() => BuildByIndex(2);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 04 - Wolves, 4 Patterns & Parity", priority = 23)]
    public static void BuildWeek04() => BuildByIndex(3);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 05 - Multi-HP Balloon, Ladder & Boulder", priority = 24)]
    public static void BuildWeek05() => BuildByIndex(4);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 06 - Boss Systems & Scaling", priority = 25)]
    public static void BuildWeek06() => BuildByIndex(5);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 07 - Bonus Stages (Spring Meat & Rainy Fruit)", priority = 26)]
    public static void BuildWeek07() => BuildByIndex(6);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 08 - All 5 Season Themes & Skins Switcher", priority = 27)]
    public static void BuildWeek08() => BuildByIndex(7);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 09 - Complete Cutscene System (MainMenu to Clear)", priority = 28)]
    public static void BuildWeek09() => BuildByIndex(8);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 10 - UI, Scoring & End Screens (6 Booths)", priority = 29)]
    public static void BuildWeek10() => BuildByIndex(9);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 11 - Procedural DSP & Spatial Audio", priority = 30)]
    public static void BuildWeek11() => BuildByIndex(10);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 12 - Portfolio Showcase Architecture", priority = 31)]
    public static void BuildWeek12() => BuildByIndex(11);

    [MenuItem("Tools/Pooyan 13-Week Presentation/Week 13 - Final Balance & Polish", priority = 32)]
    public static void BuildWeek13() => BuildByIndex(12);

    private static void BuildByIndex(int index)
    {
        if (index < 0 || index >= Specs.Length) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        BuildSingleWeek(Specs[index], openAfterBuild: true);
        AssetDatabase.SaveAssets();
    }

    private static bool BuildSingleWeek(WeekSpec spec, bool openAfterBuild)
    {
        string targetPath = OutputFolder + "/" + spec.targetFileName;

        if (spec.id == PresentationWeekId.Week02_MamaPig_Rope_Arrow)
        {
            return BuildWeek02MultiBoothScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week03_Meat_Armor_ArrowDeflect)
        {
            return BuildWeek03MultiBoothScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week04_Wolves_Patterns_Parity)
        {
            return BuildWeek04MultiBoothScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week05_Balloon_Shield_Ladder_Boulder)
        {
            return BuildWeek05MultiBoothScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week06_BossSystems_Scaling)
        {
            return BuildWeek06MultiBoothScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week07_BonusStages)
        {
            return BuildWeek07MultiBoothScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week08_Theme_Autumn_Spring)
        {
            return BuildWeek08ThemeGalleryScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week09_Theme_Winter_Rainy_Summer)
        {
            return BuildWeek09CutscenesGalleryScene(spec, targetPath, openAfterBuild);
        }

        if (spec.id == PresentationWeekId.Week10_InScene_Cutscenes)
        {
            return BuildWeek10UIScoringScene(spec, targetPath, openAfterBuild);
        }

        if (!CloneRealScene(spec.sourceScene, targetPath)) return false;

        Scene scene = EditorSceneManager.OpenScene(targetPath, OpenSceneMode.Single);
        ConfigureWeekScene(scene, spec);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, targetPath);

        if (!openAfterBuild)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Debug.Log($"[Pooyan 13-Week] สร้าง {spec.title} เรียบร้อยที่: {targetPath}");
        return true;
    }

    private static void ConfigureWeekScene(Scene scene, WeekSpec spec)
    {
        if (!spec.keepCutscenes)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                var cutscenes = root.GetComponentsInChildren<StageCutsceneController>(true);
                foreach (var cs in cutscenes)
                {
                    cs.enableCutscenes = false;
                    cs.playMainMenuLoop = false;
                    cs.enabled = false;
                    EditorUtility.SetDirty(cs);
                }
            }
        }

        var ctrl = AttachOrReplacePresentationController(scene);
        ctrl.weekId = spec.id;
        ctrl.weekTitle = spec.title;
        ctrl.cartoonFont = FindMatchaSquishyFont();
        ctrl.headerAccentColor = spec.accent;
        ctrl.startMinimized = spec.startMinimized;
        ctrl.programmerNotes = spec.prog;
        ctrl.soundNotes = spec.sound;
        ctrl.vfxNotes = spec.vfx;
        ctrl.controlsHint = spec.hint;
        EditorUtility.SetDirty(ctrl);
    }

    private static TMP_FontAsset FindMatchaSquishyFont()
    {
        foreach (string guid in AssetDatabase.FindAssets("Matcha t:TMP_FontAsset"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font != null) return font;
        }

        string fallbackPath = AssetDatabase.GUIDToAssetPath(MatchaFontFallbackGuid);
        if (!string.IsNullOrEmpty(fallbackPath))
        {
            TMP_FontAsset fallbackFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fallbackPath);
            if (fallbackFont != null) return fallbackFont;
        }

        return null;
    }

    private static WeekPresentationController AttachOrReplacePresentationController(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "[WeekPresentation]")
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        GameObject host = new GameObject("[WeekPresentation]");
        SceneManager.MoveGameObjectToScene(host, scene);
        return host.AddComponent<WeekPresentationController>();
    }

    private static bool CloneRealScene(string sourcePath, string targetPath)
    {
        if (!File.Exists(sourcePath))
        {
            Debug.LogError("[Pooyan 13-Week] ไม่พบ Scene ต้นฉบับ: " + sourcePath);
            return false;
        }

        EnsureFolder(OutputFolder);

        Scene loadedTarget = SceneManager.GetSceneByPath(targetPath);
        if (loadedTarget.IsValid() && loadedTarget.isLoaded)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        if (File.Exists(targetPath))
        {
            AssetDatabase.DeleteAsset(targetPath);
        }

        bool copied = AssetDatabase.CopyAsset(sourcePath, targetPath);
        AssetDatabase.Refresh();
        if (!copied)
        {
            Debug.LogError("[Pooyan 13-Week] Copy Scene ไม่สำเร็จ: " + sourcePath + " -> " + targetPath);
            return false;
        }

        return true;
    }

    private static void EnsureFolder(string assetPath)
    {
        string normalized = assetPath.Replace('\\', '/');
        string[] parts = normalized.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }
}
#endif
