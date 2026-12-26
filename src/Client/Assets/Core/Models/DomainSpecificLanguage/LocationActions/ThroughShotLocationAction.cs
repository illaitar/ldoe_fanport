// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ThroughShotLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ThroughShotLocationAction : WeaponPerkAttackLocationAction
    {
        public UpdateProperty<List<CharacterModel>> Targets
        {
            // PORTED_RVA: 0x45b6fd0
            get;
            // PORTED_RVA: 0x45b6fd8
            private set;
        }

        // PORTED_RVA: 0x45b6fe8
        public ThroughShotLocationAction(ThroughShotLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            Targets = new UpdateProperty<List<CharacterModel>>(null);
        }

        // PORTED_RVA: 0x45b70a4
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            List<CharacterModel> targets = Targets.Value;
            for (int i = 0; i < targets.Count; i++)
            {
                HitTargetBehaviour(targets[i], sourcePosition, weaponDescription, hitState, HasCritical(), true);
                ApplyAttackActionsToTarget(targets[i]);
            }

            Complete();
        }
    }
}
