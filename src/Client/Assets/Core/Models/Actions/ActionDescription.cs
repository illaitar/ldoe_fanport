// PORTED_CLASS: Assets.Core.Models.Actions.ActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Actions
{
    public class ActionDescription : TypedDescription, IActionDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5f65c64
        private static readonly IRewardResult _pricePayFail = new EmptyRewardResult("", new Left<IValue, IValue>(new StringValue("Price pay fail")));

        // PORTED_RVA: 0x5f65458
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5f65460
        public IPrice Price { get; }

        // PORTED_RVA: 0x5f65468
        public IReward Reward { get; }

        // PORTED_RVA: 0x5f65470
        public ActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> requirementNode = descrNode.TryGetNode("requirement");
            IDictionary<string, object> priceNode = descrNode.TryGetNode("price");
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            Requirement = FactoryManager.Factory.Build<IRequirement>(requirementNode.GetString("type"), requirementNode);
            Price = FactoryManager.Factory.Build<IPrice>(priceNode.GetString("type"), priceNode);
            Reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type"), rewardNode);
        }

        // PORTED_RVA: 0x5f65808
        public bool Check(IEntity entity, IArguments arguments = null)
        {
            if (Requirement.Check(entity, arguments))
            {
                return Price.Check(entity, arguments);
            }
            return false;
        }

        // PORTED_RVA: 0x5f6595c
        public void Make(IEntity entity, IArguments arguments = null)
        {
            if (Price.IsAsync)
            {
                _ = MakeAsync(entity, arguments);
                return;
            }
            Price.Pay(entity, arguments);
            Reward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x5f65b1c
        // PORTED_RVA: 0x5f65d9c
        // PORTED_RVA: 0x5f668bc
        public async IAwaiter<ValueTuple<bool, IRewardResult>> MakeAsync(IEntity entity, IArguments arguments = null)
        {
            ILocalCommand command = await OnBeforePay(entity, arguments);
            if (Price.IsAsync)
            {
                if (!(await Price.PayAsync(entity, arguments)).Success)
                {
                    OnAfterPay(entity, arguments, command);
                    return (false, _pricePayFail);
                }
            }
            else
            {
                Price.Pay(entity, arguments);
            }
            OnAfterPay(entity, arguments, command);
            IRewardResult rewardResult = await Reward.AwardAsync(entity, arguments);
            return (true, rewardResult);
        }

        // PORTED_RVA: 0x5f65c1c
        protected virtual void OnAfterPay(IEntity entity, IArguments arguments, ILocalCommand localCommand)
        {
        }

        // PORTED_RVA: 0x5f65c20
        protected virtual IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            return CompletedAwaiter.Of<ILocalCommand>(null);
        }
    }
}
