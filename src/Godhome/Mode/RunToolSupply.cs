using System.Collections.Generic;

namespace Godhome;

/// <summary>[Godhome] 连战中跨场携带工具和药液用量；两处休息房用同一套补给规则。</summary>
internal sealed class RunToolSupply
{
    private readonly Dictionary<string, int> amounts = new();
    private readonly ToolItemLiquidsData liquids;

    internal RunToolSupply(PlayerData pd)
    {
        liquids = pd.ToolLiquids;
        foreach (var entry in pd.Tools.Enumerate())
        {
            if (entry.Value.IsUnlocked)
            {
                // 忆境场景另记当前用量；这里取战后剩余次数，直接读序列化字段可能是入场前的值。
                amounts[entry.Key] = pd.GetToolData(entry.Key).AmountLeft;
            }
        }
    }

    internal void Restore(PlayerData pd)
    {
        // RestoreKeep 已还原物品栏，只把连战用量带回去，解锁和任务标记沿用快照。
        foreach (var entry in amounts)
        {
            var data = pd.GetToolData(entry.Key);
            if (data.IsUnlocked && data.AmountLeft != entry.Value)
            {
                data.AmountLeft = entry.Value;
                pd.SetToolData(entry.Key, data);
            }
        }
        pd.ToolLiquids = liquids;
        ToolItemManager.ReportAllBoundAttackToolsUpdated();
    }

    internal static void RefillAtRest(PlayerData pd)
    {
        foreach (ToolItem tool in ToolItemManager.GetAllTools())
        {
            if (tool == null || !tool.IsUnlocked)
            {
                continue;
            }
            // 建筑师临场调制还会消耗药液桶。用游戏自己的补充方法一并重置额外用量。
            if (tool is ToolItemStatesLiquid liquid)
            {
                liquid.RefillRefills(false);
            }
            if (!tool.IsAutoReplenished())
            {
                continue;
            }
            var data = pd.GetToolData(tool.name);
            int capacity = ToolItemManager.GetToolStorageAmount(tool);
            if (data.AmountLeft < capacity)
            {
                data.AmountLeft = capacity;
                pd.SetToolData(tool.name, data);
            }
        }
        ToolItemManager.ReportAllBoundAttackToolsUpdated();
    }
}
