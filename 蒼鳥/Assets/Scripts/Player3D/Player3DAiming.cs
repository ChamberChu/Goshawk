using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3D 玩家瞄準系統
/// 計算滑鼠在 3D 地面上的位置，提供 360 度瞄準方向
/// </summary>
public class Player3DAiming : MonoBehaviour
{
    [Header("瞄準設定")]
    [Tooltip("地面的 Y 高度（用於射線計算）")]
    [SerializeField] private float groundY = 0f;
    
    [Tooltip("是否顯示除錯線")]
    [SerializeField] private bool showDebugLine = true;
    
    [Tooltip("除錯線長度")]
    [SerializeField] private float debugLineLength = 2f;

    [Header("攝影機")]
    private Camera mainCamera;

    // 公開屬性
    /// <summary>
    /// 瞄準方向（單位向量，Y = 0）
    /// </summary>
    public Vector3 AimDirection { get; private set; }
    
    /// <summary>
    /// 滑鼠在地面上的世界座標
    /// </summary>
    public Vector3 MouseWorldPosition { get; private set; }
    
    /// <summary>
    /// 瞄準角度（Y 軸旋轉，度）
    /// </summary>
    public float AimAngle { get; private set; }

    private void Awake()
    {
        mainCamera = Camera.main;
        
        if (mainCamera == null)
        {
            Debug.LogError("Player3DAiming: 找不到主攝影機！");
        }
    }

    private void Update()
    {
        UpdateAimDirection();
    }

    /// <summary>
    /// 更新瞄準方向
    /// </summary>
    private void UpdateAimDirection()
    {
        if (mainCamera == null) return;
        
        // 取得滑鼠螢幕位置
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        
        // 從攝影機發射射線
        Ray ray = mainCamera.ScreenPointToRay(mouseScreenPos);
        
        // 計算射線與地面平面（Y = groundY）的交點
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, groundY, 0));
        
        if (groundPlane.Raycast(ray, out float distance))
        {
            MouseWorldPosition = ray.GetPoint(distance);
            
            // 計算從玩家指向滑鼠的方向
            Vector3 direction = MouseWorldPosition - transform.position;
            direction.y = 0f; // 確保在水平面上
            
            if (direction.magnitude > 0.1f)
            {
                AimDirection = direction.normalized;
                AimAngle = Mathf.Atan2(AimDirection.x, AimDirection.z) * Mathf.Rad2Deg;
            }
        }
    }

    /// <summary>
    /// 取得指定距離處的目標點
    /// </summary>
    public Vector3 GetTargetPoint(float distance)
    {
        return transform.position + AimDirection * distance;
    }

    private void OnDrawGizmos()
    {
        if (!showDebugLine) return;
        if (!Application.isPlaying) return;
        
        // 畫出瞄準方向線
        Gizmos.color = Color.red;
        Vector3 start = transform.position + Vector3.up * 0.5f;
        Vector3 end = start + AimDirection * debugLineLength;
        Gizmos.DrawLine(start, end);
        
        // 畫出滑鼠位置
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(MouseWorldPosition, 0.2f);
    }
}
