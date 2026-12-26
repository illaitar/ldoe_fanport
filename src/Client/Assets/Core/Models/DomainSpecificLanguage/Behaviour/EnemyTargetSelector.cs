// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.EnemyTargetSelector
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class EnemyTargetSelector : TargetSelector<EnemyTargetSelectorDescription>
    {
        // PORTED_RVA: 0x4679200
        public EnemyTargetSelector(EnemyTargetSelectorDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x4679258
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
            if (Target != null && Target.Stats["health"].GetAmount() > 0.0)
            {
                return;
            }

            float minSqrDistance = float.PositiveInfinity;
            CharacterModel closest = null;
            foreach (CharacterModel candidate in location.Characters.Append(player.Character))
            {
                if (candidate == character)
                {
                    continue;
                }

                if (!Description.AvatarsDetect.Contains(candidate.AvatarDescription.Id))
                {
                    continue;
                }

                if (candidate.Stats["health"].GetAmount() <= 0.0)
                {
                    continue;
                }

                float sqrDistance = (character.Position - candidate.Position).sqrMagnitude;
                if (sqrDistance < minSqrDistance)
                {
                    minSqrDistance = sqrDistance;
                    closest = candidate;
                }
            }

            _target = closest;
        }
    }
}
