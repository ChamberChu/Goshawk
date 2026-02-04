using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家戰鬥系統
/// 處理攻擊輸入、觸發攻擊、管理攻擊狀態
/// 整合武功套路系統
/// </summary>
public class PlayerCombat : MonoBehaviour
{
    [Header("預設攻擊設定（無武功時使用）")]
    [Tooltip("基礎攻擊距離")]
    [SerializeField] private float defaultAttackRange = 1.5f;
    
    [Tooltip("基礎攻擊傷害")]
    [SerializeField] private int defaultAttackDamage = 10;
    
    [Tooltip("基礎攻擊冷卻")]
    [SerializeField] private float defaultAttackCooldown = 0.3f;
    
    [Tooltip("基礎判定半徑")]
    [SerializeField] private float defaultHitboxRadius = 0.5f;
    
    [Header("判定設定")]
    [Tooltip("可被攻擊的圖層")]
    [SerializeField] private LayerMask enemyLayer;
    
    [Header("除錯")]
    [Tooltip("顯示攻擊判定區")]
    [SerializeField] private bool showHitbox = true;
    
    [Tooltip("判定區顯示時間")]
    [SerializeField] private float hitboxDisplayTime = 0.2f;

    // 元件參考
    private PlayerAiming playerAiming;
    private MartialStyleManager styleManager;
    
    // 狀態
    private float lastAttackTime;
    private float lastSpecialAttackTime;
    private bool isAttacking;
    
    // 連段狀態
    private int currentComboIndex;
    private float comboWindowTimer;
    
    // 除錯用
    private Vector2 lastHitboxPosition;
    private float lastHitboxRadius;
    private float hitboxDisplayTimer;

    // 事件
    public System.Action<Vector2, float, int> OnAttack; // 方向, 距離, 連段索引
    public System.Action<Collider2D[]> OnHit;
    public System.Action OnComboReset;

    private void Awake()
    {
        playerAiming = GetComponent<PlayerAiming>();
        styleManager = GetComponent<MartialStyleManager>();
        
        if (playerAiming == null)
        {
            Debug.LogError("PlayerCombat: 需要 PlayerAiming 元件！");
        }
    }

    private void Update()
    {
        HandleAttackInput();
        UpdateComboWindow();
        UpdateHitboxDisplay();
    }

    /// <summary>
    /// 處理攻擊輸入
    /// </summary>
    private void HandleAttackInput()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;
        
        // 檢查是否正在切換武功
        if (styleManager != null && styleManager.IsSwitching)
        {
            return;
        }
        
        // 左鍵普通攻擊
        if (mouse.leftButton.wasPressedThisFrame)
        {
            TryNormalAttack();
        }
        
