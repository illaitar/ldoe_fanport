// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.ClosestEnemyTargetSelector
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class ClosestEnemyTargetSelector : TargetSelector<ClosestEnemyTargetSelectorDescription>
    {
        // PORTED_RVA: 0x46783e4
        public ClosestEnemyTargetSelector(ClosestEnemyTargetSelectorDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467843c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
            float minSqrDistance = float.PositiveInfinity;
            CharacterModel closest = null;
            foreach (CharacterModel candidate in location.Characters.Append(player.Character))
            {
                if (candidate == character)
                {
                    continue;
                }

                if (!Description.AvatarsDetect.Contains(candidate.AvatarDescription.Id) && !Description.AllAvatars)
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
