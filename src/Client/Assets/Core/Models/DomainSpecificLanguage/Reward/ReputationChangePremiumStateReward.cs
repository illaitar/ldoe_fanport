// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ReputationChangePremiumStateReward
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ReputationChangePremiumStateReward : Reward
    {
        private string _reputationId;
        private bool _state;

        // PORTED_RVA: 0x4716bc0
        public ReputationChangePremiumStateReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reputationId = descrNode.GetString("reputation_id", "");
            _state = descrNode.GetBool("state", false);
        }

        // PORTED_RVA: 0x4716c88
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ReputationModel model = entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(_reputationId);
            if (_state)
            {
                model.ActivatePremium();
            }
            else
            {
                model.DeactivatePremium();
            }

            return EmptyRewardResult.Instance;
        }
    }
}
