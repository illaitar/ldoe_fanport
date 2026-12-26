// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDialog
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDialog : DialogController
    {
        [SerializeField]
        private ExtractorDialogContainer _container;
        private ExtractorDialogDescription _dialogDescription;
        private TooltipModelView _tooltipModelView;
        private ServerResourceViewDescription _currencyResourceView;
        private ExtractorDifficultyInfoController _difficultyInfoController;
        private ResourceViewController _currencyViewController;
        private List<ExtractorDifficultyTabController> _tabControllers;
        private readonly Selection<ExtractorDifficultyDescription> _difficultyPreviewSelection = new Selection<ExtractorDifficultyDescription>();
        private readonly Selection<ExtractorDifficultyDescription> _difficultyCurrentSelection = new Selection<ExtractorDifficultyDescription>();
        private ExtractorLogicController _logicController;

        // PORTED_RVA: 0x517c874
        public override string DialogId => "extractor_dialog";

        // PORTED_RVA: 0x517c8b4
        protected override void OnInit()
        {
            _dialogDescription = new ExtractorDialogDescription(DialogDescription.Params);
            _tooltipModelView = Manager.ModelView.TooltipModelView;
            _currencyResourceView = Manager.References.ServerResourceViewDescriptions[_dialogDescription.SyncResource];
            Attach();
        }

        // PORTED_RVA: 0x517d228
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x517d258
        protected override void OnShow()
        {
            InitControllers();
        }

        // PORTED_RVA: 0x517d784
        protected override void OnHide()
        {
            Detach();
            DisposeControllers();
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x517d240
        private void InnerDispose()
        {
            Detach();
            DisposeControllers();
        }

        // PORTED_RVA: 0x517d0cc
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(OnNativeReturn);
            _container.InfoButton.onClick.AddListener(ShowTutorialDialog);
            _container.CurrencyResourceGuiClickController.AddOnTapAction(OnResourceTap);
        }

        // PORTED_RVA: 0x517d7b0
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(OnNativeReturn);
            _container.InfoButton.onClick.RemoveListener(ShowTutorialDialog);
            _container.CurrencyResourceGuiClickController.RemoveOnTapAction(OnResourceTap);
        }

        // PORTED_RVA: 0x517d25c
        private void InitControllers()
        {
            int count = Math.Min(_dialogDescription.Difficulties.Count, _container.DifficultyContainers.Count);
            _tabControllers = new List<ExtractorDifficultyTabController>(count);
            ExtractorDifficultyDescription defaultDifficulty = GetDefaultDifficulty();
            _difficultyPreviewSelection.Item = defaultDifficulty;
            _difficultyCurrentSelection.Item = defaultDifficulty;
            InitTabControllers(_dialogDescription.Difficulties);
            _difficultyInfoController = new ExtractorDifficultyInfoController(Manager, _dialogDescription, _difficultyPreviewSelection, _container.InfoContainer);
            _difficultyInfoController.Activate();

            Framework.Legacy.Ecs.Resource.IResource resource = Manager.SyncGameManager.Models.UserEntities.UserEntity.Resources[_dialogDescription.SyncResource];
            _currencyViewController = new ResourceViewController(Manager, _container.CurrencyResourceView, new SimpleResourceViewFormatter(), resource.AsResourceProvider());
            _currencyViewController.Activate();

            LocationObjectModel targetObject = GetParam<LocationObjectModel>("target_object");
            _logicController = new ExtractorLogicController(
                Manager,
                targetObject,
                _dialogDescription,
                _difficultyPreviewSelection,
                _difficultyCurrentSelection,
                _container,
                OnNativeReturn);
            _logicController.Activate();
        }

        // PORTED_RVA: 0x517daac
        private ExtractorDifficultyDescription GetDefaultDifficulty()
        {
            StaticResource upgradeLevelResource = Manager.Player.Resources.Get<StaticResource>(_dialogDescription.UpgradeLevelPlayerResource);
            int level = (int)upgradeLevelResource.GetAmount();
            if (level < 0)
            {
                return _dialogDescription.Difficulties.First();
            }
            if (level >= _dialogDescription.Difficulties.Count)
            {
                return _dialogDescription.Difficulties.Last();
            }
            return _dialogDescription.Difficulties[level];
        }

        // PORTED_RVA: 0x517d90c
        private void DisposeControllers()
        {
            _difficultyInfoController?.Deactivate();
            _currencyViewController?.Deactivate();
            _logicController?.Deactivate();
            foreach (ExtractorDifficultyTabController tabController in _tabControllers)
            {
                tabController.Deactivate();
            }
            _tabControllers.Clear();
        }

        // PORTED_RVA: 0x517dc5c
        private void InitTabControllers(List<ExtractorDifficultyDescription> difficultyList)
        {
            StaticResource upgradeLevelResource = Manager.Player.Resources.Get<StaticResource>(_dialogDescription.UpgradeLevelPlayerResource);
            int index = 0;
            for (; index < difficultyList.Count && index < _container.DifficultyContainers.Count; index++)
            {
                ExtractorDifficultyTabController tabController = new ExtractorDifficultyTabController(
                    Manager,
                    difficultyList[index],
                    upgradeLevelResource,
                    _difficultyPreviewSelection,
                    _difficultyCurrentSelection,
                    _container.DifficultyContainers[index]);
                tabController.Activate();
                _tabControllers.Add(tabController);
            }

            for (; index < _container.DifficultyContainers.Count; index++)
            {
                _container.DifficultyContainers[index].Root.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x517e664
        private void OnResourceTap(PointerEventData eventData, bool state)
        {
            if (state)
            {
                ShowResourceTooltip();
            }
            else
            {
                _tooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x517e7f4
        private void ShowTutorialDialog()
        {
            if (string.IsNullOrEmpty(_dialogDescription.TutorialId))
            {
                return;
            }

            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "content_view", _dialogDescription.TutorialId },
                { "analytics_category", _dialogDescription.AnalyticsCategory },
                { "analytics_action", "window_open" }
            };
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", param));
        }

        // PORTED_RVA: 0x517e684
        private void ShowResourceTooltip()
        {
            RectTransform rectTransform = (RectTransform)_container.CurrencyResourceGuiClickController.transform;
            _tooltipModelView.ShowTooltip(
                _currencyResourceView.Name,
                _currencyResourceView.Description,
                rectTransform.position,
                Vector3.up * rectTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x517e9c4
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x517e9dc
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x517e9e4
        public ExtractorDialog()
        {
        }
    }
}
