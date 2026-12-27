// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LiveOpsEventResourceReward
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LiveOpsEvent;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class LiveOpsEventResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        public enum OperationType
        {
            Set = 0,
            Add = 1,
        }

        // PORTED_RVA: 0x46ff7fc
        public string Model { get; }

        // PORTED_RVA: 0x46ff804
        public string ResourceId { get; }

        // PORTED_RVA: 0x46ff80c
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46ff814
        public OperationType Operation { get; }

        // PORTED_RVA: 0x46ff81c
        public LiveOpsEventResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
            ResourceId = descrNode.GetString("resource", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            Operation = descrNode.GetEnum<OperationType>("operation", OperationType.Set).AssertIsTrue("Operation is not specified for '{0}' reward", "live_ops_event_resource");
        }

        // PORTED_RVA: 0x46ffa9c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LiveOpsEventModel model = entity.Context.Player.EventModelStorage.GetModel<LiveOpsEventModel>(Model);
            double amount = Amount.Generate(entity, arguments);
            IResource resource = model.Resources[ResourceId];
            if (Operation == OperationType.Set)
            {
                resource.SetAmount(amount);
            }
            else
            {
                resource.AddAmount(amount);
            }
            LiveOpsEventRewardResult result = new LiveOpsEventRewardResult(Type, ResourceId, amount);
            result.SetViewId(ViewId);
            return result;
        }

        // PORTED_RVA: 0x46ffdb4
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return Amount.Generate(entity, arguments);
        }
    }
}
