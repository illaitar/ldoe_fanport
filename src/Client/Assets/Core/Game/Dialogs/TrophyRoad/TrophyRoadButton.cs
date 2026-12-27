// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class TrophyRoadButton : UiPushButtonController
    {
        private const int NoneState = 0;
        private const int CounterState = 1;
        private const int NewState = 2;
        private const string DialogId = "new_trophy_road_dialog";
        private TrophyRoadButtonContainer _container;
        private ITrophyRoadModel _model;
        private string _currentChapterId;

        // PORTED_RVA: 0x4df04f0
        public override string InputActionId => "General/TrophyRoad";

        // PORTED_RVA: 0x4df0668
        public override string KeyId => "acts_and_bunkers_button";

        // PORTED_RVA: 0x4df0530
        protected override void OnDown(PointerEventData eventData)
        {
            base.OnDown(eventData);
            if (eventData == null)
            {
                OnClick();
            }
        }

        // PORTED_RVA: 0x4df06a8
        protected override void OnInit()
        {
            _container = (TrophyRoadButtonContainer)Container;
            _model = Manager.Player.TrophyRoad;
            _currentChapterId = GetCurrentChapterId();
            UpdateNotify();
            Attach();
            _buttonViewModel = null;
        }

        // PORTED_RVA: 0x4df07bc
        private void UpdateCurrentChapterId()
        {
            _currentChapterId = GetCurrentChapterId();
        }

        // PORTED_RVA: 0x4df0d54
        private string GetCurrentChapterId()
        {
            foreach (ITrophyRoadChapter chapter in _model.AllChapters)
            {
                if (chapter.InProgress)
                {
                    return chapter.Description.Id;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x4df0568
        private void OnClick()
        {
            UpdateNotify();
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(DialogId));
        }

        // PORTED_RVA: 0x4df07dc
        private void UpdateNotify()
        {
            UpdateNotificationState();
            UpdateAnimation();
            UpdateCurrentChapterId();
        }

        // PORTED_RVA: 0x4df13ac
        private void UpdateAnimation()
        {
            _container.AnimationGo.SetSafeActive(EnableStatusListener.Enabled && CheckNewChapter());
        }

        // PORTED_RVA: 0x4df118c
        private void UpdateNotificationState()
        {
            int count = _model.GetUnclaimedUnlockedRewardsCount(Manager);
            _container.NotifyText.text = count.ToString();
            bool hasNewSections = _model.HasNewSections.Value;
            int state = hasNewSections ? NewState : (count > 0 ? CounterState : NoneState);
            _container.NotificationStateGroup.State = state;
            _container.NotifyGo.SetSafeActive(count > 0 && !hasNewSections);
        }

        // PORTED_RVA: 0x4df1414
        private bool CheckNewChapter()
        {
            return !_currentChapterId.Equals(GetCurrentChapterId());
        }

        // PORTED_RVA: 0x4df1438
        private void OnPremiumStateChanged()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4df143c
        private void OnModelChapterCompleted()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4df1440
        private void OnPartModelChanged()
        {
            UpdateNotificationState();
        }

        // PORTED_RVA: 0x4df1444
        private void OnEnableStatusChanged(bool obj)
        {
            UpdateAnimation();
            UpdateNotificationState();
        }

        // PORTED_RVA: 0x4df145c
        private void OnSyncRewardsChanged()
        {
            UpdateNotificationState();
        }

        // PORTED_RVA: 0x4df1460
        private void OnSectionStateChanged()
        {
            UpdateNotificationState();
        }

        // PORTED_RVA: 0x4df1464
        private void OnHasNewSectionsChanged(bool oldValue, bool newValue)
        {
            UpdateNotificationState();
        }

        // PORTED_RVA: 0x4df080c
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnClick);
            _model.ChapterCompleted += OnModelChapterCompleted;
            _model.PremiumStateChanged += OnPremiumStateChanged;
            _model.SyncRewardsChanged += OnSyncRewardsChanged;
            EnableStatusListener.OnEnableChanged += OnEnableStatusChanged;
            _model.HasNewSections.Changed += OnHasNewSectionsChanged;
            _model.PartChanged += OnPartModelChanged;
            _model.SectionStateChanged += OnSectionStateChanged;
        }

        // PORTED_RVA: 0x4df1468
        private void Detach()
        {
            if (_container != null)
            {
                _container.Button.onClick.RemoveListener(OnClick);
            }
            if (_model == null)
            {
                return;
            }
            _model.ChapterCompleted -= OnModelChapterCompleted;
            _model.PremiumStateChanged -= OnPremiumStateChanged;
            _model.SyncRewardsChanged -= OnSyncRewardsChanged;
            EnableStatusListener.OnEnableChanged -= OnEnableStatusChanged;
            _model.HasNewSections.Changed -= OnHasNewSectionsChanged;
            _model.PartChanged -= OnPartModelChanged;
            _model.SectionStateChanged -= OnSectionStateChanged;
        }

        // PORTED_RVA: 0x4df1a04
        public void DetachLongLivedSubscriptions()
        {
            Detach();
            _buttonViewModel = null;
        }

        // PORTED_RVA: 0x4df1a24
        private void OnDestroy()
        {
            Detach();
            _buttonViewModel = null;
        }

        // PORTED_RVA: 0x4df1a44
        protected override void OnDispose()
        {
            Detach();
            _buttonViewModel = null;
        }

        // PORTED_RVA: 0x4df1a64
        public TrophyRoadButton()
        {
        }
    }
}
