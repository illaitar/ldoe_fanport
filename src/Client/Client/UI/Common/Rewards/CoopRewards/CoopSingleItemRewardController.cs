// PORTED_CLASS: Client.UI.Common.Rewards.CoopRewards.CoopSingleItemRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.Rewards.CoopRewards
{
    public class CoopSingleItemRewardController : BaseCoopItemRewardController
    {
        private readonly SingleRewardInfo _rewardInfo;

        // PORTED_RVA: 0x4a11ff8
        public CoopSingleItemRewardController(GameManager manager, SingleRewardInfo rewardInfo, CoopEquipmentItemContainer container)
            : base(manager, container)
        {
            _rewardInfo = rewardInfo;
        }

        // PORTED_RVA: 0x4a12028
        protected override void OnActivate()
        {
            base.OnActivate();
            _container.PerkGO.SetSafeActive(false);
            _container.DurabilityGO.SetSafeActive(false);
            _container.RadiationGO.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4a12084
        protected override SingleRewardInfo GetRewardInfo()
        {
            return _rewardInfo;
        }

        // PORTED_RVA: 0x4a1208c
        protected override void ShowTooltip()
        {
            Transform transform = _container.StackGuiClickController.transform;
            Vector3 position = transform.position;
            Vector3 offset = Vector3.up * ((RectTransform)transform).rect.height * 0.5f;
            _manager.ModelView.TooltipModelView.ShowRewardTooltip(_rewardInfo, position, offset);
        }
    }
}
