using UnityEngine;

/// <summary>
/// 角色屬性元件
/// 掛載在角色上管理屬性狀態
/// </summary>
public class CharacterStatsComponent : MonoBehaviour
{
    [Header("角色屬性")]
    [SerializeField] private CharacterStats stats = new CharacterStats();

    // 當前狀態
    private int currentHealth;
    private float currentStagger;
    private float staggerRecoveryTimer;
    private bool isLaunched; // 是否正在被擊飛中

    // 公開屬性
    public CharacterStats Stats => stats;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => stats.maxHealth;
    public float CurrentStagger => currentStagger;
    public float StaggerThreshold => stats.staggerThreshold;
    public float StaggerPercent => currentStagger / stats.staggerThreshold;
    public bool IsAlive => currentHealth > 0;
    public bool IsLaunched => isLaunched;

    // 事件
    public System.Action<float> OnStaggerChanged;      // 失衡值變化
    public System.Action OnStaggerTriggered;           // 觸發擊飛
    public System.Action<Vector2, float> OnLaunched;   // 被擊飛（方向, 距離）
    public System.Action OnLanded;                     // 落地

    private void Awake()
    {
        currentHealth = stats.maxHealth;
        currentStagger = 0f;
    }

    private void Update()
    {
        UpdateStaggerRecovery();
    }

    /// <summary>
    /// 更新失衡值恢復
    /// </summary>
    private void UpdateStaggerRecovery()
    {
        if (currentStagger <= 0 || isLaunched) return;

        // 等待恢復延遲
        if (staggerRecoveryTimer > 0)
        {
            staggerRecoveryTimer -= Time.deltaTime;
            return;
        }

        // 恢復失衡值
        currentStagger -= stats.staggerRecoveryRate * Time.deltaTime;
        currentStagger = Mathf.Max(0, currentStagger);
        OnStaggerChanged?.Invoke(currentStagger);
    }

    /// <summary>
    /// 受到失衡力
    /// </summary>
    /// <param name="staggerPower">失衡力</param>
    /// <param name="launchPower">擊飛力</param>
    /// <param name="direction">攻擊方向</param>
    /// <param name="forceLaunch">是否強制擊飛</param>
    /// <returns>是否觸發擊飛</returns>
    public bool ApplyStagger(float staggerPower, float launchPower, Vector2 direction, bool forceLaunch = false)
    {
        if (isLaunched) return false;

        // 計算實際失衡力（扣除韌性）
        float actualStagger = staggerPower * (1f - stats.tenacityValue);
        
        // 累積失衡值
        currentStagger += actualStagger;
        staggerRecoveryTimer = stats.staggerRecoveryDelay;
        
        OnStaggerChanged?.Invoke(currentStagger);

        // 判斷是否觸發擊飛
        if (forceLaunch || currentStagger >= stats.staggerThreshold)
        {
            TriggerLaunch(launchPower, direction);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 觸發擊飛
    /// </summary>
    private void TriggerLaunch(float launchPower, Vector2 direction)
    {
        // 計算實際擊飛距離（扣除馬步值）
        float actualDistance = launchPower * (1f - stats.stanceValue);
        
        // 重置失衡值
        currentStagger = 0f;
        isLaunched = true;
        
        OnStaggerTriggered?.Invoke();
        OnLaunched?.Invoke(direction.normalized, actualDistance);
        
        Debug.Log($"{gameObject.name} 被擊飛！方向: {direction}, 距離: {actualDistance:F2}");
    }

    /// <summary>
    /// 落地（擊飛結束）
    /// </summary>
    public void Land()
    {
        isLaunched = false;
        OnLanded?.Invoke();
    }

    /// <summary>
    /// 受到傷害（與失衡分開）
    /// </summary>
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
    }

    /// <summary>
    /// 重置狀態
    /// </summary>
    public void ResetStats()
    {
        currentHealth = stats.maxHealth;
        currentStagger = 0f;
        isLaunched = false;
    }
}
