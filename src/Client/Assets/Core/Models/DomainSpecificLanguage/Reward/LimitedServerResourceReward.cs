// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LimitedServerResourceReward
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class LimitedServerResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _rewardType;
        private readonly string _serverResourcePair;
        private readonly string _analyticSource;
        private readonly string _analyticSourceSpecific;
        private static readonly IEither<IValue, IValue> _network = new Left<IValue, IValue>(new StringValue("network"));

        // PORTED_RVA: 0x46fe038
        public string ResourceId => ServerResource;

        // PORTED_RVA: 0x46fe040
        public string ServerResource { get; }

        // PORTED_RVA: 0x46fe048
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46fe050
        public LimitedServerResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _rewardType = descrNode.GetString("reward_type", string.Empty);
            _serverResourcePair = descrNode.GetString("server_resource_pair", string.Empty);
            ServerResource = descrNode.GetString("server_resource", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            _analyticSource = descrNode.GetString("analytic_source", string.Empty);
            _analyticSourceSpecific = descrNode.GetString("analytic_source_specific", string.Empty);
        }

        // PORTED_RVA: 0x46fe2ec
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            throw new NotSupportedException("LimitedServerResourceReward не может быть вызван как обычный ревард - ему нужен асинхронный контекст");
        }

        // PORTED_RVA: 0x46fe338
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return InnerAwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x46fe33c
        private async IAwaiter<IRewardResult> InnerAwardAsync(IEntity entity, IArguments arguments = null)
        {
            string limitType = _rewardType == "free" ? "expiring" : "static";
            IEither<IValue, IValue> fallbackError = (arguments != null && arguments.GetBool("ignore_network_errors", false))
                ? global::Models.Extensions.ValueExtensions.Consts.EmptyRight
                : _network;
            int attemptsLeft = 5;
            bool shouldRetry;
            do
            {
                Player player = entity.Context.Player;
                int amount = (int)Amount.Generate(entity, arguments);
                GetLimitedResourceCommand command = new GetLimitedResourceCommand(player, limitType, amount, _serverResourcePair, _analyticSource, _analyticSourceSpecific);
                (IEither<IValue, IValue> result, bool needRetry) = await entity.Context.Player.ServerCommandModel.AddAction(command);
                if (result.IsRight)
                {
                    return new EmptyRewardResult(Type, result);
                }
                if (result.IsLeft && needRetry)
                {
                    CrashlyticsManager.LogCustom("[limited_server_resource] Fail consume resource " + ServerResource + " with pair " + _serverResourcePair + " for client reason '" + result.ToString() + "'");
                    return new EmptyRewardResult(Type, fallbackError);
                }
                CrashlyticsManager.LogCustom(string.Format("[limited_server_resource] Fail consume resource {0} with pair {1} for non-client reason '{2}'. Attempt {3}", ServerResource, _serverResourcePair, result.AsLeft.ToString(), 5 - attemptsLeft));
                attemptsLeft--;
                shouldRetry = attemptsLeft > 0;
                await Task.Delay(100).ContinueInMainThread();
            }
            while (shouldRetry);
            return new EmptyRewardResult(Type, fallbackError);
        }

        // PORTED_RVA: 0x46fe43c
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return Amount.Generate(entity, arguments);
        }
    }
}
