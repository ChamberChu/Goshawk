using UnityEngine;
using System.Collections;

/// <summary>
/// 打擊感管理器
/// 處理頓幀、畫面震動等打擊回饋效果
/// </summary>
public class HitFeedbackManager : MonoBehaviour
{
    public static HitFeedbackManager Instance { get; private set; }

    [Header("頓幀設定（Hit Stop）")]
    [Tooltip("是否啟用頓幀")]
    [SerializeField] private bool enableHitStop = true;
    
    [Tooltip("頓幀持續時間（秒）")]
    [SerializeField] private float hitStopDuration = 0.05f;
    
    [Tooltip("頓幀時的時間縮放")]
    [SerializeField] private float hitStopTimeScale = 0.1f;

    [Header("畫面震動設定")]
    [Tooltip("是否啟用畫面震動")]
    [SerializeField] private bool enableScreenShake = true;
    
    [Tooltip("震動強度")]
    [SerializeField] private float shakeIntensity = 0.1f;
    
    [Tooltip("震動持續時間")]
    [SerializeField] private float shakeDuration = 0.1f;
    
    [Tooltip("震動頻率")]
    [SerializeField] private float shakeFrequency = 25f;

    [Header("攝影機參考")]
    [SerializeField] private Camera mainCamera;

    // 內部狀態
    private bool isHitStopping;
    private Vector3 originalCameraPosition;
    private Coroutine shakeCoroutine;
    private Coroutine hitStopCoroutine;

    private void Awake()
    {
        // 單例模式
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    /// <summary>
    /// 觸發命中回饋效果
    /// </summary>
    /// <param name="intensity">效果強度（0-1）</param>
    public void TriggerHitFeedback(float intensity = 1f)
    {
        if (enableHitStop)
        {
            TriggerHitStop(hitStopDuration * intensity);
        }
        
        if (enableScreenShake)
        {
            TriggerScreenShake(shakeIntensity * intensity, shakeDuration * intensity);
        }
    }

    /// <summary>
    /// 觸發輕微命中回饋（普通攻擊）
    /// </summary>
    public void TriggerLightHit()
    {
        TriggerHitFeedback(0.5f);
    }

    /// <summary>
    /// 觸發中等命中回饋（連段攻擊）
    /// </summary>
    public void TriggerMediumHit()
    {
        TriggerHitFeedback(0.75f);
    }

    /// <summary>
    /// 觸發重擊回饋（特殊攻擊、終結技）
    /// </summary>
    public void TriggerHeavyHit()
    {
        TriggerHitFeedback(1f);
    }

    #region 頓幀系統

    /// <summary>
    /// 觸發頓幀效果
    /// </summary>
    public void TriggerHitStop(float duration)
    {
        if (isHitStopping) return;
        
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
        }
        
        hitStopCoroutine = StartCoroutine(HitStopCoroutine(duration));
    }

    private IEnumerator HitStopCoroutine(float duration)
    {
        isHitStopping = true;
        
        // 降低時間縮放
        float originalTimeScale = Time.timeScale;
        Time.timeScale = hitStopTimeScale;
        
        // 使用 unscaled time 等待
        yield return new WaitForSecondsRealtime(duration);
        
        // 恢復時間縮放
        Time.timeScale = originalTimeScale;
        isHitStopping = false;
    }

    #endregion

    #region 畫面震動系統

    /// <summary>
    /// 觸發畫面震動
    /// </summary>
    public void TriggerScreenShake(float intensity, float duration)
    {
        if (mainCamera == null) return;
        
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            // 恢復攝影機位置
            if (mainCamera.transform.parent != null)
            {
                mainCamera.transform.localPosition = Vector3.zero;
            }
        }
        
        shakeCoroutine = StartCoroutine(ScreenShakeCoroutine(intensity, duration));
    }

    private IEnumerator ScreenShakeCoroutine(float intensity, float duration)
    {
        float elapsed = 0f;
        Transform camTransform = mainCamera.transform;
        
        // 儲存原始位置（相對於父物件）
        Vector3 originalLocalPos = camTransform.localPosition;
        
        while (elapsed < duration)
        {
            // 計算衰減
            float dampingFactor = 1f - (elapsed / duration);
            
            // 使用 Perlin Noise 產生平滑的震動
            float x = (Mathf.PerlinNoise(Time.unscaledTime * shakeFrequency, 0) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(0, Time.unscaledTime * shakeFrequency) - 0.5f) * 2f;
            
            Vector3 shakeOffset = new Vector3(x, y, 0) * intensity * dampingFactor;
            camTransform.localPosition = originalLocalPos + shakeOffset;
            
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        
        // 恢復原始位置
        camTransform.localPosition = originalLocalPos;
    }

    #endregion

    /// <summary>
    /// 停止所有效果
    /// </summary>
    public void StopAllEffects()
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
            Time.timeScale = 1f;
            isHitStopping = false;
        }
        
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            if (mainCamera != null)
            {
                mainCamera.transform.localPosition = Vector3.zero;
            }
        }
    }

    private void OnDestroy()
    {
        // 確保時間縮放恢復正常
        Time.timeScale = 1f;
        
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
