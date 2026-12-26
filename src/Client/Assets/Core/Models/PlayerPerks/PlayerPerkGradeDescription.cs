// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkGradeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources.DynamicResource;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkGradeDescription
    {
        private readonly DynamicResourceModifierDescription _dynamicResourceModifier;

        // PORTED_RVA: 0x5c96500
        public IReward Reward { get; }

        // PORTED_RVA: 0x5c96508
        public IAmount CooldownAmount { get; }

        // PORTED_RVA: 0x5c96510
        public IPrice UsePrice { get; }

        // PORTED_RVA: 0x5c96518
        public IReward UseReward { get; }

        // PORTED_RVA: 0x5c96520
        public IReward PostUseReward { get; }

        // PORTED_RVA: 0x5c96528
        public string DynamicResource => _dynamicResourceModifier.Resource;

        // PORTED_RVA: 0x5c96540
        public DynamicResourceModifier DynamicResourceModifier => new DynamicResourceModifier(_dynamicResourceModifier.ModifierType, _dynamicResourceModifier.ModifierAmount, _dynamicResourceModifier.HiddenInUi);

        // PORTED_RVA: 0x5c94480
        public PlayerPerkGradeDescription(IDictionary<string, object> descrNode)
        {
            Reward = Description.Description.BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            CooldownAmount = Description.Description.BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("cooldown", 0f) });
            UsePrice = Description.Description.BuildTypedDescription<IPrice>(descrNode.TryGetNode("use_price"));
            UseReward = Description.Description.BuildTypedDescription<IReward>(descrNode.TryGetNode("use_reward"));
            PostUseReward = Description.Description.BuildTypedDescription<IReward>(descrNode.TryGetNode("post_use_reward"));
            _dynamicResourceModifier = new DynamicResourceModifierDescription(descrNode.TryGetNode("modified_dynamic_resource"));
        }
    }
}
