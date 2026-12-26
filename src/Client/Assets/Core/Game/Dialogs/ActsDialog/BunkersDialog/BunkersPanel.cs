// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkersPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkersPanel : ControllerBase
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private BunkerInfoController _bunkerInfo;
        [SerializeField]
        private BunkerCardsCollectionController _bunkerCards;
        [SerializeField]
        private BunkerProgressController _bunkerProgress;
        [SerializeField]
        private ClaimButtonsController _claimButtons;

        private GameManager _manager;
        private BunkersDescription _description;
        private BunkersDialogModelView _modelView;

        // PORTED_RVA: 0x52e6824
        public void Init(GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = _manager.References.ActsAndBunkersDialogDescription.BunkersDescription;
            _modelView = new BunkersDialogModelView();
            _bunkerInfo.Init(_description.ToolTipTerm);
            _bunkerCards.Init(_manager, _description, _modelView);
            _claimButtons.Init(_manager, _description, _modelView);
            _bunkerProgress.Init(_manager, _description, _modelView);
            Attach();
        }

        // PORTED_RVA: 0x52e70cc
        public void Show()
        {
            _root.SetSafeActive(true);
            TryResetPanel();
            _manager.Player.ActsAndBunkers.BunkersModel.ResetNotify();
        }

        // PORTED_RVA: 0x52e705c
        public void Hide()
        {
            if (_root.activeSelf)
            {
                _root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52f6744
        private void OnUnpackDialogHidden()
        {
            TryResetPanel();
        }

        // PORTED_RVA: 0x52f6560
        private void TryResetPanel()
        {
            if (_description.ResetRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _description.ResetReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                _modelView.CallForceViewUpdate();
            }
        }

        // PORTED_RVA: 0x52f64d4
        private void Attach()
        {
            _modelView.UnpackDialogHidden += OnUnpackDialogHidden;
        }

        // PORTED_RVA: 0x52f6748
        private void Detach()
        {
            _modelView.UnpackDialogHidden -= OnUnpackDialogHidden;
        }

        // PORTED_RVA: 0x52f67d4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
            _bunkerInfo.Dispose();
            _bunkerCards.Dispose();
            _claimButtons.Dispose();
            _bunkerProgress.Dispose();
        }

        // PORTED_RVA: 0x52f6854
        public BunkersPanel()
        {
        }
    }
}
