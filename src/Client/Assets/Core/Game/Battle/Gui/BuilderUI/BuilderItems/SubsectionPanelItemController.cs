// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.SubsectionPanelItemController
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class SubsectionPanelItemController : BaseBuilderItemController, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private SubsectionItemContainer _container;
        private SubsectionDataProvider _subsectionDataProvider;
        private IRequirementObserver _availableRequirementObserver;
        private bool _availableRequirementResult;

        // PORTED_RVA: 0x4cbd784
        // PORTED_RVA: 0x4cbd78c
        public ICategorySubsectionDescription SubsectionDescription { get; private set; }

        // PORTED_RVA: 0x4cbd794
        protected override void OnInit(GameManager manager, BuilderItemDataProvider dataProvider)
        {
            _subsectionDataProvider = dataProvider.SubsectionDataProvider;
            SubsectionDescription = _subsectionDataProvider.Description;
            _availableRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                SubsectionDescription.AvailableRequirement.Type,
                Manager.Player,
                SubsectionDescription.AvailableRequirement);
            _availableRequirementResult = SubsectionDescription.AvailableRequirement.Check(manager.Player, manager.GetNewArgs());
            InitView();
            OnBuilderItemSelected(dataProvider.SelectedBuilderItem.Item);
            _container.ChangeUIId("builder_item_" + SubsectionDescription.Id);
        }

        // PORTED_RVA: 0x4cbde1c
        protected override void OnAttach()
        {
            base.OnAttach();
            _availableRequirementObserver.Attach();
            _availableRequirementObserver.Changed += OnAvailableRequirementChanged;
            _container.SelfButton.onClick.AddListener(Select);
        }

        // PORTED_RVA: 0x4cbdfe8
        protected override void OnDetach()
        {
            base.OnDetach();
            _availableRequirementObserver.Detach();
            _availableRequirementObserver.Changed -= OnAvailableRequirementChanged;
            _container.SelfButton.onClick.RemoveListener(Select);
        }

        // PORTED_RVA: 0x4cbe1b4
        private void OnAvailableRequirementChanged(IRequirementObserver observer)
        {
            _availableRequirementResult = observer.Check();
            UpdateView();
        }

        // PORTED_RVA: 0x4cbdc90
        private void InitView()
        {
            _container.RootGo.SetSafeActive(true);
            _container.Icon.sprite = Manager.LoadManager.GetSprite(SubsectionDescription.SubsectionIcon);
            _container.Name.SetTerm(SubsectionDescription.NameTerm);
            UpdateView();
        }

        // PORTED_RVA: 0x4cbe26c
        private void UpdateView()
        {
            _container.SelfButton.interactable = _availableRequirementResult;
            _container.CanBuildIconState.State = GetIconState();
            _container.HasNewItemsIconState.State = !_availableRequirementResult
                ? 0
                : (_subsectionDataProvider.BuilderItemsData.Any(IsNewBuilderItem) ? 1 : 2);
        }

        // PORTED_RVA: 0x4cbe398
        private int GetIconState()
        {
            if (!_availableRequirementResult)
            {
                return 2;
            }

            BuilderItemDataProvider[] availableItems = _subsectionDataProvider.BuilderItemsData
                .Where(dataProvider => !BuilderItemUtils.IsMaxBuilderItemsWasBuilt(Manager, dataProvider.BuilderController, dataProvider.BuildingDescription))
                .ToArray();

            if (availableItems.Any(dataProvider => BuilderItemUtils.CheckPlayerHasBuilderItem(Manager, dataProvider.BuildingDescription)))
            {
                return 1;
            }

            return availableItems.Any(dataProvider => BuilderItemUtils.CheckPlayerHasResourcesToBuild(Manager, dataProvider.BuildingDescription)) ? 3 : 0;
        }

        // PORTED_RVA: 0x4cbe534
        private bool IsNewBuilderItem(BuilderItemDataProvider builderItemDataProvider)
        {
            var builderController = builderItemDataProvider.BuilderController;
            var buildingDescription = builderItemDataProvider.BuildingDescription;
            if (!Manager.References.GradesViews.TryGetValue(buildingDescription.Id, out var structureView))
            {
                Manager.References.FurnitureViews.TryGetValue(buildingDescription.Id, out structureView);
            }

            return BuilderItemUtils.IsNewBuilderItemUnlocked(structureView)
                && !BuilderItemUtils.IsMaxBuilderItemsWasBuilt(Manager, builderController, buildingDescription)
                && BuilderItemUtils.CheckBuilderRequirement(Manager, structureView);
        }

        // PORTED_RVA: 0x4cbe700
        protected override void OnBuilderItemSelected(BaseBuilderItemController builderItem)
        {
            if (!IsInited)
            {
                return;
            }

            if (builderItem == this)
            {
                Manager.Player.AddStateTrigger(_container.Id);
            }
            else
            {
                Manager.Player.RemoveStateTrigger(_container.Id);
            }
        }

        // PORTED_RVA: 0x4cbe7e4
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            Vector3 position = CachedTransform.position;
            Rect rect = ((RectTransform)CachedTransform).rect;
            string description = _availableRequirementResult
                ? LocalizationManager.GetTermTranslation(SubsectionDescription.DescriptionTerm, true)
                : SubsectionDescription.GetLocalizedBlockReasonDescription(Manager.Player);
            string caption = LocalizationManager.GetTermTranslation(SubsectionDescription.NameTerm, true);
            Manager.ModelView.TooltipModelView.ShowTranslatedTooltip(caption, description, position, Vector3.up * (rect.height * 0.8f));
        }

        // PORTED_RVA: 0x4cbeb4c
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            Manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4cbeb78
        protected override void OnDispose()
        {
            Manager.Player.RemoveStateTrigger(_container.Id);
            _container.RootGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cbebd0
        public SubsectionPanelItemController()
        {
        }
    }
}
