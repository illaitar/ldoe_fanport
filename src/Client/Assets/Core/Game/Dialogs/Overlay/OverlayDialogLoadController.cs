// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.OverlayDialogLoadController
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.Companions;
using Assets.Core.Game.Dialogs.Overlay.Ban;
using Assets.Core.Game.Dialogs.Overlay.PatchNote;
using Assets.Core.Game.Dialogs.Overlay.TermsPrivacy;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Overlay
{
    public sealed class OverlayDialogLoadController : DialogLoadControllerBase
    {
        private readonly GameManager _manager;
        private bool _uiInputStateEntered;

        // PORTED_RVA: 0x4dc7624
        public OverlayDialogLoadController(
            GameManager manager,
            IDialogModel model,
            WindowLayerContext layerContext,
            BundleLoader loader,
            UiToolkitWindowCache windowCache)
            : base(model, layerContext, loader, windowCache)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4dc776c
        public override void Activate()
        {
            EnterUiInputState();
            base.Activate();
        }

        // PORTED_RVA: 0x4dc7874
        public override void Deactivate()
        {
            base.Deactivate();
            LeaveUiInputState();
        }

        // PORTED_RVA: 0x4dc7784
        private void EnterUiInputState()
        {
            if (_manager.InputController != null
                && _manager.InputController.InputSource != null
                && _manager.InputController.InputSource.InputStateMachine != null)
            {
                _manager.InputController.InputSource.InputStateMachine.SetState(InputState.GeneralUI);
                _uiInputStateEntered = true;
            }
        }

        // PORTED_RVA: 0x4dc7920
        private void LeaveUiInputState()
        {
            if (!_uiInputStateEntered)
            {
                return;
            }
            _uiInputStateEntered = false;
            _manager.InputController.InputSource.InputStateMachine.SetPreviousState();
        }

        // PORTED_RVA: 0x4dc7968
        protected override IController CreateDialogController(DialogModel baseModel, UiToolkitWindowContainer baseView)
        {
            if (baseModel is BanDialogModel banModel && baseView is BanDialogContainer banView)
            {
                return new BanDialogController(_manager, banModel, banView);
            }
            if (baseModel is TrophyRoadDialogModel trophyRoadModel && baseView is NewTrophyRoadDialogContainer trophyRoadView)
            {
                return new TrophyRoadDialogController(_manager, trophyRoadModel, trophyRoadView);
            }
            if (baseModel is PatchNoteDialogModel patchNoteModel && baseView is PatchNoteDialogContainer patchNoteView)
            {
                return new PatchNoteDialogController(_manager, patchNoteModel, patchNoteView);
            }
            if (baseModel is TermsPrivacyDialogModel termsPrivacyModel && baseView is TermsPrivacyDialogContainer termsPrivacyView)
            {
                return new TermsPrivacyDialogController(_manager, termsPrivacyModel, termsPrivacyView);
            }
            if (baseModel is CompanionDialogModel companionModel && baseView is CompanionDialogContainer companionView)
            {
                return new CompanionDialogController(_manager, companionModel, companionView);
            }
            if (baseModel is EndGameShopDialogModel endGameShopModel && baseView is NewEndGameShopDialogContainer endGameShopView)
            {
                return new EndGameShopDialogController(_manager, endGameShopModel, endGameShopView);
            }
            if (baseModel is EndGameShopCardInfoDialogModel cardInfoModel && baseView is EndGameShopCardInfoContainer cardInfoView)
            {
                return new EndGameShopCardInfoDialogController(_manager, cardInfoModel, cardInfoView);
            }
            return base.CreateDialogController(baseModel, baseView);
        }
    }
}
