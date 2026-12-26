// PORTED_CLASS: Assets.Core.Models.CodeLocations.CodeLocationTsReward
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.CodeLocations
{
    public class CodeLocationTsReward : Reward
    {
        private readonly string _codeLocation;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x5e3781c
        public CodeLocationTsReward(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _codeLocation = descrNode.GetString("code_location", "");
            _amount = BuildTypedDescription<IAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x5e3790c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((Player)entity).GlobalMapMovement.CodeLocationsCollection.Dictionary[_codeLocation].SetLastEnterTs(_amount.Generate(entity, arguments));
            return new EmptyRewardResult(Type);
        }
    }
}
