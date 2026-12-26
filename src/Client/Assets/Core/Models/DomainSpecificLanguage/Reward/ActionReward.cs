// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ActionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ActionReward : Reward
    {
        private readonly string _action;

        // PORTED_RVA: 0x46cfe74
        public ActionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _action = descrNode.GetString("action", "");
        }

        // PORTED_RVA: 0x46cff04
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.References.Actions[_action].Make(entity);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d00a4
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_action))
            {
                logFunc(this, "action field is empty");
                return false;
            }
            if (!references.Actions.ContainsKey(_action))
            {
                logFunc(this, "Action " + _action + " doesn't exist");
                return false;
            }
            return true;
        }
    }
}
