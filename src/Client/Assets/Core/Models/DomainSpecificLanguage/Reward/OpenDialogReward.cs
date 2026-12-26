// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.OpenDialogReward
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class OpenDialogReward : Reward
    {
        private readonly string _dialogId;
        private readonly bool _immediateShow;
        private readonly KeyValuePair<string, object>[] _params;

        // PORTED_RVA: 0x4706c2c
        public OpenDialogReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
            _immediateShow = descrNode.GetBool("immediate_show", false);
            _params = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x4706d2c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            DialogParams dialogParams = new DialogParams(_dialogId, RawNodeSnapshot.BuildReadOnlyDictionary(_params));
            if (_immediateShow)
            {
                entity.Context.ModelView.DialogsModel.ShowDialogAsync(dialogParams);
            }
            else
            {
                entity.Context.ModelView.DialogsModel.ShowDialogDeferred(dialogParams);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
