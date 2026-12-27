// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DogDialog
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Client.Game.Dialogs.Inventory.Dog.DogEnergyDrawer;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class DogDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private DogDialogContainer _container;
        private CharacterModel _dogModel;
        private InventoryButtonsHandler _buttonsHandler;
        private DogUiController _petUiController;
        private LimitedResource _dogEnergyResource;
        private IResource _dogEnergyMaxBoostStat;
        private IEnergyDrawer _energyDrawerStrategy;
        private PetStatsController _petStatsController;

        // PORTED_RVA: 0x503572c
        public override string DialogId => "dog_dialog";

        // PORTED_RVA: 0x503576c
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x5035784
        protected override void OnInit()
        {
            _dogEnergyResource = Manager.Player.Resources.Get<LimitedResource>("dog_energy");
        }

        // PORTED_RVA: 0x5035884
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<DogDialogContainer>(DialogId);
            _container.Root.SetActive(true);
            InventoryUiController.ShowWithBackpack();
            Manager.Player.DogsModel.TryGetPlayerDogOutdoorStack(out PetInventoryStack outdoorStack);
            IPetInventoryStack dogStack = GetParam<IPetInventoryStack>("dog_stack", outdoorStack);
            if (dogStack == null)
            {
                return;
            }
            _dogModel = Manager.Player.DogsModel.GetOrCreateUiDogCharacterModel(dogStack);
            _dogEnergyMaxBoostStat = _dogModel.Stats.Get<IResource>("dog_energy_max_boost");
            InventoryButtonsHandlerLootInventoriesParams lootParams = new InventoryButtonsHandlerLootInventoriesParams(_dogModel.Inventories, true, true, true, true);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController, lootParams, true);
            _buttonsHandler.SetIgnoredStackIds(new[] { dogStack.Id });
            _petStatsController = new PetStatsController(_container.PetStats, _dogModel);
            _petStatsController.Activate();
            _energyDrawerStrategy = Manager.Player.DogsModel.IsDogWithPlayer(dogStack.Uid)
                ? (IEnergyDrawer)new OutdoorDogEnergyDrawer()
                : new EnclosureDogEnergyDrawer();
            DrawInfo(_dogModel, dogStack);
            Manager.AnalyticsManager.CustomTrack(
                true,
                true,
                "dogs_2",
                "dog_open",
                string.Empty,
                1,
                Manager.References.DogBreeds.GetBreedByNumber((int)_dogModel.Stats["breed"].GetAmount()).Id);
            Attach();
        }

        // PORTED_RVA: 0x5036280
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _dogEnergyResource.AmountChanged += OnDogEnergyChanged;
            _dogEnergyMaxBoostStat.AmountChanged += OnDogEnergyChanged;
            _dogModel.Equip.StackAdded += OnEquipAdded;
            _dogModel.Equip.StackRemoved += OnEquipRemoved;
        }

        // PORTED_RVA: 0x5036594
        private void OnEquipAdded(IInventoryCell cell, IInventoryStack stack)
        {
            DrawEnergy(true);
            Manager.AnalyticsManager.CustomTrack(
                true,
                true,
                "dogs_2",
                "use_dog_equip",
                stack.Id,
                1,
                Manager.References.DogBreeds.GetBreedByNumber((int)_dogModel.Stats["breed"].GetAmount()).Id);
        }

        // PORTED_RVA: 0x5036938
        private void OnEquipRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            DrawEnergy(true);
            Manager.AnalyticsManager.CustomTrack(
                true,
                true,
                "dogs_2",
                " take_off_dog_equip",
                stack.Id,
                1,
                Manager.References.DogBreeds.GetBreedByNumber((int)_dogModel.Stats["breed"].GetAmount()).Id);
        }

        // PORTED_RVA: 0x5035ffc
        private void DrawInfo(CharacterModel dogModel, IPetInventoryStack dogStack)
        {
            _container.SetName(dogStack.Name);
            _container.PetInfoPerks.Init(
                Manager,
                dogStack.Perks,
                Manager.References.Requirements[DialogDescription.Params.GetString("food_requirement_id")].Requirement,
                true);
            DrawEnergy(false);
            DrawDog(dogStack);
            DrawCells(dogModel);
        }

        // PORTED_RVA: 0x5036874
        private void DrawEnergy(bool isAnimated)
        {
            _energyDrawerStrategy.DrawEnergy(_container, _dogModel, _dogEnergyResource, isAnimated);
        }

        // PORTED_RVA: 0x5036c30
        private void DrawDog(IPetInventoryStack dogStack)
        {
            _petUiController = PetDrawHelper.GetPetUiController<DogUiController>(Manager, dogStack, _container.PetRoot);
            _petUiController.SetSitAnimation();
            _container.HeroRotationComponent.SetToDefault();
        }

        // PORTED_RVA: 0x5036cd0
        private void DrawCells(CharacterModel dogModel)
        {
            _container.Equip.Init(Manager, dogModel.Equip, Manager.InventoryViewModel);
            _container.Inventory.Init(Manager, dogModel.Inventories, Manager.InventoryViewModel);
        }

        // PORTED_RVA: 0x5036d48
        private void OnDogEnergyChanged(IResource resource, double oldvalue, double newvalue)
        {
            DrawEnergy(true);
        }

        // PORTED_RVA: 0x5036d50
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.HideWithBackpack();
            InnerDispose();
        }

        // PORTED_RVA: 0x5036e64
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _dogEnergyResource.AmountChanged -= OnDogEnergyChanged;
            if (_dogModel == null)
            {
                return;
            }
            _dogEnergyMaxBoostStat.AmountChanged -= OnDogEnergyChanged;
            _dogModel.Equip.StackAdded -= OnEquipAdded;
            _dogModel.Equip.StackRemoved -= OnEquipRemoved;
        }

        // PORTED_RVA: 0x5037194
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5036d94
        private void InnerDispose()
        {
            Detach();
            _petStatsController?.Deactivate();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            _petUiController?.Dispose();
            if (_container != null)
            {
                _container.Inventory.Dispose();
                _container.Equip.Dispose();
                _container.PetInfoPerks.Dispose();
            }
            _dogModel = null;
        }

        // PORTED_RVA: 0x503719c
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50371a0
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50371a8
        public DogDialog()
        {
        }
    }
}
