// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ConsumeLocationCoopResourceReward
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Helpers;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;
using Models.Message;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ConsumeLocationCoopResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;

        // PORTED_RVA: 0x46de400
        public string ResourceId => _resource;

        // PORTED_RVA: 0x46de408
        public ConsumeLocationCoopResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x46de498
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InvokeMessage(entity, arguments);
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46de50c
        // PORTED_RVA: 0x46de5d8
        // PORTED_RVA: 0x46df00c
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
            GetResourceCausedByCoopLimitMessage message = new GetResourceCausedByCoopLimitMessage(
                entity.Context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id,
                _resource,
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

        // PORTED_RVA: 0x46de5d0
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }
    }
}
