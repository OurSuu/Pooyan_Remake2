using UnityEngine;

public enum WolfProjectileType
{
    Rock,
    Fruit
}

/// <summary>
/// หินและผลไม้ที่หมาป่าปามา - ยิงทิ้งได้แต้ม โดนตัวก็เสียเลือดนะจ๊ะ
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class WolfProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // ความเร็วของที่ปามา
    [SerializeField] private float destroyY = -6f; // ร่วงเกินเส้นนี้ก็ลบทิ้งเลย

    [Header("Hit & Break FX Particles")]
    [Tooltip("พรีแฟบ Particle Effect ตอนยิงหินแตก (RockBreak)")]
    [SerializeField] private GameObject rockBreakPrefab;
    [Tooltip("พรีแฟบ Particle Effect ตอนหินปาโดนกระเช้า/เกราะแม่หมู (RockHitBasket)")]
    [SerializeField] private GameObject rockHitBasketPrefab;

    private static GameObject cachedBreakPrefab;
    private static GameObject cachedHitBasketPrefab;

    private WolfProjectileType type; // ประเภทของอาวุธ
    private Vector2 velocity; // ความเร็วและทิศทาง
    private bool destroyed; // พังไปหรือยัง
    private bool isDeflected; // กระดอนหรือชนกิ่งไม้/โล่แล้วหรือยัง

    [Header("Trajectory Mode (โหมดวิถีการปา)")]
    [Tooltip("เปิดใช้ระบบวิถีปาหินโค้งแบบ NES 1985 (ถ้าปิด = ใช้โค้ดเดิมที่เล็งตามตัวผู้เล่นตรงๆ 100%)")]
    [SerializeField] private bool useArcadeTrajectory = true;
    [SerializeField] private float arcGravity = 2.6f; // แรงโน้มถ่วงวิถีโค้งแบบ NES (โค้งพุ่งแนวราบเข้าช่องหน้ากระเช้า ไม่ใช่ปาย้อยตั้งฉากลงหลังคา)
    [Tooltip("ระยะดักด้านล่างตัว Player: ค่าติดน้อยลงเพื่อให้หินลอยเสยขึ้นสูงเข้าแนวแม่หมูมากขึ้น")]
    [SerializeField] private float downwardLeadOffset = 0.25f;
    [Tooltip("ความเร็วหมุนของก้อนหินขณะลอยกลางอากาศ (องศา/วิ, 0 = ไม่หมุน)")]
    [SerializeField] private float tumbleSpeed = 180f;

    // ติดตามจำนวนหินที่กำลังบินอยู่บนจอ (จำกัด 3 ก้อนตามตู้ Arcade)
    public static int ActiveRockCount { get; private set; } = 0;
    private bool countedAsRock = false;
    private bool hasGravity = false; // เปิดใช้แรงโน้มถ่วงสำหรับวิถีโค้ง
    private float showcaseScale = 1f;
    [HideInInspector] public float showcaseFloorWorldY = -4.5f;
    [HideInInspector] public bool emitShowcaseAudio = true;

    public void ConfigureForShowcaseBooth(Vector2 worldVelocity, float scale, float customArcGravity, float customDestroyY, bool audioEnabled, float customFloorWorldY = float.NaN)
    {
        type = WolfProjectileType.Rock;
        gameObject.tag = GameConstants.TagEnemyProjectile;
        showcaseScale = scale;
        emitShowcaseAudio = audioEnabled;
        if (!float.IsNaN(customFloorWorldY))
            showcaseFloorWorldY = customFloorWorldY;
        else
            showcaseFloorWorldY = customDestroyY;
        hasGravity = true;
        velocity = worldVelocity;
        arcGravity = customArcGravity;
        destroyY = customDestroyY;
        transform.localScale = transform.localScale * scale;
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
    }

    public void ConfigureForShowcaseFruit(float fallSpeedWorld, float scale, float customDestroyY, bool audioEnabled)
    {
        type = WolfProjectileType.Fruit;
        gameObject.tag = GameConstants.TagEnemyProjectile;
        showcaseScale = scale;
        emitShowcaseAudio = audioEnabled;
        hasGravity = false;
        tumbleSpeed = 0f;
        velocity = Vector2.down * fallSpeedWorld;
        destroyY = customDestroyY;
        transform.localScale = transform.localScale * scale;
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
        foreach (var ps in GetComponentsInChildren<ParticleSystem>(true))
        {
            var m = ps.main;
            m.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var psr = ps.GetComponent<ParticleSystemRenderer>();
            if (psr != null) psr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
    }

    private void OnDestroy()
    {
        if (countedAsRock)
        {
            ActiveRockCount = Mathf.Max(0, ActiveRockCount - 1);
            countedAsRock = false;
        }
    }

    // เล็งปาใส่ผู้เล่น
    public void LaunchAtPlayer(WolfProjectileType projectileType)
    {
        type = projectileType;
        gameObject.tag = GameConstants.TagEnemyProjectile; // แปะแท็กให้รู้ว่าเป็นของอันตราย

        if (type == WolfProjectileType.Rock && !countedAsRock)
        {
            countedAsRock = true;
            ActiveRockCount++;
        }

        var player = PlayerController.Instance != null ? PlayerController.Instance : FindAnyObjectByType<PlayerController>(); // หาตัวแม่หมู

        if (useArcadeTrajectory)
        {
            LaunchArcade(player);
        }
        else
        {
            LaunchLegacy(player); // โค้ดเดิมที่ล็อคเป้าแม่หมู (สำรองไว้ 100% สลับกลับได้)
        }
    }

    // ==========================================
    // [โค้ดเดิม 100%] เล็งพุ่งตรงเข้าหาแม่หมูเป๊ะๆ
    // ==========================================
    private void LaunchLegacy(PlayerController player)
    {
        hasGravity = false;
        if (player != null)
        {
            Vector2 dir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
            velocity = dir * speed;
        }
        else
        {
            velocity = Vector2.right * speed;
        }
    }

    // ==============================================================================
    // [โหมด NES 1985] ปาพุ่งวิถีโค้งแนวราบ (Shallow Parabolic Arc) เข้าช่องหน้ากระเช้าแม่หมู
    // ==============================================================================
    private void LaunchArcade(PlayerController player)
    {
        hasGravity = true;

        // ใช้แรงโน้มถ่วงวิถีโค้งตื้น (ป้องกันกรณี Prefab เก่าใน Inspector เซ็ตค่า 9.8 ค้างไว้จนหินย้อยตกใส่หลังคากระเช้า)
        if (arcGravity > 3.5f) arcGravity = 2.6f;

        // เล็งสูงขึ้น: ถ้าแม่หมูอยู่สูงกว่าหมาป่า ให้ปาเสยเข้าหาตัวแม่หมูตรงๆ/เหนือขึ้นเล็กน้อยเพื่อให้โดนช่วงด้านบนได้ด้วย
        float playerY = player != null ? player.transform.position.y : transform.position.y;
        float leadOffset = (playerY - transform.position.y) > 0.4f ? -0.2f : Mathf.Min(downwardLeadOffset, 0.35f);
        float targetY = playerY - leadOffset;
        float targetX = player != null ? (player.transform.position.x - 0.25f) : (transform.position.x + 6f);

        // คำนวณระยะห่างแนวนอน และปลดล็อกให้หมาป่าปาเสยขึ้นสูงไปดักแม่หมูได้
        float dx = Mathf.Max(2.5f, targetX - transform.position.x);
        float rawDy = targetY - transform.position.y;
        float clampedDy = Mathf.Clamp(rawDy, -6.0f, 7.5f);

        // ความเร็วพุ่งไปข้างหน้าแนวราบ (6.5 หน่วย/วิ)
        float vx = Mathf.Max(6.5f, speed);
        float timeToTarget = dx / vx;

        // คำนวณแรงส่งแนวตั้งต้น (Vy0) รองรับมุมปาเสยขึ้นสูงได้แรงขึ้น
        float vy0 = (clampedDy / timeToTarget) + 0.5f * arcGravity * timeToTarget;
        vy0 = Mathf.Clamp(vy0, -7.5f, 9.8f);

        velocity = new Vector2(vx, vy0);
    }

    // ปาลงมาตรงๆ (ใช้ตอนบอสอยู่บนต้นไม้)
    public void LaunchDown(WolfProjectileType projectileType, float fallSpeed = 4f)
    {
        hasGravity = false;
        type = projectileType;
        gameObject.tag = GameConstants.TagEnemyProjectile;
        velocity = Vector2.down * fallSpeed; // พุ่งลงล่างอย่างเดียว
    }

    private void Update()
    {
        // เกมหยุดเพราะแม่หมูตายอยู่ หินก็ต้องหยุดด้วยนะ
        if (GameManager.Instance != null && GameManager.Instance.DeathFreeze) return; 

        // คำนวณแรงโน้มถ่วงดึงหินให้โค้งย้อยแบบ NES
        if (hasGravity)
        {
            velocity.y -= arcGravity * Time.deltaTime;
        }
        
        // ขยับไปตามทิศทางที่เล็งไว้
        transform.position += (Vector3)(velocity * Time.deltaTime);

        // หมุนก้อนหินให้ดูมีน้ำหนักและสมจริงขณะพุ่ง
        if (tumbleSpeed != 0f)
        {
            transform.Rotate(0f, 0f, -tumbleSpeed * Time.deltaTime);
        }

        // ถ้าร่วงเลยจอ หรือหลุดออกนอกจอไปไกลๆ ก็ทำลายทิ้งซะ
        if (transform.position.y < destroyY || transform.position.x < -12f || transform.position.x > 12f)
            Destroy(gameObject);
    }

    // เวลาชนกับอะไรซักอย่าง
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (destroyed || isDeflected) return;

        // ถ้าชนโล่ (หรืออะไรที่กันได้)
        if (other.CompareTag(GameConstants.TagShield))
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.OnProjectileHit(); // มีเสียงดังป๊าบ!
            }
            SpawnHitBasketEffect(transform.position);
            DeflectDown(fromShield: true);
            return;
        }

        // ถ้าชนตัวผู้เล่นเต็มๆ
        if (other.CompareTag(GameConstants.TagPlayer))
        {
            var player = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
            if (player != null && player.IsInvincible)
            {
                player.OnProjectileHit();
                SpawnHitBasketEffect(transform.position);
                DeflectDown(fromShield: true);
                return;
            }

            if (player != null)
            {
                if (showcaseScale != 1f)
                    player.TriggerShowcaseFallAndRespawn(showcaseScale, showcaseFloorWorldY, 1.35f, emitShowcaseAudio);
                else
                    player.TakeDamage(); // โดนตัวเต็มๆ ตายสถานเดียว
            }
            Destroy(gameObject); // ชนปุ๊บหายปั๊บ
            return;
        }

        // ถ้าชนสิ่งกีดขวาง/พื้น/แท่นกิ่งไม้
        if (other.CompareTag("Ground") || other.CompareTag("Platform"))
        {
            DeflectDown(fromShield: false);
            return;
        }
    }

    // หินกระดอนตกลงมา (ชนโล่ หรือ ชนติดแท่นกิ่งไม้)
    private void DeflectDown(bool fromShield)
    {
        if (isDeflected) return;
        isDeflected = true;

        gameObject.tag = "Untagged"; // ปลดแท็กอันตรายออก จะได้ไม่ทำร้ายแม่หมูตอนร่วงตกพื้น
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false; // ปิด Collider กันการชนซ้ำ

        if (fromShield)
        {
            velocity = new Vector2(-velocity.x, -5f * showcaseScale); // สะท้อนกลับไปทางเดิมแล้วร่วงลงพื้น
        }
        else
        {
            // ถ้าชนขอบสิ่งกีดขวาง ให้ยังคงรักษาแรงพุ่งไปข้างหน้า (ไปทางแม่หมู) แล้วแฉลบร่วงลงมา
            velocity = new Vector2(Mathf.Max(3f * showcaseScale, Mathf.Abs(velocity.x) * 0.75f), -3.5f * showcaseScale);
            if (emitShowcaseAudio)
                AudioManager.Instance?.PlayRockDestroy(); // เล่นเสียงหินกระทบ
        }

        hasGravity = true;
    }

    // ตอนถูกลูกธนูของเรายิงโดน (ยิงสกัดได้!)
    public void DestroyByArrow()
    {
        if (destroyed) return;
        destroyed = true;

        // ได้แต้มและเสียงต่างกันไปตามชนิดของที่ปามา
        if (type == WolfProjectileType.Rock)
        {
            SpawnBreakEffect(transform.position);
            if (showcaseScale == 1f)
                ScoreManager.Instance?.AddRockDestroyScore(transform.position);
            if (emitShowcaseAudio)
                AudioManager.Instance?.PlayRockDestroy();
        }
        else
        {
            CartoonFXHelper.SpawnFlashStar(
                transform.position,
                new Color(1f, 0.85f, 0.25f, 1f),
                0.4f * showcaseScale,
                1.4f * showcaseScale,
                parentContainer: showcaseScale != 1f ? transform.parent : null,
                maskInsideBooth: showcaseScale != 1f);
            if (showcaseScale == 1f)
                ScoreManager.Instance?.AddFruitDestroyScore(transform.position);
            if (emitShowcaseAudio)
                AudioManager.Instance?.PlayFruitHit();
        }

        Destroy(gameObject); // ลบทิ้ง
    }

    // สร้างเอฟเฟกต์หินแตก (RockBreak)
    private void SpawnBreakEffect(Vector3 pos)
    {
        GameObject prefab = rockBreakPrefab;
        if (prefab == null)
        {
            if (cachedBreakPrefab == null)
                cachedBreakPrefab = Resources.Load<GameObject>("FX/RockBreak");
            prefab = cachedBreakPrefab;
        }

        if (prefab != null)
        {
            Transform parentContainer = showcaseScale != 1f ? transform.parent : null;
            var fx = Instantiate(prefab, pos, Quaternion.identity, parentContainer);
            fx.transform.localScale = fx.transform.localScale * showcaseScale;
            foreach (var sr in fx.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr != null)
                {
                    sr.sortingOrder = Mathf.Max(sr.sortingOrder, 14);
                    if (showcaseScale != 1f) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                }
            }
            foreach (var p in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                var pMain = p.main;
                pMain.scalingMode = ParticleSystemScalingMode.Hierarchy;
                var psr = p.GetComponent<ParticleSystemRenderer>();
                if (psr != null)
                {
                    psr.sortingOrder = Mathf.Max(psr.sortingOrder, 14);
                    if (showcaseScale != 1f) psr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                }
            }
            var ps = fx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.loop = false;
                Destroy(fx, Mathf.Max(0.8f, main.duration));
            }
            else
            {
                Destroy(fx, 1.5f);
            }
        }
    }

    // สร้างเอฟเฟกต์ประกายไฟตอนปาหินโดนกระเช้า/เกราะ (RockHitBasket)
    private void SpawnHitBasketEffect(Vector3 pos)
    {
        GameObject prefab = rockHitBasketPrefab;
        if (prefab == null)
        {
            if (cachedHitBasketPrefab == null)
                cachedHitBasketPrefab = Resources.Load<GameObject>("FX/RockHitBasket");
            prefab = cachedHitBasketPrefab;
        }

        if (prefab != null)
        {
            Transform parentContainer = showcaseScale != 1f ? transform.parent : null;
            var fx = Instantiate(prefab, pos, Quaternion.identity, parentContainer);
            fx.transform.localScale = fx.transform.localScale * showcaseScale;
            foreach (var sr in fx.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (sr != null)
                {
                    sr.sortingOrder = Mathf.Max(sr.sortingOrder, 14);
                    if (showcaseScale != 1f) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                }
            }
            foreach (var p in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                var pMain = p.main;
                pMain.scalingMode = ParticleSystemScalingMode.Hierarchy;
                var psr = p.GetComponent<ParticleSystemRenderer>();
                if (psr != null)
                {
                    psr.sortingOrder = Mathf.Max(psr.sortingOrder, 14);
                    if (showcaseScale != 1f) psr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                }
            }
            var ps = fx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.loop = false;
                Destroy(fx, Mathf.Max(0.8f, main.duration));
            }
            else
            {
                Destroy(fx, 1.5f);
            }
        }
    }
}


