// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetLastHitCharacterAsTargetReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetLastHitCharacterAsTargetReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly HashSet<string> _keepTargetAvatars;
        private readonly bool _cancelActionWhenChanged;

        // PORTED_RVA: 0x472488c
        public SetLastHitCharacterAsTargetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _keepTargetAvatars = descrNode.GetHashSetString("keep_target_avatars");
            _cancelActionWhenChanged = descrNode.GetBool("cancel_action_when_changed", false);
        }

        // PORTED_RVA: 0x4724938
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            LocationModel location = character.Context.Location;
            CharacterModel lastHitAggression = CompanionAggression.GetLastHitAggressionCharacter(character);
            if (lastHitAggression != null && location != null)
            {
                string targetIndex = null;
                bool targetPlayer;
                if (lastHitAggression == character.LastHitCharacter)
                {
                    if (!location.Characters.TryGetIndex(lastHitAggression, out targetIndex))
                    {
                        return EmptyRewardResult.Instance;
                    }
                    targetPlayer = false;
                }
                else if (lastHitAggression == character.Context.Player.Character)
                {
                    targetPlayer = true;
                }
                else
                {
                    if (!location.Characters.TryGetIndex(lastHitAggression, out targetIndex))
                    {
                        return EmptyRewardResult.Instance;
                    }
                    targetPlayer = false;
                }

                if (_keepTargetAvatars.Count > 0 && !character.TargetPlayer && character.TargetIndex != null)
                {
                    CharacterModel currentTarget = location.Characters.GetItem(character.TargetIndex);
                    if (currentTarget != null && _keepTargetAvatars.Contains(currentTarget.AvatarDescription.Id))
                    {
                        return EmptyRewardResult.Instance;
                    }
                }

                bool targetChanged;
                if (targetPlayer)
                {
                    targetChanged = !character.TargetPlayer;
                    character.SetPlayerTarget();
                }
                else
                {
                    targetChanged = character.TargetPlayer || character.TargetIndex != targetIndex;
                    character.SetTarget(targetIndex);
                }

                if (_cancelActionWhenChanged && targetChanged)
                {
                    IStates states = character.Get<IStates>("states");
                    if (!states["attacking"].Activated)
                    {
                        states.Activate("cancel_action");
                    }
                }
            }

            return EmptyRewardResult.Instance;
        }
    }
}
