// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards.VirtualReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards
{
    public sealed class VirtualReward : Reward
    {
        // PORTED_RVA: 0x473986c
        public string Id { get; }

        // PORTED_RVA: 0x4739874
        public VirtualReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x4739904
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return new VirtualRewardResult(Type, Id, ViewId);
        }

        // PORTED_RVA: 0x47399bc
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool exists = references.VirtualRewardViews.ContainsKey(Id);
            if (!exists)
            {
                logFunc(this, "Virtual reward '" + Id + "' doesn't exist in virtual_rewards_view");
            }
            return exists;
        }
    }
}
