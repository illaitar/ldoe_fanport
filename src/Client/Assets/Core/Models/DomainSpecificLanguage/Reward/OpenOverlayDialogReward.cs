// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.OpenOverlayDialogReward
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class OpenOverlayDialogReward : Reward
    {
        private readonly string _dialogId;
        private readonly bool _immediateShow;
        private readonly KeyValuePair<string, object>[] _params;

        // PORTED_RVA: 0x47072b8
        public OpenOverlayDialogReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
            _immediateShow = descrNode.GetBool("immediate_show", false);
            _params = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x47073b8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            DialogParams dialogParams = new DialogParams(_dialogId, RawNodeSnapshot.BuildReadOnlyDictionary(_params));
            if (_immediateShow)
            {
                entity.Context.ModelView.DialogsModel.ShowOverlayDialog(dialogParams);
            }
            else
            {
                entity.Context.ModelView.DialogsModel.ShowOverlayDialogDeferred(dialogParams);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
