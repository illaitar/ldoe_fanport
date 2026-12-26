// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActRewardCell
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ActRewardCell : ControllerBase
    {
        [SerializeField]
        private RewardCell _cell;
        [SerializeField]
        private CustomText _rewardName;
        [SerializeField]
        private StateGroup _state;
        private GameManager _manager;
        private ActRewardDescription _description;
        private SingleRewardInfo _info;
        private IRequirement _premiumUnlockRequirement;

        // PORTED_RVA: 0x52d69f0
        public void Draw(GameManager manager, ActRewardDescription description, IRequirement premiumUnlockRequirement)
        {
            _manager = manager;
            _description = description;
            _premiumUnlockRequirement = premiumUnlockRequirement;
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(_description.Reward.Type, new object[] { _manager, _description.Reward });
            _info = global::RewardInfoCalculator.GetInfo(rewardInfo, false).FirstOrDefault();
            _cell.Dispose();
            _cell.Init(_manager, _info);
            _cell.Draw();
            _rewardName.text = LocalizationManager.GetTranslation(_info.Name);
            _state.State = CalcState();
        }

        // PORTED_RVA: 0x52d6ee4
        public void UpdateCalcState()
        {
            _state.State = CalcState();
        }

        // PORTED_RVA: 0x52d78bc
        private int CalcState()
        {
            if (_description.ReceivedRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return 1;
            }

            if (!_description.IsPremiumReward)
            {
                return 0;
            }

            return _premiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments) ? 3 : 2;
        }

        // PORTED_RVA: 0x52d6d14
        public void Hide()
        {
            _cell.Hide();
        }

        // PORTED_RVA: 0x52d7a80
        public override void Dispose()
        {
            _cell.Dispose();
        }

        // PORTED_RVA: 0x52d7a9c
        public ActRewardCell()
        {
        }
    }
}
