using UnityEngine;

/// <summary>
/// 擊飛控制器
/// 處理角色被擊飛時的物理效果和狀態
/// </summary>
public class LaunchController : MonoBehaviour
{
    [Header("擊飛設定")]
    [Tooltip("擊飛速度曲線（開始快，結束慢）")]
    [SerializeField] private AnimationCurve launchCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    
    [Tooltip("擊飛時的高度（視覺效果）")]
    [SerializeField] private float launchHeight = 0.5f;
    
    [Tooltip("擊飛最短時間")]
    [SerializeField] private float minLaunchDuration = 0.3f;
    
    [Tooltip("擊飛距離與時間的比例（距離越遠飛越久）")]
    [SerializeField] private float durationPerDistance = 0.1f;

    [Header("視覺效果")]
    [Tooltip("精靈子物件（用於高度效果）")]
    [SerializeField] private Transform spriteChild;
    
    [Tooltip("擊飛時旋轉")]
    [SerializeField] private bool rotateOnLaunch = true;
    
    [Tooltip("旋轉速度")]
    [SerializeField] private float rotateSpeed = 720f;

    // 狀態
    private bool isLaunching;
    private Vector2 launchDirection;
    private float launchDistance;
    private float launchDuration;
    private float launchTimer;
    private Vector2 launchStartPosition;
    private Vector2 launchEndPosition;

    // 元件參考
    private Rigidbody2D rb;
    private CharacterStatsComponent statsComponent;

    // 事件
    public System.Action OnLaunchStart;
    public System.Action OnLaunchEnd;

    public bool IsLaunching => isLaunching;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        statsComponent = GetComponent<CharacterStatsComponent>();

        // 訂閱擊飛事件
        if (statsComponent != null)
        {
            statsComponent.OnLaunched += StartLaunch;
        }
    }

    private void OnDestroy()
    {
        if (statsComponent != null)
        {
            statsComponent.OnLaunched -= StartLaunch;
        }
    }

    private void Update()
    {
        if (isLaunching)
        {
            UpdateLaunch();
        }
    }

    /// <summary>
    /// 開始擊飛
    /// </summary>
    public void StartLaunch(Vector2 direction, float distance)
    {
        if (isLaunching) return;

        isLaunching = true;
        launchDirection = direction.normalized;
        launchDistance = distance;
        launchDuration = minLaunchDuration + (distance * durationPerDistance);
        launchTimer = 0f;

        launchStartPosition = transform.position;
        launchEndPosition = launchStartPosition + launchDirection * launchDistance;

        // 停止物理模擬
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        OnLaunchStart?.Invoke();
        Debug.Log($"{gameObject.name} 開始擊飛！方向: {launchDirection}, 距離: {launchDistance:F2}");
    }

    /// <summary>
    /// 更新擊飛狀態
    /// </summary>
    private void UpdateLaunch()
    {
        launchTimer += Time.deltaTime;
        float progress = launchTimer / launchDuration;

        if (progress >= 1f)
        {
            EndLaunch();
            return;
        }

        // 使用曲線計算當前位置
        float curveValue = launchCurve.Evaluate(progress);
        Vector2 currentPos = Vector2.Lerp(launchStartPosition, launchEndPosition, 1f - curveValue + progress);
        
        // 計算高度（拋物線）
        float heightCurve = 4f * progress * (1f - progress);
        
        // 應用位置
        transform.position = currentPos;

        // 應用高度視覺效果
        if (spriteChild != null)
        {
            Vector3 childPos = spriteChild.localPosition;
            childPos.y = launchHeight * heightCurve;
            spriteChild.localPosition = childPos;
        }

        // 旋轉效果
        if (rotateOnLaunch && spriteChild != null)
        {
            spriteChild.Rotate(0, 0, rotateSpeed * Time.deltaTime * (launchDirection.x >= 0 ? -1 : 1));
        }
    }

    /// <summary>
    /// 結束擊飛
    /// </summary>
    private void EndLaunch()
    {
        isLaunching = false;
        transform.position = launchEndPosition;

        // 重置視覺效果
        if (spriteChild != null)
        {
            spriteChild.localPosition = Vector3.zero;
            spriteChild.rotation = Quaternion.identity;
        }

        // 恢復物理模擬
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }

        // 通知角色屬性元件
        if (statsComponent != null)
        {
            statsComponent.Land();
        }

        OnLaunchEnd?.Invoke();
        Debug.Log($"{gameObject.name} 落地！");
    }

    /// <summary>
    /// 強制結束擊飛
    /// </summary>
    public void ForceLand()
    {
        if (isLaunching)
        {
            EndLaunch();
        }
    }
}
