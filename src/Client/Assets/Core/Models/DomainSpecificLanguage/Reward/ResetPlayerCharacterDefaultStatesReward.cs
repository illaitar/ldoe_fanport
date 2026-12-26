// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetPlayerCharacterDefaultStatesReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetPlayerCharacterDefaultStatesReward : Reward
    {
        private readonly IDictionary<string, bool> _states;

        // PORTED_RVA: 0x4718730
        public ResetPlayerCharacterDefaultStatesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _states = new Dictionary<string, bool>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("states"))
            {
                _states[pair.Key] = bool.Parse(pair.Value.ToString());
            }
        }

        // PORTED_RVA: 0x4718b48
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IStates states = entity.Get<IStates>("states");
            foreach (KeyValuePair<string, bool> pair in _states)
            {
                if (pair.Value)
                {
                    states.Activate(pair.Key);
                }
                else
                {
                    states.Deactivate(pair.Key);
                }
            }

            return EmptyRewardResult.Instance;
        }
    }
}
