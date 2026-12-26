// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.LimitedInventoryStackRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class LimitedInventoryStackRewardInfo : RewardInfo<LimitedInventoryStackRewardBase>
    {
        private readonly Arguments _arguments;

        // PORTED_RVA: 0x48c8b40
        public LimitedInventoryStackRewardInfo(GameManager manager, LimitedInventoryStackRewardBase reward)
            : base(manager, reward)
        {
            _arguments = new Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.Set<IEntity>("location", _manager.LocationsManager.Current);
        }

        // PORTED_RVA: 0x48c8c68
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_reward.Stack];
            double amount = _reward.AdditionalData.GetBool("hide_amount", false)
                ? 0.0
                : _reward.Amount.Generate(_manager.Player, _arguments);
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, amount, stackView.Name, stackView.Description);
            info.SetViewId(_reward.ViewId);
            info.SetInventoryStack(_reward.GetInventoryStack(_manager.Player, _arguments));
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, _reward.Stack));
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_manager.References, _reward.Stack));
            _rewardInfo.Add(info);
        }
    }
}
