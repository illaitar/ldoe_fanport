// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ConsumeLocationCoopScoreReward
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Helpers;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;
using Models.Message.Ratings;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ConsumeLocationCoopScoreReward : Reward
    {
        // PORTED_RVA: 0x46df018
        public ConsumeLocationCoopScoreReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46df020
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InvokeMessage(entity, arguments);
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46df084
        // PORTED_RVA: 0x46df12c
        // PORTED_RVA: 0x46dfb48
        private async void InvokeMessage(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Context.Player.GlobalMapMovement.IsInsideLocation)
            {
                return;
            }
            if (GameManager.Instance?.RequestManager?.BtlConnection?.UdpHost?.UdpUserWrapper == null)
            {
                return;
            }
            int attempt = 0;
            string version = Guid.NewGuid().ToString();
            ClientToUserLocationAddCoopScoreMessage message = new ClientToUserLocationAddCoopScoreMessage(
                entity.Context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id,
                version);
            bool retry;
            do
            {
                IEither<IValue, IValue> result = await CoopSyncHelper.SendMessage(GameManager.Instance, message, CoopSyncHelper.MessageTarget.User);
                retry = !result.IsRight && NetworkExtensions.IsRetriableError(result.AsLeft.AsString(string.Empty));
                int delayMs = Consts.ExponentialBackoff[Math.Min(attempt, Consts.ExponentialBackoff.Length - 1)];
                attempt++;
                if (retry)
                {
                    await AsyncExtensions.WaitForDelay(TimeSpan.FromMilliseconds(delayMs));
                }
            }
            while (retry);
        }
    }
}
