using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 設計筆記 ScriptableObject
/// 用於記錄遊戲設計想法、系統說明和待平衡項目
/// </summary>
[CreateAssetMenu(fileName = "New Design Note", menuName = "武俠/設計筆記")]
public class DesignNoteSO : ScriptableObject
{
    [Header("文件資訊")]
    [Tooltip("設計文件名稱")]
    public string documentName = "主設計文件";
    
    [Tooltip("最後更新日期")]
    public string lastUpdated = "";
    
    [TextArea(2, 4)]
    [Tooltip("文件說明")]
    public string documentDescription = "記錄遊戲設計想法和待平衡項目";

    [Header("腦洞備忘錄")]
    [Tooltip("各種設計想法和靈感")]
    public List<DesignIdea> ideas = new List<DesignIdea>();

    [Header("已實作系統")]
    [Tooltip("目前已經實作的遊戲系統")]
    public List<ImplementedSystem> systems = new List<ImplementedSystem>();

    [Header("待平衡項目")]
    [Tooltip("需要調整平衡的設計項目")]
    public List<BalanceTask> balanceTasks = new List<BalanceTask>();

    [Header("系統交互關係")]
    [Tooltip("記錄系統之間如何相互影響")]
    public List<SystemInteraction> interactions = new List<SystemInteraction>();
}

/// <summary>
/// 優先級
/// </summary>
public enum DesignPriority
{
    未定,
    低,
    中,
    高,
    緊急
}

/// <summary>
/// 設計狀態
/// </summary>
public enum DesignStatus
{
    想法,      // 只是一個想法
    規劃中,    // 正在規劃細節
    實作中,    // 正在實作
    測試中,    // 實作完成，測試中
    完成,      // 完成
    擱置,      // 暫時擱置
    放棄       // 不再考慮
}

/// <summary>
/// 設計想法/腦洞
/// </summary>
[System.Serializable]
public class DesignIdea
{
    [Tooltip("想法標題")]
    public string title = "新想法";
    
    [TextArea(3, 10)]
    [Tooltip("詳細描述")]
    public string description = "";
    
    [Tooltip("優先級")]
    public DesignPriority priority = DesignPriority.未定;
    
    [Tooltip("目前狀態")]
    public DesignStatus status = DesignStatus.想法;
    
    [Tooltip("相關的系統（標籤）")]
    public List<string> relatedSystems = new List<string>();
    
    [TextArea(2, 5)]
    [Tooltip("額外備註")]
    public string notes = "";
    
    [Tooltip("建立日期")]
    public string createdDate = "";
}

/// <summary>
/// 已實作的系統
/// </summary>
[System.Serializable]
public class ImplementedSystem
{
    [Tooltip("系統名稱")]
    public string systemName = "新系統";
    
    [TextArea(3, 8)]
    [Tooltip("設計意圖 - 這個系統要解決什麼問題？")]
    public string designIntent = "";
    
    [Tooltip("主要腳本檔案")]
    public List<string> mainScripts = new List<string>();
    
    [Tooltip("主要參數")]
    public List<SystemParameter> parameters = new List<SystemParameter>();
    
    [TextArea(2, 5)]
    [Tooltip("備註")]
    public string notes = "";
}

/// <summary>
/// 系統參數
/// </summary>
[System.Serializable]
public class SystemParameter
{
    [Tooltip("參數名稱")]
    public string paramName = "";
    
    [Tooltip("參數說明")]
    public string description = "";
    
    [Tooltip("目前數值或範圍")]
    public string currentValue = "";
    
    [Tooltip("平衡考量")]
    public string balanceNotes = "";
}

/// <summary>
/// 待平衡項目
/// </summary>
[System.Serializable]
public class BalanceTask
{
    [Tooltip("項目標題")]
    public string title = "新平衡項目";
    
    [TextArea(3, 8)]
    [Tooltip("問題描述")]
    public string description = "";
    
    [Tooltip("涉及的系統")]
    public List<string> involvedSystems = new List<string>();
    
    [Tooltip("優先級")]
    public DesignPriority priority = DesignPriority.中;
    
    [Tooltip("狀態")]
    public DesignStatus status = DesignStatus.想法;
    
    [TextArea(2, 5)]
    [Tooltip("解決方案備註")]
    public string solutionNotes = "";
}

/// <summary>
/// 系統交互關係
/// </summary>
[System.Serializable]
public class SystemInteraction
{
    [Tooltip("系統 A")]
    public string systemA = "";
    
    [Tooltip("系統 B")]
    public string systemB = "";
    
    [TextArea(2, 5)]
    [Tooltip("交互描述 - A 如何影響 B，B 如何影響 A")]
    public string interactionDescription = "";
    
    [Tooltip("是否需要平衡")]
    public bool needsBalancing = false;
    
    [TextArea(2, 4)]
    [Tooltip("平衡備註")]
    public string balanceNotes = "";
}
