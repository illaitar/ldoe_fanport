// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.BuilderNotifyController
using Assets.Core.Any;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Labels;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons
{
    public class BuilderNotifyController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly BuilderController _builderController;
        private readonly IBuilderModel _builderModel;
        private readonly BuilderTooltipController _tooltip;
        private readonly BuildButtonsViewModel _viewModel;
        private readonly IArguments _arguments;

        // PORTED_RVA: 0x4cbeed0
        public BuilderNotifyController(GameManager manager, BuilderTooltipController tooltip, BattleController battleController, BuildButtonsViewModel viewModel)
        {
            _manager = manager;
            _tooltip = tooltip;
            _builderController = battleController.BuilderController;
            _builderModel = battleController.Location.BuilderModel;
            _viewModel = viewModel;
            _arguments = new Arguments(_manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4cbf494
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x4cbf498
        private void Attach()
        {
            _builderController.DraftCreated += UpdateDraftNotify;
            _builderController.DraftChanged += UpdateDraftNotify;
            _builderController.DraftDestroyed += HideNotify;
            _viewModel.UpgradeStructureFailed += UpdateStructureNotify;
            _viewModel.PickUpStructureFailed += UpdateStructureNotify;
            _viewModel.DestroyStructureFailed += UpdateStructureNotify;
            _viewModel.UpgradableStructureEditStarted += ShowUpgradeNotify;
        }

        // PORTED_RVA: 0x4cbf820
        private void Detach()
        {
            _builderController.DraftCreated -= UpdateDraftNotify;
            _builderController.DraftChanged -= UpdateDraftNotify;
            _builderController.DraftDestroyed -= HideNotify;
            _viewModel.UpgradeStructureFailed -= UpdateStructureNotify;
            _viewModel.PickUpStructureFailed -= UpdateStructureNotify;
            _viewModel.DestroyStructureFailed -= UpdateStructureNotify;
            _viewModel.UpgradableStructureEditStarted -= ShowUpgradeNotify;
        }

        // PORTED_RVA: 0x4cbfba8
        private void UpdateDraftNotify(ECheckBuilding status)
        {
            UpdateStructureNotify(status, _builderController.DraftStructureController.StructureView);
        }

        // PORTED_RVA: 0x4cbfbcc
        private void UpdateStructureNotify(ECheckBuilding status, StructureView structureView)
        {
            string message = GetErrorNotify(status, structureView);
            if (!string.IsNullOrEmpty(message))
            {
                _tooltip.Show(message);
            }
            else
            {
                _tooltip.Hide();
            }
        }

        // PORTED_RVA: 0x4cbff68
        private void ShowUpgradeNotify(StructureView structureView)
        {
            if (structureView == null)
            {
                return;
            }

            ILabel notify = structureView.NextGradeNotify;
            if (notify is EmptyLabel)
            {
                notify = _builderModel.Description.NextGradeNotify;
            }

            _arguments.Set("building_id", structureView.Id);
            _tooltip.Show(notify.GetLabel(_manager.Player, _arguments));
        }

        // PORTED_RVA: 0x4cbff54
        private void HideNotify()
        {
            _tooltip.Hide();
        }

        // PORTED_RVA: 0x4cbfc1c
        private string GetErrorNotify(ECheckBuilding error, StructureView structureView)
        {
            _arguments.Set("building_id", structureView.Id);
            if (!structureView.WrongDraftReasons.TryGetValue(error, out ILabel label))
            {
                if (!_builderModel.Description.WrongDraftDefaultReasons.TryGetValue(error, out label))
                {
                    return string.Empty;
                }
            }

            return label.GetLabel(_manager.Player, _arguments);
        }

        // PORTED_RVA: 0x4cbf20c
        public void Hide()
        {
            _tooltip.Hide();
        }

        // PORTED_RVA: 0x4cc0220
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
