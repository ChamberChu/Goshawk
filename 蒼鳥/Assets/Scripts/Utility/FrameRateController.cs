using UnityEngine;

/// <summary>
/// 幀率控制器
/// 用於測試和未來玩家自訂
/// </summary>
public class FrameRateController : MonoBehaviour
{
    [Header("幀率設定")]
    [Tooltip("目標幀率（-1 = 不限制）")]
    [SerializeField] private int targetFrameRate = -1;
    
    [Tooltip("關閉垂直同步")]
    [SerializeField] private bool disableVSync = true;
    
    [Header("顯示")]
    [SerializeField] private bool showFPS = true;
    
    // FPS 計算
    private float deltaTime = 0f;
    private float fps = 0f;

    private void Awake()
    {
        ApplySettings();
    }

    private void ApplySettings()
    {
        // 關閉垂直同步
        if (disableVSync)
        {
            QualitySettings.vSyncCount = 0;
        }
        
        // 設定目標幀率
        Application.targetFrameRate = targetFrameRate;
        
        Debug.Log($"幀率設定：VSync={!disableVSync}, 目標={targetFrameRate}");
    }

    private void Update()
    {
        // 計算 FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        fps = 1.0f / deltaTime;
    }

    private void OnValidate()
    {
        // 在 Inspector 修改時即時套用
        if (Application.isPlaying)
        {
            ApplySettings();
        }
    }

    private void OnGUI()
    {
        if (!showFPS) return;
        
        // 顯示 FPS
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        
        // 根據 FPS 變色
        if (fps >= 60)
            style.normal.textColor = Color.green;
        else if (fps >= 30)
            style.normal.textColor = Color.yellow;
        else
            style.normal.textColor = Color.red;
        
        Rect rect = new Rect(10, Screen.height - 30, 150, 25);
        GUI.Label(rect, $"FPS: {fps:F1}", style);
    }

    /// <summary>
    /// 設定目標幀率
    /// </summary>
    public void SetTargetFrameRate(int fps)
    {
        targetFrameRate = fps;
        Application.targetFrameRate = fps;
    }

    /// <summary>
    /// 切換 VSync
    /// </summary>
    public void SetVSync(bool enabled)
    {
        disableVSync = !enabled;
        QualitySettings.vSyncCount = enabled ? 1 : 0;
    }
}
