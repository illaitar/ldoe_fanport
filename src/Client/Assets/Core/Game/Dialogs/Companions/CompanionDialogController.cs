// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionDialogController : IController
    {
        private const string TutorialScenarioId = "mercenary_nomad_window_scenario";
        private const string TutorialRequirementId = "mercenary_nomad_window_scenario_requirement";
        private const string TutorialCompletedFlag = "nomad_window_tutorial_completed";
        private const string NomadCompanionId = "companion_nomad";
        private const string TakeButtonId = "tutorial_companion_take_button";
        private const string CloseButtonId = "tutorial_companion_close_button";
        private const float StageTop = 102f;
        private const float StageClipBottom = 104f;
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly ControllersCollection _controllers = new ControllersCollection();
        private bool _tutorialStarted;

        // PORTED_RVA: 0x53038cc
        public CompanionDialogController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x5303984
        public void Activate()
        {
            _view.EnableInClassList("merc-dialog--single", _model.CompanionIds.Count < 2);
            _view.EnableInClassList("merc-dialog--taken", _model.IsSingle);
            _view.CharacterStage.RegisterCallback<GeometryChangedEvent>(OnStageGeometryChanged);
            _controllers.Create(CreateControllers());
            _controllers.Activate();
            _manager.ModelView.UiToolkitElements.Register(TakeButtonId, _view.PartyButton);
            _manager.ModelView.UiToolkitElements.Register(CloseButtonId, _view.CloseButton);
            if (_model.CompanionId != NomadCompanionId)
            {
                return;
            }

            if (_manager.EntityContext.References.Requirements.TryGetValue(TutorialRequirementId, out IRequirementContainer requirementContainer)
                && requirementContainer.Requirement.Check(_manager.Player))
            {
                _manager.EntityContext.TutorialScenarioModelView.SetScenario(TutorialScenarioId);
                _tutorialStarted = true;
            }
        }

        // PORTED_RVA: 0x5303e3c
        public void Deactivate()
        {
            if (_tutorialStarted)
            {
                _manager.EntityContext.TutorialScenarioModelView.ClearScenario(TutorialScenarioId);
                if (!_model.IsSingle && _model.Companions.IsInParty(NomadCompanionId))
                {
                    _manager.Player.BoolFlags[TutorialCompletedFlag].SetActive(true);
                }

                _tutorialStarted = false;
            }

            _manager.ModelView.UiToolkitElements.UnRegister(TakeButtonId, _view.PartyButton);
            _manager.ModelView.UiToolkitElements.UnRegister(CloseButtonId, _view.CloseButton);
            _view.CharacterStage.UnregisterCallback<GeometryChangedEvent>(OnStageGeometryChanged);
            _controllers.Deactivate();
            _controllers.Clear();
        }

        // PORTED_RVA: 0x530409c
        private void OnStageGeometryChanged(GeometryChangedEvent evt)
        {
            float height = evt.newRect.height;
            float scale = (height - StageTop - StageClipBottom) / (CompanionViewNames.DesignSize.y - StageTop - StageClipBottom);
            _view.CharacterStage.style.transformOrigin = new TransformOrigin(Length.Percent(50f), height - StageClipBottom);
            _view.CharacterStage.style.scale = new Scale(new Vector3(scale, scale, 1f));
        }

        // PORTED_RVA: 0x5303dbc
        // PORTED_RVA: 0x530435c
        // PORTED_RVA: 0x5304390
        // PORTED_RVA: 0x5304394
        // PORTED_RVA: 0x5305560
        // PORTED_RVA: 0x5305568
        // PORTED_RVA: 0x53055a0
        // PORTED_RVA: 0x53055a8
        // PORTED_RVA: 0x530564c
        private IEnumerable<IController> CreateControllers()
        {
            yield return new MainUiHideController(_manager);
            yield return new FullFrameModeController(_manager.ModelView.UiFrameModelView);
            yield return new LongScreenClassController(_manager.ScreenResolutionScaler, _view, "merc-dialog--long-screen");
            yield return new UiToolkitFitScaleController(_view, _view.Animations, CompanionViewNames.DesignSize, true);
            yield return new CompanionOpenAnalyticsController(_manager);
            yield return new CompanionCloseController(_manager, _model, _view);
            yield return new CompanionRefreshController(_manager, _model, _view);
            yield return new CompanionCardsController(_manager, _model, _view);
            yield return new CompanionInfoController(_manager, _model, _view);
            yield return new CompanionStaminaController(_manager, _model, _view);
            yield return new CompanionSkillsController(_manager, _model, _view);
            yield return new CompanionPerkSlotController(_manager, _model, _view);
            yield return new CompanionLevelUpController(_manager, _model, _view);
            yield return new CompanionPartyButtonController(_manager, _model, _view);
            yield return new CompanionPreviewController(_manager, _model, _view.CharacterPreview);
            yield return new CompanionUpgradeModeController(_model, _view);
            yield return new CompanionUpgradePanelController(_manager, _model, _view);
            yield return new CompanionSidePanelController(_manager, _model, _view);
        }
    }
}
