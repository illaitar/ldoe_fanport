// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.DisableElementalArmorReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class DisableElementalArmorReward : Reward
    {
        private string _armorId;

        // PORTED_RVA: 0x5e29528
        public DisableElementalArmorReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _armorId = descrNode.GetString("armor_id", string.Empty);
        }

        // PORTED_RVA: 0x5e295b8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<ModelProperty<IElementalArmorModel>>("elemental_armor").Value.Disable(_armorId);
            return EmptyRewardResult.Instance;
        }
    }
}
