// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.CharacterImpactDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.CharacterImpacts
{
    public sealed class CharacterImpactDescription : Description.Description, ICharacterImpactDescription
    {
        private readonly string _statId;
        private readonly IAmount _amount;
        private readonly List<string> _modifiers;
        private readonly HashSet<string> _avatarFilter;
        private readonly bool _inclusive;
        private readonly IReward _impactReward;

        // PORTED_RVA: 0x5e5c880
        public CharacterImpactDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _statId = descrNode.GetString("stat", string.Empty);
            _amount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("amount", 0) });
            _modifiers = descrNode.GetStringList("modifiers");
            _avatarFilter = descrNode.GetHashSetString("avatar_filter");
            _inclusive = descrNode.GetBool("inclusive", false);
            _impactReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("impact_reward"));
        }

        // PORTED_RVA: 0x5e5cafc
        public void Apply(CharacterModel target, CharacterModel owner, double amountModifier = 1d)
        {
            if (target.IsDead || !CheckFilter(target))
            {
                return;
            }
            Descriptions<ICharacterImpactModifierDescription> modifiers = target.Context.References.CharacterImpacts.Modifiers;
            double amount = _amount.Generate(owner ?? target, null);
            foreach (ICharacterImpactModifierDescription modifier in _modifiers.Select(modifierId => modifiers[modifierId]))
            {
                amount = modifier.ApplyModifier(amount, target, null);
            }
            amount *= amountModifier;
            if (amount > 0.0 && !string.IsNullOrEmpty(_statId))
            {
                target.StatsBehaviours.TrySetOwnerArgument(owner);
                IResource stat = target.Stats[_statId];
                double current = stat.GetAmount();
                double next = Math.Max(0.0, amount + current);
                if (!Mathf.Approximately((float)next, (float)current))
                {
                    stat.SetAmount(next);
                }
                target.NotifyImpactApplied(Id, (float)amount);
            }
            _impactReward.Award(target, target.Context.Arguments);
        }

        // PORTED_RVA: 0x5e5d2b8
        private bool CheckFilter(CharacterModel character)
        {
            if (_avatarFilter.Count == 0)
            {
                return true;
            }
            return _avatarFilter.Contains(character.AvatarDescription.Id) == _inclusive;
        }
    }
}