        // 右鍵特殊攻擊
        if (mouse.rightButton.wasPressedThisFrame)
        {
            TrySpecialAttack();
        }
    }

    /// <summary>
    /// 嘗試普通攻擊
    /// </summary>
    private void TryNormalAttack()
    {
        MartialStyleSO currentStyle = styleManager?.CurrentStyle;
        
        // 計算冷卻時間
        float cooldown = currentStyle != null ? currentStyle.GetActualCooldown() : defaultAttackCooldown;
        
        // 檢查冷卻
        if (Time.time - lastAttackTime < cooldown)
        {
            return;
        }
        
        // 計算攻擊參數
        float range, hitboxSize;
        int damage;
        float staggerPower, launchPower;
        bool forceLaunch;
        
        if (currentStyle != null)
        {
            range = currentStyle.GetActualRange(currentComboIndex);
            damage = currentStyle.GetActualDamage(currentComboIndex);
            hitboxSize = currentStyle.GetActualHitboxSize();
            staggerPower = currentStyle.GetActualStaggerPower(currentComboIndex);
            launchPower = currentStyle.launchPower;
            forceLaunch = currentStyle.forceLaunch;
        }
        else
        {
            range = defaultAttackRange;
            damage = defaultAttackDamage;
            hitboxSize = defaultHitboxRadius;
            staggerPower = 10f;
            launchPower = 2f;
            forceLaunch = false;
        }
        
        // 執行攻擊
        PerformAttack(range, damage, hitboxSize, staggerPower, launchPower, forceLaunch, currentComboIndex);
        lastAttackTime = Time.time;
        
        // 更新連段
        AdvanceCombo();
    }

    /// <summary>
    /// 嘗試特殊攻擊
    /// </summary>
    private void TrySpecialAttack()
    {
        MartialStyleSO currentStyle = styleManager?.CurrentStyle;
        
        // 計算特殊攻擊冷卻
        float cooldown = currentStyle != null ? currentStyle.specialCooldown : defaultAttackCooldown * 3;
        
        if (Time.time - lastSpecialAttackTime < cooldown)
        {
            return;
        }
        
        // 計算特殊攻擊參數
        float range, hitboxSize;
        int damage;
        float staggerPower, launchPower;
        bool forceLaunch;
        
        if (currentStyle != null)
        {
            range = currentStyle.GetActualRange() * currentStyle.specialRangeMultiplier;
            damage = Mathf.RoundToInt(currentStyle.GetActualDamage() * currentStyle.specialDamageMultiplier);
            hitboxSize = currentStyle.GetActualHitboxSize() * 1.2f;
            staggerPower = currentStyle.GetSpecialStaggerPower();
            launchPower = currentStyle.launchPower * 1.5f; // 特殊攻擊擊飛更遠
            forceLaunch = currentStyle.specialForceLaunch;
        }
        else
        {
            range = defaultAttackRange * 1.5f;
            damage = defaultAttackDamage * 2;
            hitboxSize = defaultHitboxRadius * 1.2f;
            staggerPower = 30f;
            launchPower = 3f;
            forceLaunch = false;
        }
        
        // 執行特殊攻擊
        PerformAttack(range, damage, hitboxSize, staggerPower, launchPower, forceLaunch, -1); // -1 表示特殊攻擊
        lastSpecialAttackTime = Time.time;
        
        // 特殊攻擊會重置連段
        ResetCombo();
    }

    /// <summary>
    /// 執行攻擊
    /// </summary>
    private void PerformAttack(float range, int damage, float hitboxSize, float staggerPower, float launchPower, bool forceLaunch, int comboIndex)
    {
        if (playerAiming == null) return;
        
        isAttacking = true;
        
        Vector2 attackDirection = playerAiming.AimDirection;
        Vector2 attackPosition = (Vector2)transform.position + attackDirection * range;
        
        // 儲存除錯資訊
        lastHitboxPosition = attackPosition;
        lastHitboxRadius = hitboxSize;
        hitboxDisplayTimer = hitboxDisplayTime;
        
        // 取得攻擊維度
        MartialStyleSO currentStyle = styleManager?.CurrentStyle;
        AttackDimension attackDimension = AttackDimension.GroundAndLowAir; // 預設
        
        if (currentStyle != null)
        {
            if (comboIndex >= 0)
            {
                attackDimension = currentStyle.GetAttackDimension(comboIndex);
            }
            else
            {
                // 特殊攻擊
                attackDimension = currentStyle.specialAttackDimension;
            }
        }
        
        // 根據武器類型使用不同的判定形狀
        Collider2D[] hits = PerformHitDetection(attackPosition, attackDirection, hitboxSize);
        
        // 處理命中（加入維度檢查）
        int actualHits = 0;
        foreach (var hit in hits)
        {
            // 檢查維度
            CombatLayerTracker targetLayerTracker = hit.GetComponent<CombatLayerTracker>();
            if (targetLayerTracker != null)
            {
                CombatLayer targetLayer = targetLayerTracker.CurrentLayer;
                
                // 如果維度不匹配，跳過這個目標
                if (!CombatDimensionHelper.CanHit(attackDimension, targetLayer))
                {
                    Debug.Log($"維度不匹配！攻擊維度: {CombatDimensionHelper.GetDimensionDescription(attackDimension)}, 目標維度: {CombatDimensionHelper.GetLayerName(targetLayer)}");
                    continue;
                }
            }
            
            // 優先嘗試使用 TestDummy 的 TakeHit（包含失衡力）
            TestDummy dummy = hit.GetComponent<TestDummy>();
            if (dummy != null)
            {
                dummy.TakeHit(damage, staggerPower, launchPower, attackDirection, forceLaunch);
                actualHits++;
            }
            else
            {
                // 退回使用基本的 IDamageable
                IDamageable damageable = hit.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(damage, attackDirection);
                    actualHits++;
                }
            }
        }
        
        // 觸發事件
        OnAttack?.Invoke(attackDirection, range, comboIndex);
        if (actualHits > 0)
        {
            OnHit?.Invoke(hits);
        }
        
        isAttacking = false;
    }

    /// <summary>
    /// 執行判定偵測
    /// </summary>
    private Collider2D[] PerformHitDetection(Vector2 position, Vector2 direction, float size)
    {
        MartialStyleSO currentStyle = styleManager?.CurrentStyle;
        HitboxShape shape = HitboxShape.Circle;
        
        if (currentStyle?.weaponType != null)
        {
            shape = currentStyle.weaponType.hitboxShape;
        }
        
        switch (shape)
        {
            case HitboxShape.Circle:
                return Physics2D.OverlapCircleAll(position, size, enemyLayer);
                
            case HitboxShape.Arc:
                // 扇形判定：使用圓形 + 角度過濾
                return PerformArcDetection(position, direction, size, currentStyle?.weaponType?.arcAngle ?? 90f);
                
            case HitboxShape.Rectangle:
                // 矩形判定
                float length = currentStyle?.weaponType?.rectangleLength ?? 1f;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Vector2 boxCenter = (Vector2)transform.position + direction * (length / 2f);
                return Physics2D.OverlapBoxAll(boxCenter, new Vector2(length, size * 2), angle, enemyLayer);
                
            default:
                return Physics2D.OverlapCircleAll(position, size, enemyLayer);
        }
    }

    /// <summary>
    /// 扇形判定
    /// </summary>
    private Collider2D[] PerformArcDetection(Vector2 center, Vector2 direction, float radius, float arcAngle)
    {
        // 先用圓形取得所有可能的目標
        Collider2D[] allHits = Physics2D.OverlapCircleAll((Vector2)transform.position, radius * 2, enemyLayer);
        
        // 過濾出在扇形範圍內的
        var validHits = new System.Collections.Generic.List<Collider2D>();
        float halfAngle = arcAngle / 2f;
        
        foreach (var hit in allHits)
        {
            Vector2 toTarget = (Vector2)hit.transform.position - (Vector2)transform.position;
            float angle = Vector2.Angle(direction, toTarget);
            
            if (angle <= halfAngle && toTarget.magnitude <= radius * 2)
            {
                validHits.Add(hit);
            }
        }
        
        return validHits.ToArray();
    }

    /// <summary>
    /// 推進連段
    /// </summary>
    private void AdvanceCombo()
    {
        MartialStyleSO currentStyle = styleManager?.CurrentStyle;
        int maxCombo = currentStyle?.maxComboCount ?? 1;
        
        currentComboIndex++;
        if (currentComboIndex >= maxCombo)
        {
            currentComboIndex = 0;
        }
        
        // 重置連段窗口計時器
        comboWindowTimer = currentStyle?.comboWindowTime ?? 0.5f;
    }

    /// <summary>
    /// 更新連段窗口
    /// </summary>
    private void UpdateComboWindow()
    {
        if (currentComboIndex == 0) return;
        
        comboWindowTimer -= Time.deltaTime;
        if (comboWindowTimer <= 0)
        {
            ResetCombo();
        }
    }

    /// <summary>
    /// 重置連段
    /// </summary>
    private void ResetCombo()
    {
        if (currentComboIndex != 0)
        {
            currentComboIndex = 0;
            OnComboReset?.Invoke();
        }
    }

    /// <summary>
    /// 更新判定區顯示
    /// </summary>
    private void UpdateHitboxDisplay()
    {
        if (hitboxDisplayTimer > 0)
        {
            hitboxDisplayTimer -= Time.deltaTime;
        }
    }

    private void OnDrawGizmos()
    {
        if (!showHitbox) return;
        
        // 顯示攻擊判定
        if (hitboxDisplayTimer > 0)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
            Gizmos.DrawSphere(lastHitboxPosition, lastHitboxRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(lastHitboxPosition, lastHitboxRadius);
        }
        
        // 顯示攻擊範圍預覽
        if (Application.isPlaying && playerAiming != null)
        {
            MartialStyleSO currentStyle = styleManager?.CurrentStyle;
            float range = currentStyle != null ? currentStyle.GetActualRange() : defaultAttackRange;
            float hitboxSize = currentStyle != null ? currentStyle.GetActualHitboxSize() : defaultHitboxRadius;
            
            Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
            Vector2 previewPos = (Vector2)transform.position + playerAiming.AimDirection * range;
            Gizmos.DrawWireSphere(previewPos, hitboxSize);
        }
    }
}
