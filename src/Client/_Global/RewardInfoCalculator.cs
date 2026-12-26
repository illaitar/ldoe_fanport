// PORTED_CLASS: RewardInfoCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;

public static class RewardInfoCalculator
{
    // PORTED_RVA: 0x44c7eac
    public static global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> GetInfo(this global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo rewardInfo, bool unfold = false)
    {
        global::Assets.Core.Manager.GameManager.Instance.Player.RandomModels.ActivateTempState();
        global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> result = rewardInfo.ExctractInfo(unfold);
        global::Assets.Core.Manager.GameManager.Instance.Player.RandomModels.DeactivateTempState();
        return result;
    }

    // PORTED_RVA: 0x44c7fe4
    public static global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> GetInfo(this global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward, global::Assets.Core.Models.Arguments.IArguments arguments = default, bool unfold = false)
    {
        return GetInfo(reward, global::Assets.Core.Manager.GameManager.Instance, arguments, unfold);
    }

    // PORTED_RVA: 0x44c805c
    public static global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> GetInfo(this global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward, global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Models.Arguments.IArguments arguments = default, bool unfold = false)
    {
        return global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo>(reward.Type, gameManager, reward, arguments).GetInfo(unfold);
    }

    // PORTED_RVA: 0x44c8250
    public static global::System.Collections.Generic.IList<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> GetRewardStacks(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> rewards)
    {
        global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> result = new global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack>();
        foreach (global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward in rewards)
        {
            result.AddRange(GetStacksFromReward(manager, reward));
        }
        return result;
    }

    // PORTED_RVA: 0x44c856c
    private static global::System.Collections.Generic.IList<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> GetStacksFromReward(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward)
    {
        global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> result = new global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack>();
        foreach (global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo info in GetInfo(reward, manager))
        {
            if (info.InventoryStack != null)
            {
                result.Add(info.InventoryStack);
            }
            else if (manager.References.InventoryStacks.ContainsKey(info.Id))
            {
                result.Add(manager.References.GetInventoryStack(info.Id, (int)global::System.Math.Round(info.Amount)));
            }
        }
        return result;
    }

    // PORTED_RVA: 0x44c8acc
    private static global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Shop.RewardResultInfo.SingleRewardResultInfo> GetRewardResultInfo(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult> rewardResults)
    {
        return rewardResults
            .Select(rewardResult => global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.RewardResultInfo.IRewardResultInfo>(rewardResult.Type, manager, rewardResult))
            .SelectMany(rewardResultsInfo => rewardResultsInfo.GetInfo().Where(resultInfo => !string.IsNullOrEmpty(resultInfo.Name)));
    }

    // PORTED_RVA: 0x44c8c8c
    public static global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Shop.RewardResultInfo.SingleRewardResultInfo> GetRewardResultInfo(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult> mainRewardResults, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult> additionalRewardResults)
    {
        return GetRewardResultInfo(manager, mainRewardResults).Concat(global::Assets.Core.Game.Shop.RewardResultInfo.SingleRewardResultInfo.Merge(GetRewardResultInfo(manager, additionalRewardResults).ToList()));
    }
}
