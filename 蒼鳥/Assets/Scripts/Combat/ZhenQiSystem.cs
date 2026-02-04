using UnityEngine;

/// <summary>
/// 真氣資源系統
/// 戰鬥中消耗的動態資源
/// </summary>
public class ZhenQiSystem : MonoBehaviour
{
    [Header("真氣設定")]
    [Tooltip("真氣上限")]
    [SerializeField] private float maxZhenQi = 100f;
    
    [Tooltip("當前真氣")]
    [SerializeField] private float currentZhenQi;
    
    [Tooltip("每秒恢復量")]
    [SerializeField] private float regenRate = 10f;
    
    [Tooltip("受擊後恢復延遲（秒）")]
    [SerializeField] private float regenDelay = 1f;
    
    [Header("虛弱狀態")]
    [Tooltip("虛弱閾值（低於此值進入虛弱）")]
    [SerializeField] private float exhaustThreshold = 0f;
    
    [Tooltip("虛弱狀態恢復速度倍率")]
    [SerializeField] private float exhaustRegenMultiplier = 0.5f;
    
    // 內部狀態
    private float lastConsumeTime;
    private bool isExhausted;
    
    // 公開屬性
    public float MaxZhenQi => maxZhenQi;
    public float CurrentZhenQi => currentZhenQi;
    public float ZhenQiPercent => currentZhenQi / maxZhenQi;
    public bool IsExhausted => isExhausted;
    public bool CanConsume(float amount) => currentZhenQi >= amount;
    
    // 事件
    public System.Action<float, float> OnZhenQiChanged; // current, max
    public System.Action OnExhausted;
    public System.Action OnRecovered;

    private void Awake()
    {
        currentZhenQi = maxZhenQi;
    }

    private void Update()
    {
        RegenerateZhenQi();
    }

    /// <summary>
    /// 消耗真氣
    /// </summary>
    /// <returns>是否成功消耗</returns>
    public bool Consume(float amount)
    {
        if (amount <= 0) return true;
        
        // 允許透支（但會進入虛弱）
        currentZhenQi -= amount;
        lastConsumeTime = Time.time;
        
        // 檢查虛弱
        if (currentZhenQi <= exhaustThreshold && !isExhausted)
        {
            isExhausted = true;
            OnExhausted?.Invoke();
            Debug.Log("真氣耗盡，進入虛弱狀態！");
        }
        
        currentZhenQi = Mathf.Max(currentZhenQi, -maxZhenQi * 0.5f); // 最多透支 50%
        
        OnZhenQiChanged?.Invoke(currentZhenQi, maxZhenQi);
        return true;
    }

    /// <summary>
    /// 嘗試消耗真氣（不足則失敗）
    /// </summary>
    public bool TryConsume(float amount)
    {
        if (!CanConsume(amount)) return false;
        return Consume(amount);
    }

    /// <summary>
    /// 恢復真氣
    /// </summary>
    public void Recover(float amount)
    {
        if (amount <= 0) return;
        
        currentZhenQi = Mathf.Min(currentZhenQi + amount, maxZhenQi);
        
        // 檢查脫離虛弱
        if (isExhausted && currentZhenQi > exhaustThreshold + 10f)
        {
            isExhausted = false;
            OnRecovered?.Invoke();
            Debug.Log("脫離虛弱狀態！");
        }
        
        OnZhenQiChanged?.Invoke(currentZhenQi, maxZhenQi);
    }

    /// <summary>
    /// 自動恢復
    /// </summary>
    private void RegenerateZhenQi()
    {
        // 延遲恢復
        if (Time.time - lastConsumeTime < regenDelay) return;
        
        // 已滿則不恢復
        if (currentZhenQi >= maxZhenQi) return;
        
        // 虛弱狀態恢復較慢
        float rate = isExhausted ? regenRate * exhaustRegenMultiplier : regenRate;
        
        Recover(rate * Time.deltaTime);
    }

    /// <summary>
    /// 設定真氣上限（受心法影響）
    /// </summary>
    public void SetMaxZhenQi(float newMax, bool fillToMax = false)
    {
        maxZhenQi = newMax;
        if (fillToMax)
        {
            currentZhenQi = maxZhenQi;
        }
        else
        {
            currentZhenQi = Mathf.Min(currentZhenQi, maxZhenQi);
        }
        OnZhenQiChanged?.Invoke(currentZhenQi, maxZhenQi);
    }

    /// <summary>
    /// 設定恢復速度倍率（受心法影響）
    /// </summary>
    public void SetRegenMultiplier(float multiplier)
    {
        regenRate = 10f * multiplier;
    }

    private void OnGUI()
    {
        // 顯示真氣條
        GUILayout.BeginArea(new Rect(10, 80, 200, 60));
        GUILayout.BeginVertical("box");
        
        string status = isExhausted ? " [虛弱]" : "";
        GUILayout.Label($"真氣: {currentZhenQi:F0} / {maxZhenQi:F0}{status}");
        
        // 簡易血條
        float percent = Mathf.Clamp01(currentZhenQi / maxZhenQi);
        GUILayout.HorizontalSlider(percent, 0, 1);
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
}
