using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家攻擊系統
/// 處理左鍵攻擊輸入和攻擊狀態
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    [Header("攻擊設定")]
    [Tooltip("當前攻擊資料（暫用預設，未來由武功決定）")]
    [SerializeField] private AttackData currentAttack;
    
    [Header("狀態顯示")]
    [SerializeField] private AttackState state = AttackState.Ready;
    [SerializeField] private float stateTimer = 0f;
    
    [Header("除錯")]
    [SerializeField] private bool showAttackGizmo = true;
    [SerializeField] private Color gizmoColor = new Color(1f, 0.3f, 0.3f, 0.5f);
    
    // 元件參考
    private Player3DAiming aiming;
    private Player3DJump jump;
    private ZhenQiSystem zhenQi;
    
    // 攻擊狀態
    private bool isAttacking = false;
    private bool hitDetected = false;
    
    // 公開屬性
    public bool IsAttacking => state != AttackState.Ready;
    public AttackState State => state;
    
    // 事件
    public System.Action<AttackData> OnAttackStart;
    public System.Action<AttackData> OnAttackHit;
    public System.Action OnAttackEnd;

    private void Awake()
    {
        aiming = GetComponent<Player3DAiming>();
        jump = GetComponent<Player3DJump>();
        zhenQi = GetComponent<ZhenQiSystem>();
        
        // 如果沒有設定攻擊資料，使用預設
        if (currentAttack == null)
        {
            currentAttack = AttackData.DefaultFist;
        }
    }

    private void Update()
    {
        HandleInput();
        UpdateAttackState();
    }

    /// <summary>
    /// 處理攻擊輸入
    /// </summary>
    private void HandleInput()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;
        
        // 左鍵攻擊
        if (mouse.leftButton.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    /// <summary>
    /// 嘗試發動攻擊
    /// </summary>
    public void TryAttack()
    {
        // 正在攻擊中無法再次攻擊
        if (state != AttackState.Ready) return;
        
        // 檢查真氣
        if (zhenQi != null && !zhenQi.CanConsume(currentAttack.zhenQiCost))
        {
            Debug.Log("真氣不足，無法攻擊！");
            return;
        }
        
        // 消耗真氣
        zhenQi?.Consume(currentAttack.zhenQiCost);
        
        // 開始攻擊
        StartAttack();
    }

    /// <summary>
    /// 開始攻擊
    /// </summary>
    private void StartAttack()
    {
        state = AttackState.Windup;
        stateTimer = 0f;
        hitDetected = false;
        isAttacking = true;
        
        // 攻擊時轉向滑鼠方向
        if (aiming != null)
        {
            Vector3 aimDir = aiming.AimDirection;
            if (aimDir.magnitude > 0.1f)
            {
                transform.rotation = Quaternion.LookRotation(aimDir, Vector3.up);
            }
        }
        
        OnAttackStart?.Invoke(currentAttack);
        Debug.Log($"攻擊開始！前搖 {currentAttack.windupTime}s");
    }

    /// <summary>
    /// 更新攻擊狀態機
    /// </summary>
    private void UpdateAttackState()
    {
        if (state == AttackState.Ready) return;
        
        stateTimer += Time.deltaTime;
        
        switch (state)
        {
            case AttackState.Windup:
                if (stateTimer >= currentAttack.windupTime)
                {
                    state = AttackState.Active;
                    stateTimer = 0f;
                    Debug.Log("攻擊判定開始！");
                }
                break;
                
            case AttackState.Active:
                // 執行攻擊判定
                if (!hitDetected)
                {
                    PerformHitDetection();
                }
                
                if (stateTimer >= currentAttack.activeTime)
                {
                    state = AttackState.Recovery;
                    stateTimer = 0f;
                    Debug.Log("攻擊後搖...");
                }
                break;
                
            case AttackState.Recovery:
                if (stateTimer >= currentAttack.recoveryTime)
                {
                    EndAttack();
                }
                break;
        }
    }

    /// <summary>
    /// 執行攻擊判定
    /// </summary>
    private void PerformHitDetection()
    {
        // 取得攻擊方向和位置
        Vector3 attackOrigin = transform.position + Vector3.up; // 從腰部發出
        Vector3 attackDir = transform.forward;
        
        // 扇形範圍內檢測
        Collider[] hits = Physics.OverlapSphere(attackOrigin, currentAttack.range);
        
        foreach (var hit in hits)
        {
            // 跳過自己
            if (hit.transform == transform) continue;
            if (hit.transform.IsChildOf(transform)) continue;
            
            // 檢查角度
            Vector3 toTarget = (hit.transform.position - attackOrigin).normalized;
            toTarget.y = 0;
            float angle = Vector3.Angle(attackDir, toTarget);
            
            if (angle <= currentAttack.angle * 0.5f)
            {
                // 檢查維度（如果目標有維度系統）
                // TODO: 實作維度檢查
                
                // 命中！
                OnHit(hit.gameObject);
                hitDetected = true;
            }
        }
    }

    /// <summary>
    /// 命中處理
    /// </summary>
    private void OnHit(GameObject target)
    {
        Debug.Log($"命中目標：{target.name}！造成 {currentAttack.damage} 傷害");
        
        // 嘗試對目標造成傷害
        var damageable = target.GetComponent<IDamageable>();
        if (damageable != null)
        {
            DamageInfo info = new DamageInfo
            {
                damage = currentAttack.damage,
                knockback = currentAttack.knockback,
                guardBreak = currentAttack.guardBreak,
                attacker = gameObject,
                direction = transform.forward
            };
            damageable.TakeDamage(info);
        }
        
        OnAttackHit?.Invoke(currentAttack);
    }

    /// <summary>
    /// 結束攻擊
    /// </summary>
    private void EndAttack()
    {
        state = AttackState.Ready;
        stateTimer = 0f;
        isAttacking = false;
        
        OnAttackEnd?.Invoke();
        Debug.Log("攻擊結束，可再次攻擊");
    }

    /// <summary>
    /// 設定當前攻擊資料（武功切換時使用）
    /// </summary>
    public void SetAttackData(AttackData data)
    {
        currentAttack = data ?? AttackData.DefaultFist;
    }

    private void OnDrawGizmos()
    {
        if (!showAttackGizmo) return;
        if (!Application.isPlaying) return;
        if (currentAttack == null) return;
        
        // 只在攻擊 Active 狀態顯示判定範圍
        if (state == AttackState.Active)
        {
            DrawAttackArc(new Color(1f, 0f, 0f, 0.5f));
        }
        else if (state == AttackState.Ready)
        {
            // 待機時顯示淡色範圍
            DrawAttackArc(new Color(1f, 1f, 0f, 0.2f));
        }
    }

    private void DrawAttackArc(Color color)
    {
        Gizmos.color = color;
        
        Vector3 origin = transform.position + Vector3.up;
        Vector3 forward = transform.forward;
        float range = currentAttack.range;
        float halfAngle = currentAttack.angle * 0.5f;
        
        // 畫出扇形
        int segments = 20;
        Vector3 prevPoint = origin;
        
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float currentAngle = Mathf.Lerp(-halfAngle, halfAngle, t);
            Vector3 dir = Quaternion.Euler(0, currentAngle, 0) * forward;
            Vector3 point = origin + dir * range;
            
            if (i > 0)
            {
                Gizmos.DrawLine(prevPoint, point);
            }
            Gizmos.DrawLine(origin, point);
            prevPoint = point;
        }
        
        // 畫出圓弧
        Gizmos.DrawWireSphere(origin, range * 0.1f);
    }
}

/// <summary>
/// 攻擊狀態
/// </summary>
public enum AttackState
{
    /// <summary>可攻擊</summary>
    Ready,
    /// <summary>前搖</summary>
    Windup,
    /// <summary>判定中</summary>
    Active,
    /// <summary>後搖</summary>
    Recovery
}

/// <summary>
/// 傷害資訊
/// </summary>
[System.Serializable]
public struct DamageInfo
{
    public float damage;
    public float knockback;
    public float guardBreak;
    public GameObject attacker;
    public Vector3 direction;
}

/// <summary>
/// 可受傷介面
/// </summary>
public interface IDamageable
{
    void TakeDamage(DamageInfo info);
}
