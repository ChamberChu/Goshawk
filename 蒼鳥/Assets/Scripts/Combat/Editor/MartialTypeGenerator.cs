#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// 自動生成 12 種武學類型的 ScriptableObject
/// 使用方式：Unity 選單 → 武林 → 生成所有武學類型
/// </summary>
public class MartialTypeGenerator
{
    private const string OUTPUT_PATH = "Assets/Data/MartialTypes";
    private const string CONFIG_PATH = "Assets/Data";

    [MenuItem("武林/生成所有武學類型")]
    public static void GenerateAllMartialTypes()
    {
        // 確保資料夾存在
        if (!Directory.Exists(OUTPUT_PATH))
        {
            Directory.CreateDirectory(OUTPUT_PATH);
        }

        int created = 0;
        int skipped = 0;

        // ===== 拳系 =====
        if (CreateMartialType("拳法_Fist", MartialCategory.Fist, MartialType.Unarmed,
            "拳法", "基礎連段型，入門友好",
            rng: 8, spd: 18, dmg: 15, eff: 18, air: 8, ctl: 5, brk: 12, cmb: 16,
            requiresWeapon: false))
            created++; else skipped++;

        if (CreateMartialType("指法_Finger", MartialCategory.Finger, MartialType.Unarmed,
            "指法", "控制專精，點穴封脈",
            rng: 5, spd: 20, dmg: 8, eff: 20, air: 5, ctl: 25, brk: 5, cmb: 12,
            requiresWeapon: false))
            created++; else skipped++;

        if (CreateMartialType("掌法_Palm", MartialCategory.Palm, MartialType.Unarmed,
            "掌法", "內力輸出，單發重擊",
            rng: 10, spd: 12, dmg: 20, eff: 15, air: 10, ctl: 8, brk: 15, cmb: 10,
            requiresWeapon: false))
            created++; else skipped++;

        if (CreateMartialType("腿法_Leg", MartialCategory.Leg, MartialType.Unarmed,
            "腿法", "空手最長距離",
            rng: 15, spd: 15, dmg: 18, eff: 12, air: 12, ctl: 8, brk: 12, cmb: 8,
            requiresWeapon: false))
            created++; else skipped++;

        // ===== 兵器系 =====
        if (CreateMartialType("劍法_Sword", MartialCategory.Sword, MartialType.Melee,
            "劍法", "均衡典範，君子之器",
            rng: 18, spd: 18, dmg: 15, eff: 15, air: 12, ctl: 8, brk: 6, cmb: 8,
            requiresWeapon: true))
            created++; else skipped++;

        if (CreateMartialType("刀法_Saber", MartialCategory.Saber, MartialType.Melee,
            "刀法", "剛猛破防，一刀制敵",
            rng: 16, spd: 14, dmg: 22, eff: 12, air: 8, ctl: 5, brk: 15, cmb: 8,
            requiresWeapon: true))
            created++; else skipped++;

        if (CreateMartialType("短兵_Dagger", MartialCategory.Dagger, MartialType.Melee,
            "短兵", "極速連段，刺客風格",
            rng: 10, spd: 22, dmg: 12, eff: 18, air: 8, ctl: 8, brk: 5, cmb: 17,
            requiresWeapon: true))
            created++; else skipped++;

        if (CreateMartialType("棍法_Staff", MartialCategory.Staff, MartialType.Melee,
            "棍法", "範圍控場，橫掃千軍",
            rng: 20, spd: 12, dmg: 16, eff: 15, air: 10, ctl: 12, brk: 10, cmb: 5,
            requiresWeapon: true))
            created++; else skipped++;

        // ===== 長兵系 =====
        if (CreateMartialType("槍法_Spear", MartialCategory.Spear, MartialType.Ranged,
            "槍法", "對空之王，一寸長一寸強",
            rng: 25, spd: 15, dmg: 18, eff: 12, air: 15, ctl: 5, brk: 8, cmb: 2,
            requiresWeapon: true))
            created++; else skipped++;

        if (CreateMartialType("索兵_Chain", MartialCategory.Chain, MartialType.Ranged,
            "索兵", "範圍牽制，拉扯控場",
            rng: 22, spd: 10, dmg: 15, eff: 10, air: 8, ctl: 20, brk: 8, cmb: 7,
            requiresWeapon: true))
            created++; else skipped++;

        if (CreateMartialType("暗器_Hidden", MartialCategory.Hidden, MartialType.Ranged,
            "暗器", "最遠投射，騷擾牽制",
            rng: 28, spd: 15, dmg: 8, eff: 7, air: 12, ctl: 15, brk: 5, cmb: 10,
            requiresWeapon: false, hasAmmo: true, maxAmmo: 20))
            created++; else skipped++;

        if (CreateMartialType("弓箭_Bow", MartialCategory.Bow, MartialType.Ranged,
            "弓箭", "極限狙擊，蓄力致命",
            rng: 30, spd: 5, dmg: 25, eff: 5, air: 15, ctl: 5, brk: 10, cmb: 5,
            requiresWeapon: true, hasAmmo: true, maxAmmo: 30, requiresCharge: true))
            created++; else skipped++;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[武學類型生成器] 完成！新建 {created} 個，跳過 {skipped} 個（已存在）");
        EditorUtility.DisplayDialog("生成完成", 
            $"武學類型生成完成！\n\n新建：{created} 個\n跳過：{skipped} 個（已存在）\n\n路徑：{OUTPUT_PATH}", 
            "確定");
    }

