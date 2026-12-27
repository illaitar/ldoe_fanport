// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Breeding.PetsBreedingPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.Breeding
{
    public class PetsBreedingPreviewController : ControllerBase
    {
        [Space]
        public GameObject Root;
        public GameObject EmptyRoot;

        [Space]
        public CustomText NameLabel;
        public Transform PetPlacer;
        public RawImageModelContainer ModelRenderer;
        public Image CheckMark;
        public Button CheckMarkButton;

        [Space]
        public PetInfoPerksController PerksController;

        [Space]
        public Vector3 DogPlacerRotation;
        public Vector3 DogPlacerModelScale;
        public Vector3 DogPlacerPositionShift;

        private GameManager _manager;
        private Selection<IInventoryCell> _cellSelection;
        private Selection<IInventoryCell> _perksSelection;
        private DogUiController _petUiController;
        private Vector3 _originDogPlacerPosition;

        // PORTED_RVA: 0x4efae88
        public void Init(GameManager manager, Selection<IInventoryCell> stackSelection, Selection<IInventoryCell> perksSelection)
        {
            _manager = manager;
            _cellSelection = stackSelection;
            _perksSelection = perksSelection;
            _cellSelection.Selected += OnCellSelected;
            _perksSelection.Selected += OnPerkSelected;
            CheckMarkButton.onClick.AddListener(Select);
            _originDogPlacerPosition = Vector3.zero;
            SetVisible(false);
        }

        // PORTED_RVA: 0x4efdcc0
        private void OnCellSelected(Selection<IInventoryCell> self, IInventoryCell olditem, IInventoryCell newitem)
        {
            if (newitem == null)
            {
                SetVisible(false);
            }
            else
            {
                SetVisible(true);
                PetInventoryStack petStack = (PetInventoryStack)newitem.Stack;
                _petUiController = PetDrawHelper.GetPetUiController<DogUiController>(_manager, petStack, PetPlacer, false);
                _petUiController.Transform.rotation = Quaternion.Euler(DogPlacerRotation);
                _petUiController.Transform.localScale = DogPlacerModelScale;
                _petUiController.Transform.localPosition = _originDogPlacerPosition + DogPlacerPositionShift;
                _petUiController.SetStandAnimation();
                PerksController.Init(_manager, petStack.Perks, null, false);
                NameLabel.text = petStack.Name;
            }
            _perksSelection.Item = null;
        }

        // PORTED_RVA: 0x4efdf54
        private void OnPerkSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            CheckMark.enabled = _cellSelection.Item == newItem;
        }

        // PORTED_RVA: 0x4efdfb4
        private void Select()
        {
            _perksSelection.Item = _perksSelection.Item == _cellSelection.Item ? null : _cellSelection.Item;
        }

        // PORTED_RVA: 0x4efdbf4
        private void SetVisible(bool state)
        {
            Root.SetSafeActive(state);
            EmptyRoot.SetSafeActive(!state);
            if (_petUiController != null)
            {
                _petUiController.Dispose();
                _petUiController = null;
            }
        }

        // PORTED_RVA: 0x4efe028
        public override void Dispose()
        {
            if (_cellSelection != null)
            {
                _cellSelection.Selected -= OnCellSelected;
            }
            if (_perksSelection != null)
            {
                _perksSelection.Selected -= OnPerkSelected;
            }
            if (_petUiController != null)
            {
                _petUiController.Dispose();
                _petUiController = null;
            }
            CheckMarkButton.onClick.RemoveListener(Select);
            PerksController.Dispose();
        }

        // PORTED_RVA: 0x4efe1f8
        public PetsBreedingPreviewController()
        {
        }
    }
}
