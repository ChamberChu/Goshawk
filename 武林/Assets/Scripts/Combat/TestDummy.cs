using UnityEngine;

/// <summary>
/// 測試用假人
/// 用來測試攻擊系統、擊飛系統
/// </summary>
[RequireComponent(typeof(CharacterStatsComponent))]
[RequireComponent(typeof(LaunchController))]
public class TestDummy : MonoBehaviour, IDamageable
{
    [Header("視覺回饋")]
    [Tooltip("受傷時閃爍的顏色")]
    [SerializeField] private Color hitColor = Color.red;
    
    [Tooltip("閃爍持續時間")]
    [SerializeField] private float hitFlashDuration = 0.1f;

    // IDamageable 實作
    public int CurrentHealth => statsComponent?.CurrentHealth ?? 0;
    public int MaxHealth => statsComponent?.MaxHealth ?? 100;
    public bool IsAlive => statsComponent?.IsAlive ?? false;
    
    public event System.Action OnDeath;
    public event System.Action<int> OnDamaged;

    // 內部變數
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private CharacterStatsComponent statsComponent;
    private LaunchController launchController;
    private float hitFlashTimer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        statsComponent = GetComponent<CharacterStatsComponent>();
        launchController = GetComponent<LaunchController>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Update()
    {
        // 處理受傷閃爍
        if (hitFlashTimer > 0)
        {
            hitFlashTimer -= Time.deltaTime;
            if (hitFlashTimer <= 0 && spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }

    /// <summary>
    /// 受到傷害（IDamageable 介面）
    /// </summary>
    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (!IsAlive) return;
        
        // 扣血
        statsComponent.TakeDamage(damage);
        
        Debug.Log($"{gameObject.name} 受到 {damage} 點傷害！剩餘血量: {CurrentHealth}/{MaxHealth}");
        
        // 視覺回饋 - 閃爍
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hitColor;
            hitFlashTimer = hitFlashDuration;
        }
        
        // 觸發事件
        OnDamaged?.Invoke(damage);
        
        // 死亡判定
        if (!IsAlive)
        {
            Die();
        }
    }

    /// <summary>
    /// 受到攻擊（包含失衡力和擊飛力）
    /// </summary>
    public void TakeHit(int damage, float staggerPower, float launchPower, Vector2 direction, bool forceLaunch = false)
    {
        if (!IsAlive) return;
        
        // 扣血
        TakeDamage(damage, direction);
        
        // 應用失衡
        if (statsComponent != null)
        {
            statsComponent.ApplyStagger(staggerPower, launchPower, direction, forceLaunch);
        }
    }

    /// <summary>
    /// 死亡處理
    /// </summary>
    private void Die()
    {
        Debug.Log($"{gameObject.name} 被擊敗了！");
        
        // 觸發死亡事件
        OnDeath?.Invoke();
        
        // 銷毀物件（可以改成播放死亡動畫等）
        Destroy(gameObject, 0.5f);
        
        // 禁用碰撞
        var collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }
    }

    /// <summary>
    /// 重置假人（用於測試）
    /// </summary>
    [ContextMenu("重置假人")]
    public void ResetDummy()
    {
        statsComponent?.ResetStats();
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        
        // 強制落地
        launchController?.ForceLand();
    }
}
