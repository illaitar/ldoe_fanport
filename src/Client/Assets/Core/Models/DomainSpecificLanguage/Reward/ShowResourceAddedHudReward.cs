// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ShowResourceAddedHudReward
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ShowResourceAddedHudReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly IAmount _amount;
        private readonly string _hudIcon;

        // PORTED_RVA: 0x472b024
        public ShowResourceAddedHudReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            _hudIcon = descrNode.GetString("hud_icon", string.Empty);
        }

        // PORTED_RVA: 0x472b1ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            BattleController battleController = entity.Context.Player.Context.ModelView.ViewContext.SceneController as BattleController;
            if (battleController != null)
            {
                int amount = (int)_amount.Generate(entity, arguments);
                battleController.Characters[entity.Context.Player.Character].ShowQuestHud(string.Format("+{0}", amount), _hudIcon);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
