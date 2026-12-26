// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.OpenMessageNotifyDialogReward
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class OpenMessageNotifyDialogReward : Reward
    {
        private readonly string _header;
        private readonly string _description;

        // PORTED_RVA: 0x4707068
        public OpenMessageNotifyDialogReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _header = descrNode.GetString("header", "");
            _description = descrNode.GetString("description", "");
        }

        // PORTED_RVA: 0x4707134
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ShowMessageNotifyDialog dialog = entity.Context.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            if (dialog != null)
            {
                dialog.SetTerm(_header, _description);
                dialog.Show();
            }

            return EmptyRewardResult.Instance;
        }
    }
}