    private static bool CreateMartialType(
        string fileName,
        MartialCategory category,
        MartialType martialType,
        string displayName,
        string description,
        int rng, int spd, int dmg, int eff, int air, int ctl, int brk, int cmb,
        bool requiresWeapon = false,
        bool hasAmmo = false,
        int maxAmmo = 0,
        bool requiresCharge = false)
    {
        string path = $"{OUTPUT_PATH}/{fileName}.asset";
        
        // 如果已存在則跳過
        if (File.Exists(path))
        {
            Debug.Log($"[跳過] {fileName} 已存在");
            return false;
        }

        var asset = ScriptableObject.CreateInstance<MartialTypeSO>();
        
        asset.category = category;
        asset.martialType = martialType;
        asset.displayName = displayName;
        asset.description = description;
        
        asset.range = rng;
        asset.speed = spd;
        asset.damage = dmg;
        asset.efficiency = eff;
        asset.antiAir = air;
        asset.control = ctl;
        asset.guardBreak = brk;
        asset.combo = cmb;
        
        asset.requiresWeapon = requiresWeapon;
        asset.hasAmmo = hasAmmo;
        asset.maxAmmo = maxAmmo;
        asset.requiresCharge = requiresCharge;

        AssetDatabase.CreateAsset(asset, path);
        Debug.Log($"[新建] {fileName} - 總點數: {asset.TotalPoints}");
        
        return true;
    }

    [MenuItem("武林/檢查所有武學平衡")]
    public static void CheckAllBalance()
    {
        string[] guids = AssetDatabase.FindAssets("t:MartialTypeSO", new[] { OUTPUT_PATH });
        
        int balanced = 0;
        int unbalanced = 0;
        string report = "=== 武學類型平衡檢查 ===\n\n";

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<MartialTypeSO>(path);
            
            if (asset != null)
            {
                string status = asset.IsBalanced ? "✓" : "✗";
                report += $"{status} {asset.displayName}: {asset.TotalPoints}/100\n";
                
                if (asset.IsBalanced) balanced++;
                else unbalanced++;
            }
        }

        report += $"\n平衡：{balanced} 個\n不平衡：{unbalanced} 個";
        
        Debug.Log(report);
        EditorUtility.DisplayDialog("平衡檢查結果", report, "確定");
    }

    [MenuItem("武林/生成平衡配置")]
    public static void CreateBalanceConfig()
    {
        if (!Directory.Exists(CONFIG_PATH))
        {
            Directory.CreateDirectory(CONFIG_PATH);
        }

        string path = $"{CONFIG_PATH}/CombatBalanceConfig.asset";
        
        if (File.Exists(path))
        {
            Debug.Log("平衡配置已存在！");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<CombatBalanceConfig>(path);
            return;
        }

        var config = ScriptableObject.CreateInstance<CombatBalanceConfig>();
        AssetDatabase.CreateAsset(config, path);
        AssetDatabase.SaveAssets();
        
        Selection.activeObject = config;
        Debug.Log("已建立平衡配置！");
    }

    [MenuItem("武林/設定測試控制器")]
    public static void SetupTestController()
    {
        // 找到 Player 物件
        var player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("找不到 Player 物件！請先建立 Player。");
            return;
        }

        // 確保有 CombatTestController
        var testController = player.GetComponent<CombatTestController>();
        if (testController == null)
        {
            testController = player.AddComponent<CombatTestController>();
        }

        // 載入所有武學類型
        string[] guids = AssetDatabase.FindAssets("t:MartialTypeSO", new[] { OUTPUT_PATH });
        var types = new System.Collections.Generic.List<MartialTypeSO>();
        
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var type = AssetDatabase.LoadAssetAtPath<MartialTypeSO>(assetPath);
            if (type != null)
            {
                types.Add(type);
            }
        }

        // 透過 SerializedObject 設定
        var so = new SerializedObject(testController);
        var listProp = so.FindProperty("martialTypes");
        listProp.ClearArray();
        
        for (int i = 0; i < types.Count; i++)
        {
            listProp.InsertArrayElementAtIndex(i);
            listProp.GetArrayElementAtIndex(i).objectReferenceValue = types[i];
        }

        // 載入平衡配置
        var configPath = $"{CONFIG_PATH}/CombatBalanceConfig.asset";
        var config = AssetDatabase.LoadAssetAtPath<CombatBalanceConfig>(configPath);
        if (config != null)
        {
            so.FindProperty("balanceConfig").objectReferenceValue = config;
        }

        so.ApplyModifiedProperties();
        
        EditorUtility.SetDirty(testController);
        
        Debug.Log($"已設定測試控制器！載入 {types.Count} 種武學類型。");
        EditorUtility.DisplayDialog("設定完成", 
            $"已載入 {types.Count} 種武學類型到測試控制器。\n\n" +
            "遊戲中按 1-9 切換武學\n" +
            "Q/E 切換上下一個\n" +
            "R 重新載入", 
            "確定");
    }
}
#endif
