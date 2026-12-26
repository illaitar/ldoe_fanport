// PORTED_CLASS: Client.UI.Common.QuestView.BestiaryQuestViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using Client.Models.Bestiary;
using Client.UI.Common.StringFormatter;

namespace Client.UI.Common.QuestView
{
    public sealed class BestiaryQuestViewController : QuestViewController<BestiaryQuestView>
    {
        private readonly IBestiaryPageModel _model;
        private readonly string _takeRewardSound;

        // PORTED_RVA: 0x4a15e94
        public BestiaryQuestViewController(
            GameManager manager,
            BestiaryQuestView questView,
            IQuestInfo questInfo,
            IStringFormatter questNameFormatter,
            IRewardInfo rewardInfo,
            IBestiaryPageModel model,
            string takeRewardSound)
            : base(manager, questView, questInfo, questNameFormatter, rewardInfo)
        {
            _model = model;
            _takeRewardSound = takeRewardSound;
        }

        // PORTED_RVA: 0x4a15f4c
        protected override void OnActivate()
        {
            base.OnActivate();
            _questView.SetUIId(_questInfo.Id);
            _questView.RewardClicked += OnRewardClicked;
            _questView.PinClicked += OnPinClicked;
            _model.PageChanged += OnModelChanged;
        }

        // PORTED_RVA: 0x4a16174
        public override void UpdateView()
        {
            base.UpdateView();
            _questView.SetPinned(_questInfo.IsPinnedByPlayer);
        }

        // PORTED_RVA: 0x4a1625c
        protected override void DrawQuest()
        {
        }

        // PORTED_RVA: 0x4a16260
        protected override void SetState()
        {
            if (_model.IsAwarded(_questInfo.Id))
            {
                _questView.SetState(2);
            }
            else if (_questInfo.IsCompleted)
            {
                _questView.SetState(1);
            }
            else
            {
                _questView.SetState(0);
            }
        }

        // PORTED_RVA: 0x4a16470
        private void OnRewardClicked()
        {
            if (_model.TryAwardQuestReward(_questInfo.Id, _manager))
            {
                _manager.SoundManager.PlaySound(_takeRewardSound);
            }
        }

        // PORTED_RVA: 0x4a165d0
        private void OnPinClicked()
        {
            _model.PinBestiaryQuest(_manager, _questInfo.Id);
        }

        // PORTED_RVA: 0x4a166f8
        private void OnModelChanged()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4a16708
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            _questView.RewardClicked -= OnRewardClicked;
            _questView.PinClicked -= OnPinClicked;
            _model.PageChanged -= OnModelChanged;
        }
    }
}
