using UnityEngine;

/// <summary>
/// 簡單的攝影機跟隨腳本
/// 讓攝影機平滑地跟隨目標（玩家）
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("跟隨設定")]
    [Tooltip("要跟隨的目標（通常是玩家）")]
    [SerializeField] private Transform target;
    
    [Tooltip("跟隨的平滑度（數值越小越平滑，但延遲越大）")]
    [SerializeField] private float smoothSpeed = 5f;
    
    [Tooltip("攝影機與目標的偏移量")]
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f);

    /// <summary>
    /// 在所有 Update 之後執行
    /// 用於攝影機移動，避免畫面抖動
    /// </summary>
    private void LateUpdate()
    {
        if (target == null)
        {
            // 嘗試自動尋找 Player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("CameraFollow: 自動找到 Player！");
            }
            else
            {
                return; // 沒有目標就不移動
            }
        }
        
        // 計算目標位置
        Vector3 desiredPosition = target.position + offset;
        
        // 平滑移動到目標位置
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        
        // 套用新位置
        transform.position = smoothedPosition;
    }
}
