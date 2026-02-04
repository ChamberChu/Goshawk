using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家瞄準系統
/// 負責計算滑鼠相對於玩家的 360 度方向
/// </summary>
public class PlayerAiming : MonoBehaviour
{
    [Header("瞄準設定")]
    [Tooltip("是否顯示瞄準方向的除錯線")]
    [SerializeField] private bool showDebugLine = true;
    
    [Tooltip("除錯線的長度")]
    [SerializeField] private float debugLineLength = 2f;
    
    [Header("瞄準指示器（可選）")]
    [Tooltip("瞄準指示器物件（如果有的話）")]
    [SerializeField] private Transform aimIndicator;
    
    [Tooltip("瞄準指示器與玩家的距離")]
    [SerializeField] private float indicatorDistance = 1f;

    // 公開屬性，讓其他腳本可以讀取
    /// <summary>
    /// 瞄準方向（單位向量）
    /// </summary>
    public Vector2 AimDirection { get; private set; }
    
    /// <summary>
    /// 瞄準角度（弧度）
    /// </summary>
    public float AimAngleRadians { get; private set; }
    
    /// <summary>
    /// 瞄準角度（角度）
    /// </summary>
    public float AimAngleDegrees { get; private set; }
    
    /// <summary>
    /// 滑鼠在世界座標中的位置
    /// </summary>
    public Vector2 MouseWorldPosition { get; private set; }

    // 內部變數
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("PlayerAiming: 找不到主攝影機！請確保場景中有標記為 MainCamera 的攝影機。");
        }
    }

    private void Update()
    {
        UpdateAimDirection();
        UpdateAimIndicator();
    }

    /// <summary>
    /// 更新瞄準方向
    /// </summary>
    private void UpdateAimDirection()
    {
        if (mainCamera == null) return;
        
        // 取得滑鼠螢幕位置
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        
        // 轉換為世界座標
        Vector3 mouseWorldPos3D = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0));
        MouseWorldPosition = new Vector2(mouseWorldPos3D.x, mouseWorldPos3D.y);
        
        // 計算方向向量
        Vector2 playerPos = transform.position;
        Vector2 direction = MouseWorldPosition - playerPos;
        
        // 正規化方向（單位向量）
        if (direction.magnitude > 0.01f)
        {
            AimDirection = direction.normalized;
        }
        
        // 計算角度
        AimAngleRadians = Mathf.Atan2(AimDirection.y, AimDirection.x);
        AimAngleDegrees = AimAngleRadians * Mathf.Rad2Deg;
    }

    /// <summary>
    /// 更新瞄準指示器位置
    /// </summary>
    private void UpdateAimIndicator()
    {
        if (aimIndicator == null) return;
        
        // 設定指示器位置
        Vector2 indicatorPos = (Vector2)transform.position + AimDirection * indicatorDistance;
        aimIndicator.position = indicatorPos;
        
        // 設定指示器旋轉
        aimIndicator.rotation = Quaternion.Euler(0, 0, AimAngleDegrees);
    }

    /// <summary>
    /// 取得指定距離處的目標點
    /// </summary>
    /// <param name="distance">距離</param>
    /// <returns>目標點的世界座標</returns>
    public Vector2 GetTargetPoint(float distance)
    {
        return (Vector2)transform.position + AimDirection * distance;
    }

    /// <summary>
    /// 在 Scene 視窗中顯示除錯資訊
    /// </summary>
    private void OnDrawGizmos()
    {
        if (!showDebugLine) return;
        if (!Application.isPlaying) return;
        
        // 畫出瞄準方向線
        Gizmos.color = Color.red;
        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)(AimDirection * debugLineLength);
        Gizmos.DrawLine(start, end);
        
        // 畫出滑鼠位置
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(MouseWorldPosition, 0.1f);
    }
}
