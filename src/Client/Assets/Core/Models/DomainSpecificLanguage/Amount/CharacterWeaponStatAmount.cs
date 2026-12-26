// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CharacterWeaponStatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CharacterWeaponStatAmount : Amount
    {
        private readonly string _statAmount;

        // PORTED_RVA: 0x47cbedc
        public CharacterWeaponStatAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _statAmount = descrNode.GetString("stat_amount", string.Empty);
        }

        // PORTED_RVA: 0x47cbf68
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            CharacterModel characterModel = (CharacterModel)entity;
            return entity.Context.References.WeaponStatAmounts[_statAmount].Generate(entity.Context.Player, characterModel.Weapon, characterModel.WeaponStack, arguments);
        }
    }
}
