// PORTED_CLASS: Assets.Core.Game.Dialogs.WinFailBattler.WinFailBattlerDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.NewMercenaries;
using Assets.Core.Models.NewMercenaries.Battler;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WinFailBattler
{
    public class WinFailBattlerDialog : DialogController
    {
        [SerializeField]
        private WinFailBattlerDialogContainer _container;
        private WinFailBattlerDialogDescription _description;
        private int _state;
        private bool _isWin;
        private bool _nextMissionStarting;
        private BattlerMissionDescription _battlerMissionDescription;
        private IEnumerable<SingleRewardInfo> _rewardInfo;
        private string _nextMission;
        private string _transportId;
        private Dictionary<string, object> _slots;

        public override string DialogId
        {
            // PORTED_RVA: 0x4dac430
            get => "win_fail_battler_dialog";
        }

        // PORTED_RVA: 0x4dac470
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x4dac488
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4dac48c
        protected override void OnShow()
        {
            _container.BackgroundCanvasGroup.alpha = 0f;
            _container.ContentCanvasGroup.alpha = 0f;
            UpdateInfo();
            AwardForEndMission();
            DrawRewards();
            FillText();
            RunAnimationShow();
            Attach();
        }

        // PORTED_RVA: 0x4dad684
        private void Attach()
        {
            _container.LeftButton.onClick.AddListener(OnLeftButtonClicked);
            _container.RightButton.onClick.AddListener(OnRightButtonClicked);
            Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel.Updated += OnBattleModelOnUpdated;
        }

        // PORTED_RVA: 0x4dad9b0
        private void Detach()
        {
            _container.LeftButton.onClick.RemoveListener(OnLeftButtonClicked);
            _container.RightButton.onClick.RemoveListener(OnRightButtonClicked);
            Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel.Updated -= OnBattleModelOnUpdated;
        }

        // PORTED_RVA: 0x4dac504
        private void UpdateInfo()
        {
            ContentView contentView = Manager.References.ContentViews[GetParam<string>("content_view")];
            _description = new WinFailBattlerDialogDescription(string.Empty, contentView.ParamsNode);
            _isWin = GetParam<bool>("is_win", false);
            string missionId = GetParam<string>("mission");
            _battlerMissionDescription = Player.References.BattlerMissions[missionId];
            _nextMission = _isWin ? _battlerMissionDescription.NextMissionId : missionId;
            _state = _isWin ? (_battlerMissionDescription.IsRegular ? 1 : 0) : 2;

            IEither<IValue, IBattlerTransport> currentTransport = Player.NewMercenaries.Transports.GetCurrent();
            _transportId = currentTransport.IsRight ? currentTransport.AsRight.Id : currentTransport.AsLeft.AsString();

            _slots = new Dictionary<string, object>();
            foreach (IBattlerTransportSlot slot in currentTransport.AsRight.Where(slot => !slot.IsEmpty))
            {
                _slots.Add(slot.Id, slot.MercenaryId);
            }

            IReward reward = _battlerMissionDescription.IsRegular
                ? _battlerMissionDescription.RegularReward
                : _battlerMissionDescription.CompleteReward;
            _rewardInfo = reward.GetInfo(Manager, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4daceec
        private void AwardForEndMission()
        {
            if (_isWin)
            {
                Player.BattlerBattlerMissionModels.TryAwardCompleteMission(_battlerMissionDescription);
            }
            else
            {
                Player.BattlerBattlerMissionModels.TryAwardDefeatMission(_battlerMissionDescription);
            }
        }

        // PORTED_RVA: 0x4dacf40
        private void DrawRewards()
        {
            foreach (RewardCell rewardCell in _container.RewardCells)
            {
                rewardCell.Hide();
            }

            if (_rewardInfo == null)
            {
                return;
            }

            List<SingleRewardInfo> rewards = _rewardInfo.ToList();
            if (rewards == null || !_isWin)
            {
                return;
            }

            int count = Math.Min(rewards.Count, _container.RewardCells.Count);
            for (int i = 0; i < count; i++)
            {
                _container.RewardCells[i].Init(Manager, rewards[i]);
                _container.RewardCells[i].Draw();
            }
        }

        // PORTED_RVA: 0x4dad1f0
        private void FillText()
        {
            _container.Title.SetTerm(_description.TitleTerms[_state]);
            _container.Description.SetTerm(_description.DescriptionsTerms[_state]);
            _container.LeftButtonText.SetTerm(_description.LeftButtonTerms[_state]);
            _container.RightButtonText.SetTerm(_description.RightButtonTerms[_state]);

            switch (_state)
            {
                case 0:
                    _container.SentRewardsMessage.SetTerm(_description.SentOnceRewardsTerm);
                    break;
                case 1:
                    _container.SentRewardsMessage.SetTerm(_description.SentChestRewardsTerm);
                    break;
                case 2:
                    _container.TipsOnFailMessage.text = _description.TipsOnFailLabel.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
                    break;
            }
        }

        // PORTED_RVA: 0x4dad5c8
        private void RunAnimationShow()
        {
            _container.DialogState.State = _state;
            StartCoroutine(PlayAnimation(_container.StateTriggers[_state], _container.StateFinishAnimations[_state]));
        }

        // PORTED_RVA: 0x4dae6d8
        private IEnumerator PlayAnimation(string trigger, string animationName = "")
        {
            _container.LeftButton.interactable = false;
            _container.RightButton.interactable = false;

            foreach (string stateTrigger in _container.StateTriggers)
            {
                _container.Animator.ResetTrigger(stateTrigger);
            }

            _container.Animator.SetTrigger(trigger);
            while (IsAnimationNotFinished(animationName))
            {
                yield return null;
            }

            _container.LeftButton.interactable = true;
            _container.RightButton.interactable = CheckRightButtonAvailable();
        }

        // PORTED_RVA: 0x4dae79c
        private bool IsAnimationNotFinished(string animationName)
        {
            return !_container.Animator.GetCurrentAnimatorStateInfo(0).IsName(animationName);
        }

        // PORTED_RVA: 0x4dae810
        private void OnLeftButtonClicked()
        {
            _description.LeftButtonRewards[_state].Award(Player, Manager.EntityContext.Arguments);
            CloseDialog();
        }

        // PORTED_RVA: 0x4dae990
        private void OnRightButtonClicked()
        {
            if (CheckRightButtonAvailable())
            {
                StartMission();
            }
        }

        // PORTED_RVA: 0x4dae9b4
        private bool CheckRightButtonAvailable()
        {
            if (_isWin && !string.IsNullOrEmpty(_nextMission))
            {
                return true;
            }

            if (_isWin)
            {
                return false;
            }

            return _battlerMissionDescription.RepeatMissionRequirement.Check(Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4daeb68
        private void OnBattleModelOnUpdated()
        {
            AwardForEndMission();
        }

        // PORTED_RVA: 0x4daeac0
        private async void StartMission()
        {
            if (_nextMissionStarting || string.IsNullOrEmpty(_nextMission))
            {
                return;
            }

            _nextMissionStarting = true;
            IEither<IValue, IValue> result = await MercenariesSender.StartBattlerMission(Player, _nextMission, _transportId, _slots);
            if (!result.IsLeft)
            {
                _description.RightButtonRewards[_state].Award(Player, Manager.EntityContext.Arguments);
                CloseDialog();
            }
            else
            {
                _nextMissionStarting = false;
            }
        }

        // PORTED_RVA: 0x4daeb6c
        protected override void OnHide()
        {
            Detach();
        }

        // PORTED_RVA: 0x4daeb70
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4daeb78
        protected override void OnDispose()
        {
            StopAllCoroutines();
            Detach();
        }
    }
}
