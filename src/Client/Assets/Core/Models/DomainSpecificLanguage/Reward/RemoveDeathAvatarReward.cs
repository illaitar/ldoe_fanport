// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveDeathAvatarReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveDeathAvatarReward : Reward
    {
        private readonly HashSet<string> _avatarIds;
        private readonly int _lootableAvatarsCount;

        // PORTED_RVA: 0x4712b6c
        public RemoveDeathAvatarReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatarIds = new HashSet<string>(descrNode.GetStringList("avatar_ids"));
            _lootableAvatarsCount = descrNode.GetInt("lootable_avatars_count", 1000);
        }

        // PORTED_RVA: 0x4712c60
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            Queue<CharacterModel> toRemove = new Queue<CharacterModel>();
            int lootableCount = 0;
            foreach (CharacterModel character in location.Characters)
            {
                if (_avatarIds.Contains(character.AvatarDescription.Id) && character.Stats["health"].GetAmount() <= 0.0)
                {
                    if (character.Inventories.IsEmpty())
                    {
                        toRemove.Enqueue(character);
                    }
                    else
                    {
                        if (lootableCount > _lootableAvatarsCount)
                        {
                            toRemove.Enqueue(character);
                        }

                        lootableCount++;
                    }
                }
            }

            while (toRemove.Count > 0)
            {
                location.Characters.TryRemoveAvatar(toRemove.Dequeue());
            }

            return new EmptyRewardResult(Type);
        }
    }
}
