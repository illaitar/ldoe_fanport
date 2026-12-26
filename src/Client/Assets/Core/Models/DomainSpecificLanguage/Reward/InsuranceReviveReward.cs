// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.InsuranceReviveReward
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class InsuranceReviveReward : Reward
    {
        // PORTED_RVA: 0x46f8a54
        public InsuranceReviveReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f8a58
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            OnAwardAsync(entity, arguments);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46f8aec
        protected override async IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = GetLocation(arguments);
            if (location == null)
            {
                return EmptyRewardResult.Instance;
            }
            Player player = entity.Context.Player;
            CharacterModel character = player.Character ?? player.LastDeadCharacter;
            player.ChangeCharacter(character);
            character.Effects.ClearAllEffects();
            LimitedResource health = character.Stats.Get<LimitedResource>("health");
            health.SetDecreaseAmount(0.0);
            health.SetAmount(health.Maximum);
            player.UnsetRevive();
            player.ClearReviveStash();
            player.LastDeadCharacter.UnsetMakeDrop();
            character.ResetCreateTs();
            await AsyncExtensions.WaitForConditionAsync(() => entity.Context.Player.Stash.HasCorpses(location.Id));
            entity.Context.Player.Stash.Clear(location.Id);
            location.Characters.TryRemoveAllCharactersWithAvatar("player");
            location.StopOnLeave();
            entity.Context.Player.GlobalMapMovement.SetLocationToHome();
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46f8bec
        private LocationModel GetLocation(IArguments arguments)
        {
            if (arguments != null && arguments.ContainsKey("location"))
            {
                return arguments.GetEntity("location") as LocationModel;
            }
            return null;
        }
    }
}
