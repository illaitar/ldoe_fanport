// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SingleRewardBuilderHelper
using Assets.Core.Game.Shop.RewardResultInfo;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public static class SingleRewardBuilderHelper
    {
        // PORTED_RVA: 0x48f1eb4
        public static int CalculateRank(GameManager manager, string stackId)
        {
            InventoryStackDescription stackDescription = manager.References.InventoryStacks[stackId];
            InventoryStackView stackView = manager.References.InventoryStackViews[stackId];
            if (stackView.ShowRank && stackDescription is PetBoxInventoryStackDescription petBoxDescription)
            {
                return (int)petBoxDescription.RankAmount.Generate(manager.Player) + 1;
            }
            return 0;
        }

        // PORTED_RVA: 0x48f2300
        public static SingleRewardInfo ConvertSingleRewardResultInfoToSingleRewardInfo(GameManager manager, SingleRewardResultInfo resultInfo)
        {
            SingleRewardInfo info = new SingleRewardInfo(
                resultInfo.Id,
                resultInfo.SpriteId,
                resultInfo.Amount,
                resultInfo.Name,
                resultInfo.Description,
                resultInfo.Material);
            info.SetInventoryStack(resultInfo.InventoryStack);
            info.SetWeaponDots(resultInfo.HidePoints, resultInfo.WeaponSlots);
            info.SetViewId(resultInfo.ViewId);
            info.SetMercenaryRewardType(resultInfo.MercenaryRewardType);
            info.SetCatRank(resultInfo.CatRank);
            if (manager.References.InventoryStacks.ContainsKey(resultInfo.Id))
            {
                info.SetRank(CalculateRank(manager, resultInfo.Id));
            }
            return info;
        }
    }
}
