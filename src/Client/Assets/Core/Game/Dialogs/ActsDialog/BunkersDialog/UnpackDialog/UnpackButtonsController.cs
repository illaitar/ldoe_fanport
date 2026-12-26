// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackButtonsController : ControllerBase
    {
        [SerializeField]
        private GameObject _openButtonGo;
        [SerializeField]
        private Button _openButton;
        [SerializeField]
        private GameObject _claimButtonGo;
        [SerializeField]
        private Button _claimButton;

        private GameManager _manager;
        private BunkersDescription _description;
        private UnpackBunkersRewardsModelView _modelView;
        private bool _canPressClaimRewards;
        private bool _isLock;

        // PORTED_RVA: 0x52f8354
        public void Init(GameManager manager, BunkersDescription description, UnpackBunkersRewardsModelView modelView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _modelView = modelView;
            UpdateButtons();
            Attach();
        }

        // PORTED_RVA: 0x52f929c
        private void OnOpenButtonClick()
        {
            if (_isLock)
            {
                return;
            }

            _canPressClaimRewards = true;
            UpdateButtons();
            _modelView.CallCardsOpened();
        }

        // PORTED_RVA: 0x52f92e8
        private void OnClaimButtonClick()
        {
            if (_isLock)
            {
                return;
            }

            _canPressClaimRewards = false;
            UpdateButtons();
            _modelView.CallCardsClaimed();
        }

        // PORTED_RVA: 0x52f9070
        private void UpdateButtons()
        {
            bool hasRewards = !_canPressClaimRewards
                && _description.RewardsAmounts.Any(amount => amount.Generate(_manager.Player, _manager.EntityContext.Arguments) > 0.0);
            _openButtonGo.SetSafeActive(hasRewards);
            if (_claimButtonGo.activeSelf != _canPressClaimRewards)
            {
                _claimButtonGo.SetActive(_canPressClaimRewards);
            }
        }

        // PORTED_RVA: 0x52f9330
        private void OnEnableStateChange(bool state)
        {
            _isLock = !state;
            _openButton.interactable = state;
            _claimButton.interactable = state;
        }

        // PORTED_RVA: 0x52f915c
        private void Attach()
        {
            _openButton.onClick.AddListener(OnOpenButtonClick);
            _claimButton.onClick.AddListener(OnClaimButtonClick);
            _modelView.EnableStateChange += OnEnableStateChange;
        }

        // PORTED_RVA: 0x52f937c
        private void Detach()
        {
            _openButton.onClick.RemoveListener(OnOpenButtonClick);
            _claimButton.onClick.RemoveListener(OnClaimButtonClick);
            _modelView.EnableStateChange -= OnEnableStateChange;
        }

        // PORTED_RVA: 0x52f94bc
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
        }

        // PORTED_RVA: 0x52f94e4
        public UnpackButtonsController()
        {
        }
    }
}
