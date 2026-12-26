// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ImpactAreaLocationAction
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ImpactAreaLocationAction : TickLocationAction<ImpactAreaLocationActionDescription>
    {
        private readonly Descriptions<CharacterImpactDescription> _impactsDescription;

        public CharacterModel Owner
        {
            // PORTED_RVA: 0x45671f0
            get;
        }

        // PORTED_RVA: 0x45671f8
        public ImpactAreaLocationAction(ImpactAreaLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Owner = (CharacterModel)owner;
            _impactsDescription = _context.References.CharacterImpacts.Impacts;
        }

        // PORTED_RVA: 0x45672f0
        protected override void Tick()
        {
            foreach (CharacterModel character in GetCharactersForImpact())
            {
                double amountModifier = Description.DistanceFalloff
                    ? Math.Max(0.0, 1.0 - (Owner.Position - character.Position).magnitude / Description.Distance)
                    : 1.0;

                foreach (string impactId in Description.Impacts)
                {
                    _impactsDescription[impactId].Apply(character, Owner, amountModifier);
                }
            }
        }

        // PORTED_RVA: 0x4567848
        private IEnumerable<CharacterModel> GetCharactersForImpact()
        {
            return Description.CharacterFilter
                .GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel))
                .Where(CheckTarget);
        }

        // PORTED_RVA: 0x456799c
        private bool CheckTarget(CharacterModel character)
        {
            if (character.IsDead)
            {
                return false;
            }

            if (Owner == character && !Description.IncludeOwner)
            {
                return false;
            }

            return (Owner.Position - character.Position).sqrMagnitude <= Description.SqrDistance;
        }

        // PORTED_RVA: 0x4567a94
        protected override bool CheckComplete()
        {
            if (!Description.IgnoreOwnerDeath && Owner.IsDead)
            {
                return true;
            }

            if (!Description.StopOnlyOnOwnerDeath)
            {
                return _elapsedTime > Description.Time;
            }

            return false;
        }
    }
}
