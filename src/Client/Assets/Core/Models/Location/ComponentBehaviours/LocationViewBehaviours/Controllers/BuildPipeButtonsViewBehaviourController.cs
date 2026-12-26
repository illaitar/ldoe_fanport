// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BuildPipeButtonsViewBehaviourController
using Assets.Core.Models.Builder;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;
using I2.Loc;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class BuildPipeButtonsViewBehaviourController : LocationViewBehaviourControllerBase<BuildPipeButtonsBehaviourViewDescription, SimpleBehaviourViewContext>
    {
        private BuildPipeButtonsLocationViewComponent _buttonsViewComponent;
        private BuildPipeButtonsContainer _buttonsContainer;
        private PipesLocationViewComponent _pipesViewComponent;
        private PipeDraftLocationViewComponent _pipeDraftViewComponent;
        private SelectedBuilderCellLocationViewComponent _selectedCellViewComponent;

        // PORTED_RVA: 0x5d24984
        public BuildPipeButtonsViewBehaviourController(BuildPipeButtonsBehaviourViewDescription behaviourDescription, SimpleBehaviourViewContext context) : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d249e4
        protected override void OnInit()
        {
            _buttonsViewComponent = BehaviourDescription.GetButtonsComponent(BehaviourContext.BattleController.LocationModelView);
            _pipesViewComponent = BehaviourDescription.GetPipesComponent(BehaviourContext.BattleController.LocationModelView);
            _pipeDraftViewComponent = BehaviourDescription.GetPipeDraftComponent(BehaviourContext.BattleController.LocationModelView);
            _selectedCellViewComponent = BehaviourDescription.GetSelectedCellComponent(BehaviourContext.BattleController.LocationModelView);
            _buttonsContainer = BehaviourDescription.CreateButtonsContainer(BehaviourContext.BattleController);
        }

        // PORTED_RVA: 0x5d24b08
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d24b0c
        protected override void Attach()
        {
            _buttonsViewComponent.OnCloseButtonChanged += OnCloseButtonViewChanged;
            _buttonsViewComponent.OnBuildPipeButtonChanged += OnBuildPipeButtonViewChanged;
            _buttonsViewComponent.OnRepairPipeButtonChanged += OnRepairPipeButtonViewChanged;
            _buttonsViewComponent.OnDeletePipeButtonChanged += OnDeletePipeButtonViewChanged;
            _buttonsViewComponent.OnDeletionIncomplete += DeletionIncomplete;
            _pipeDraftViewComponent.AvailableStateChanged += OnAvailableStateChanged;
            BehaviourContext.BattleController.BuilderController.BuilderCategoryChanged += OnBuilderCategoryChanged;
            BehaviourContext.BattleController.BuilderController.BuilderModeChange += OnBuilderModeChanged;
            _pipeDraftViewComponent.Changed += OnSelectionChanged;
            _selectedCellViewComponent.Changed += OnSelectionChanged;
            _buttonsContainer.BuildButton.onClick.AddListener(OnBuildButtonClick);
            _buttonsContainer.DeleteButton.onClick.AddListener(OnDeleteButtonClick);
            _buttonsContainer.RepairButton.onClick.AddListener(OnRepairButtonClick);
            _buttonsContainer.CloseButton.onClick.AddListener(OnCloseButtonClick);
        }

        // PORTED_RVA: 0x5d253cc
        private void DeletionIncomplete()
        {
            BehaviourDescription.ShowTooltip(_buttonsContainer, LocalizationManager.GetTermTranslation(BehaviourDescription.DeletionIncompleteTerm));
        }

        // PORTED_RVA: 0x5d25480
        private void OnCloseButtonClick()
        {
            BehaviourDescription.CloseButtonClicked(_buttonsViewComponent, _buttonsContainer);
        }

        // PORTED_RVA: 0x5d254cc
        private void OnRepairButtonClick()
        {
            BehaviourDescription.RepairPipeButtonClicked(_buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d25518
        private void OnDeleteButtonClick()
        {
            BehaviourDescription.DeletePipeButtonClicked(_buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d25564
        private void OnBuildButtonClick()
        {
            BehaviourDescription.BuildPipeButtonClicked(_buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d255b0
        private void OnDeletePipeButtonViewChanged(bool value)
        {
            BehaviourDescription.DeleteButtonChanged(_buttonsContainer, _buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d255fc
        private void OnRepairPipeButtonViewChanged(bool value)
        {
            BehaviourDescription.RepairButtonChanged(_buttonsContainer, _buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d25648
        private void OnBuildPipeButtonViewChanged(bool value)
        {
            BehaviourDescription.BuildPipeButtonChanged(_buttonsContainer, _buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d25694
        private void OnCloseButtonViewChanged(bool value)
        {
            BehaviourDescription.CloseButtonChanged(_buttonsContainer, _buttonsViewComponent);
        }

        // PORTED_RVA: 0x5d256e0
        private void OnAvailableStateChanged()
        {
            UpdateTooltip();
        }

        // PORTED_RVA: 0x5d256e4
        private void UpdateTooltip()
        {
            if (_pipeDraftViewComponent.AvailableState != ECheckBuilding.OK &&
                BehaviourContext.BattleController.Location.Description.Builder.WrongDraftDefaultReasons.TryGetValue(_pipeDraftViewComponent.AvailableState, out ILabel label))
            {
                BehaviourDescription.ShowTooltip(_buttonsContainer, label.GetLabel(BehaviourContext.Player, BehaviourContext.Player.Context.Arguments));
            }
            else
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x5d258b0
        private void OnBuilderModeChanged()
        {
            if (!BehaviourContext.BattleController.BuilderController.BuilderMode)
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x5d2591c
        protected override void Detach()
        {
            _buttonsViewComponent.OnCloseButtonChanged -= OnCloseButtonViewChanged;
            _buttonsViewComponent.OnBuildPipeButtonChanged -= OnBuildPipeButtonViewChanged;
            _buttonsViewComponent.OnRepairPipeButtonChanged -= OnRepairPipeButtonViewChanged;
            _buttonsViewComponent.OnDeletePipeButtonChanged -= OnDeletePipeButtonViewChanged;
            _buttonsViewComponent.OnDeletionIncomplete -= DeletionIncomplete;
            _pipeDraftViewComponent.AvailableStateChanged -= OnAvailableStateChanged;
            BehaviourContext.BattleController.BuilderController.BuilderCategoryChanged -= OnBuilderCategoryChanged;
            BehaviourContext.BattleController.BuilderController.BuilderModeChange -= OnBuilderModeChanged;
            _pipeDraftViewComponent.Changed -= OnSelectionChanged;
            _selectedCellViewComponent.Changed -= OnSelectionChanged;
            _buttonsContainer.BuildButton.onClick.RemoveListener(OnBuildButtonClick);
            _buttonsContainer.DeleteButton.onClick.RemoveListener(OnDeleteButtonClick);
            _buttonsContainer.RepairButton.onClick.RemoveListener(OnRepairButtonClick);
            _buttonsContainer.CloseButton.onClick.RemoveListener(OnCloseButtonClick);
        }

        // PORTED_RVA: 0x5d261dc
        private void OnSelectionChanged()
        {
            BehaviourDescription.ChangeButtons(_pipesViewComponent, _selectedCellViewComponent, _pipeDraftViewComponent, _buttonsContainer);
            BehaviourDescription.ChangeFollowPosition(BehaviourContext.BattleController.BuilderController, _pipesViewComponent, _selectedCellViewComponent, _pipeDraftViewComponent, _buttonsContainer);
            UpdateTooltip();
        }

        // PORTED_RVA: 0x5d2626c
        private void OnBuilderCategoryChanged()
        {
            HideTooltip();
        }

        // PORTED_RVA: 0x5d25864
        private void HideTooltip()
        {
            BehaviourDescription.HideTooltip(_buttonsContainer);
        }

        // PORTED_RVA: 0x5d26270
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d26274
        protected override void OnDispose()
        {
            _buttonsViewComponent = null;
            _pipesViewComponent = null;
            _pipeDraftViewComponent = null;
            _buttonsContainer = BehaviourDescription.DisposeButtonsContainer(_buttonsContainer);
        }
    }
}
