using UnityEngine;

/// <summary>
/// 高度相關常數定義
/// 對應設計文件：_GameDesign/09_高度規範.md
/// </summary>
public static class HeightConstants
{
    #region 基礎設定
    
    /// <summary>
    /// 地面高度
    /// </summary>
    public const float GroundLevel = 0f;
    
    /// <summary>
    /// 角色站立高度（從腳底到頭頂）
    /// </summary>
    public const float CharacterHeight = 2f;
    
    #endregion
    
    #region 維度閾值
    
    /// <summary>
    /// 地面維度上限（腳底 Y 低於此值視為「地」）
    /// </summary>
    public const float GroundThreshold = 0.3f;
    
    /// <summary>
    /// 低空維度上限（腳底 Y 低於此值視為「躍」，高於為「翔」）
    /// 設為 2.5，讓基礎跳躍（高度 2.0）無法進入「翔」
    /// 需要二段跳（高度 3.5）才能進入「翔」
    /// </summary>
    public const float LowAirThreshold = 2.5f;
    
    #endregion
    
    #region 跳躍參數
    
    /// <summary>
    /// 基礎跳躍高度
    /// </summary>
    public const float BasicJumpHeight = 2f;
    
    /// <summary>
    /// 基礎跳躍持續時間（秒）
    /// </summary>
    public const float BasicJumpDuration = 0.5f;
    
    /// <summary>
    /// 二段跳額外高度
    /// </summary>
    public const float DoubleJumpBonus = 1.5f;
    
    #endregion
    
    #region 地形高度
    
    /// <summary>
    /// 可行走的台階高度（低於此可直接走上）
    /// </summary>
    public const float WalkableStepHeight = 0.3f;
    
    /// <summary>
    /// 基礎跳躍可到達的高度
    /// </summary>
    public const float BasicJumpableHeight = 1.5f;
    
    /// <summary>
    /// 二段跳可到達的高度
    /// </summary>
    public const float DoubleJumpableHeight = 3.5f;
    
    #endregion
    
    #region 工具方法
    
    /// <summary>
    /// 根據高度判斷維度層
    /// </summary>
    /// <param name="footY">腳底的 Y 座標</param>
    /// <returns>0=地, 1=躍, 2=翔</returns>
    public static int GetDimensionLayer(float footY)
    {
        if (footY <= GroundThreshold)
            return 0; // 地
        else if (footY <= LowAirThreshold)
            return 1; // 躍
        else
            return 2; // 翔
    }
    
    /// <summary>
    /// 取得維度名稱
    /// </summary>
    public static string GetDimensionName(int layer)
    {
        return layer switch
        {
            0 => "地（Ground）",
            1 => "躍（Low Air）",
            2 => "翔（High Air）",
            _ => "未知"
        };
    }
    
    #endregion
}
