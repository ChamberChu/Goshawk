using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// 設計筆記建立工具
/// 在 Unity 選單中提供快速建立設計文件的功能
/// </summary>
public class DesignNoteCreator : Editor
{
    [MenuItem("武俠工具/建立主設計文件")]
    public static void CreateMainDesignNote()
    {
        // 檢查是否已存在
        string path = "Assets/ScriptableObjects/DesignNotes/主設計文件.asset";
        DesignNoteSO existing = AssetDatabase.LoadAssetAtPath<DesignNoteSO>(path);
        
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("設計文件已存在", 
                "主設計文件已經存在，要覆蓋嗎？", "覆蓋", "取消"))
            {
                // 選中現有的文件
                Selection.activeObject = existing;
                return;
            }
        }
        
        // 確保資料夾存在
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
        {
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        }
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/DesignNotes"))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "DesignNotes");
        }
        
        // 建立設計文件
        DesignNoteSO designNote = ScriptableObject.CreateInstance<DesignNoteSO>();
        designNote.documentName = "武林專案 - 主設計文件";
        designNote.lastUpdated = System.DateTime.Now.ToString("yyyy-MM-dd");
        designNote.documentDescription = "記錄遊戲設計想法、已實作系統和待平衡項目。\n隨時可以新增想法，未來整體平衡時參考。";
        
        // 填入已實作的系統
        FillImplementedSystems(designNote);
        
        // 填入待平衡項目
        FillBalanceTasks(designNote);
        
        // 填入系統交互關係
        FillSystemInteractions(designNote);
        
        // 填入一些初始想法
        FillInitialIdeas(designNote);
        
        // 儲存資產
        AssetDatabase.CreateAsset(designNote, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        // 選中新建的文件
        Selection.activeObject = designNote;
        EditorUtility.FocusProjectWindow();
        
        Debug.Log("主設計文件已建立！路徑: " + path);
    }
    
    private static void FillImplementedSystems(DesignNoteSO note)
    {
        note.systems = new List<ImplementedSystem>
        {
            new ImplementedSystem
            {
                systemName = "移動系統",
                designIntent = "提供流暢的角色移動、跳躍和衝刺操作",
                mainScripts = new List<string> { "PlayerMovement.cs" },
                parameters = new List<SystemParameter>
                {
                    new SystemParameter { paramName = "moveSpeed", description = "移動速度", currentValue = "5f", balanceNotes = "需要配合攻擊節奏" },
                    new SystemParameter { paramName = "jumpDuration", description = "跳躍持續時間", currentValue = "0.4s", balanceNotes = "影響空中攻擊窗口" },
                    new SystemParameter { paramName = "dashSpeed", description = "衝刺速度", currentValue = "12f", balanceNotes = "需要配合無敵幀" }
                },
                notes = "目前使用新版 Input System"
            },
            new ImplementedSystem
            {
                systemName = "瞄準系統",
                designIntent = "360度滑鼠瞄準，攻擊方向跟隨滑鼠",
                mainScripts = new List<string> { "PlayerAiming.cs" },
                parameters = new List<SystemParameter>(),
                notes = "純 2D 俯視角，不做 Y 軸壓縮修正"
            },
            new ImplementedSystem
            {
                systemName = "武功套路系統",
                designIntent = "讓玩家可以裝備不同武功，用 1234 快速切換",
                mainScripts = new List<string> { "MartialStyleSO.cs", "MartialStyleManager.cs", "WeaponTypeSO.cs" },
                parameters = new List<SystemParameter>
                {
                    new SystemParameter { paramName = "rangeMultiplier", description = "距離倍率", currentValue = "0.1-3.0", balanceNotes = "影響攻擊範圍" },
                    new SystemParameter { paramName = "damageMultiplier", description = "傷害倍率", currentValue = "0.1-5.0", balanceNotes = "核心傷害來源" },
                    new SystemParameter { paramName = "switchDelay", description = "切換延遲", currentValue = "0-0.5s", balanceNotes = "同武器類型接近 0" }
                },
                notes = "武功套路使用 ScriptableObject，方便在 Inspector 中編輯"
            },
            new ImplementedSystem
            {
                systemName = "擊飛系統",
                designIntent = "攻擊累積失衡值，超過臨界時擊飛敵人",
                mainScripts = new List<string> { "CharacterStatsComponent.cs", "LaunchController.cs" },
                parameters = new List<SystemParameter>
                {
                    new SystemParameter { paramName = "失衡力", description = "攻擊方：每次攻擊累積的失衡值", currentValue = "10-100", balanceNotes = "核心攻擊屬性" },
                    new SystemParameter { paramName = "擊飛力", description = "攻擊方：觸發擊飛後的距離", currentValue = "0-10", balanceNotes = "決定追擊可能性" },
                    new SystemParameter { paramName = "失衡值", description = "被攻擊方：失衡臨界值", currentValue = "100", balanceNotes = "BOSS 應該更高" },
                    new SystemParameter { paramName = "韌性值", description = "被攻擊方：減少受到的失衡力", currentValue = "0-1", balanceNotes = "0=無抗性，1=免疫" },
                    new SystemParameter { paramName = "馬步值", description = "被攻擊方：減少被擊飛距離", currentValue = "0-1", balanceNotes = "胖敵人應該更高" }
                },
                notes = "強制擊飛可無視失衡累積直接擊飛"
            },
            new ImplementedSystem
            {
                systemName = "維度系統",
                designIntent = "區分地面、低空、高空三個戰鬥維度",
                mainScripts = new List<string> { "CombatDimension.cs", "CombatLayerTracker.cs" },
                parameters = new List<SystemParameter>
                {
                    new SystemParameter { paramName = "Ground", description = "地面", currentValue = "正常站立", balanceNotes = "" },
                    new SystemParameter { paramName = "LowAir", description = "躍（低空）", currentValue = "普通跳躍", balanceNotes = "" },
                    new SystemParameter { paramName = "HighAir", description = "翔（高空）", currentValue = "二段跳/輕功", balanceNotes = "尚未實作" }
                },
                notes = "攻擊可設定命中哪些維度，實現對空/對地攻擊"
            },
            new ImplementedSystem
            {
                systemName = "連段系統",
                designIntent = "連續攻擊可觸發不同傷害倍率和效果",
                mainScripts = new List<string> { "PlayerCombat.cs", "ComboDisplay.cs" },
                parameters = new List<SystemParameter>
                {
                    new SystemParameter { paramName = "maxComboCount", description = "最大連擊數", currentValue = "1-10", balanceNotes = "武功套路各自設定" },
                    new SystemParameter { paramName = "comboWindowTime", description = "連段窗口", currentValue = "0.5s", balanceNotes = "太短不好接，太長沒節奏" }
                },
                notes = "每段連擊可有不同傷害、距離、失衡力倍率"
            },
            new ImplementedSystem
            {
                systemName = "打擊回饋",
                designIntent = "透過頓幀和震動增加打擊感",
                mainScripts = new List<string> { "HitFeedbackManager.cs", "AttackEffectSpawner.cs" },
                parameters = new List<SystemParameter>
                {
                    new SystemParameter { paramName = "hitStopDuration", description = "頓幀時間", currentValue = "0.05s", balanceNotes = "太長會打斷節奏" },
                    new SystemParameter { paramName = "shakeIntensity", description = "震動強度", currentValue = "0.1", balanceNotes = "太大會暈" }
                },
                notes = "Singleton 管理器，全域調用"
            }
        };
    }
    
    private static void FillBalanceTasks(DesignNoteSO note)
    {
        note.balanceTasks = new List<BalanceTask>
        {
            new BalanceTask
            {
                title = "失衡值與連段的關係",
                description = "連段過程中失衡值如何累積？是否應該有遞減效果？\n連續被打時是否應該有保護機制？",
                involvedSystems = new List<string> { "擊飛系統", "連段系統" },
                priority = DesignPriority.高,
                status = DesignStatus.想法,
                solutionNotes = ""
            },
            new BalanceTask
            {
                title = "維度攻擊與輕功配合",
                description = "對空攻擊是否應該有特殊加成？\n在空中被擊中是否應該有懲罰？",
                involvedSystems = new List<string> { "維度系統", "移動系統", "擊飛系統" },
                priority = DesignPriority.中,
                status = DesignStatus.想法,
                solutionNotes = ""
            },
            new BalanceTask
            {
                title = "武功切換與連段",
                description = "切換武功後連段是否應該重置？\n不同武功之間能否組成跨武功連段？",
                involvedSystems = new List<string> { "武功套路系統", "連段系統" },
                priority = DesignPriority.中,
                status = DesignStatus.想法,
                solutionNotes = ""
            },
            new BalanceTask
            {
                title = "衝刺無敵幀",
                description = "衝刺時是否應該有無敵幀？\n無敵幀時間應該多長？",
                involvedSystems = new List<string> { "移動系統" },
                priority = DesignPriority.中,
                status = DesignStatus.想法,
                solutionNotes = ""
            }
        };
    }
    
    private static void FillSystemInteractions(DesignNoteSO note)
    {
        note.interactions = new List<SystemInteraction>
        {
            new SystemInteraction
            {
                systemA = "武功套路系統",
                systemB = "擊飛系統",
                interactionDescription = "武功套路決定攻擊的失衡力和擊飛力",
                needsBalancing = true,
                balanceNotes = "不同武功的失衡力差異要合理"
            },
            new SystemInteraction
            {
                systemA = "維度系統",
                systemB = "擊飛系統",
                interactionDescription = "擊飛會改變角色維度（進入低空），落地後回到地面",
                needsBalancing = true,
                balanceNotes = "被擊飛時是否能被追擊？"
            },
            new SystemInteraction
            {
                systemA = "連段系統",
                systemB = "武功套路系統",
                interactionDescription = "每個武功有自己的連段設定和傷害曲線",
                needsBalancing = true,
                balanceNotes = "連段傷害總和需要平衡"
            },
            new SystemInteraction
            {
                systemA = "移動系統",
                systemB = "維度系統",
                interactionDescription = "跳躍會進入低空維度，落地回到地面",
                needsBalancing = false,
                balanceNotes = ""
            }
        };
    }
    
    private static void FillInitialIdeas(DesignNoteSO note)
    {
        note.ideas = new List<DesignIdea>
        {
            new DesignIdea
            {
                title = "輕功系統（二段跳）",
                description = "實作輕功讓角色能跳到高空（翔維度）\n可以在空中進行特殊攻擊",
                priority = DesignPriority.中,
                status = DesignStatus.想法,
                relatedSystems = new List<string> { "維度系統", "移動系統" },
                notes = "需要考慮地圖設計是否支援",
                createdDate = System.DateTime.Now.ToString("yyyy-MM-dd")
            },
            new DesignIdea
            {
                title = "格擋與反擊系統",
                description = "右鍵可以格擋攻擊\n成功格擋後有反擊窗口",
                priority = DesignPriority.高,
                status = DesignStatus.想法,
                relatedSystems = new List<string> { "武功套路系統" },
                notes = "SpecialAttackType 已有 Block 和 Counter 枚舉",
                createdDate = System.DateTime.Now.ToString("yyyy-MM-dd")
            },
            new DesignIdea
            {
                title = "狀態效果系統",
                description = "中毒、流血、減速、冰凍等狀態效果\n不同武功可以附加不同效果",
                priority = DesignPriority.中,
                status = DesignStatus.想法,
                relatedSystems = new List<string> { "武功套路系統" },
                notes = "StatusEffectType 枚舉已定義",
                createdDate = System.DateTime.Now.ToString("yyyy-MM-dd")
            },
            new DesignIdea
            {
                title = "2.5D 視角距離修正",
                description = "討論過但決定不做\n目前使用純 2D 俯視角，X/Y 距離相同",
                priority = DesignPriority.低,
                status = DesignStatus.放棄,
                relatedSystems = new List<string> { "瞄準系統" },
                notes = "如果要做會影響移動和地圖設計",
                createdDate = System.DateTime.Now.ToString("yyyy-MM-dd")
            }
        };
    }
}
