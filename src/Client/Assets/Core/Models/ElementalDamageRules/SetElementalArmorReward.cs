// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.SetElementalArmorReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class SetElementalArmorReward : Reward
    {
        private readonly string _armor;

        // PORTED_RVA: 0x5e2b1f4
        public SetElementalArmorReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _armor = descrNode.GetString("armor", string.Empty);
        }

        // PORTED_RVA: 0x5e2b284
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel character)
            {
                character.SetArmor(_armor, EmptyRaw.Default, true);
            }
            return EmptyRewardResult.Instance;
        }
    }
}
