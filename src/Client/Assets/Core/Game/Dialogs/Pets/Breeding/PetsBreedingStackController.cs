// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Breeding.PetsBreedingStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.PetColor.View;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Pets.Breeding
{
    public class PetsBreedingStackController : ControllerBase
    {
        [Space]
        public GameObject Root;

        [Space]
        public Image Icon;
        public Image Background;
        public Image Gender;
        public RectTransform GenderTransform;

        [Space]
        public CustomText NameLabel;
        public CustomText RankLabel;

        [Space]
        public Sprite Active;
        public Sprite Inactive;

        [Space]
        public Button SelectButton;

        [Space]
        public GameObject InventoryIcon;

        private bool _initialized;
        private GameManager _manager;
        private IInventoryCell _cell;
        private Selection<IInventoryCell> _petsSelection;
        private PetInventoryStack _petStack;

        // PORTED_RVA: 0x4efd2e0
        public void Init(GameManager manager, IInventoryCell cell, Selection<IInventoryCell> petsSelection)
        {
            _cell = cell;
            _manager = manager;
            _petsSelection = petsSelection;
            _petStack = (PetInventoryStack)cell.Stack;

            InventoryStackView stackView = _manager.References.InventoryStackViews[_petStack.Id];
            PetColorViewDescription colorView = _manager.References.PetColorsView[_petStack.Color];
            Icon.sprite = _manager.LoadManager.GetSprite(colorView.AdultIconId);
            Icon.SetNativeSize();
            NameLabel.text = _petStack.Name;
            RankLabel.text = TextHelper.ArabicToRoman(_petStack.Rank + 1);
            Gender.sprite = _manager.LoadManager.GetSprite(stackView.GenderSprite[_petStack.Gender]);
            Gender.SetNativeSize();
            GenderTransform.localPosition = stackView.GenderOffset;
            InventoryIcon.SetActive(_manager.Player.DogsModel.HasDogInventory(_petStack.Uid.ToString()));
            _petsSelection.Selected += OnSelected;
            SelectButton.onClick.AddListener(Select);
            Root.SetSafeActive(true);
            _initialized = true;
        }

        // PORTED_RVA: 0x4efe200
        private void Select()
        {
            _petsSelection.Item = _petsSelection.Item == _cell ? null : _cell;
        }

        // PORTED_RVA: 0x4efe26c
        private void OnSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            Background.sprite = _cell == newItem ? Active : Inactive;
        }

        // PORTED_RVA: 0x4efd7f4
        public void SetRangFilter(int rang, string type)
        {
            if (!_initialized)
            {
                return;
            }

            bool matchRank = rang == -1 || _petStack.Rank == rang;
            bool matchBreed = string.IsNullOrEmpty(type) || _petStack.Description.Breed == type;
            bool active = matchRank && matchBreed;
            if (Root.activeSelf != active)
            {
                Root.SetActive(active);
            }
        }

        // PORTED_RVA: 0x4efe2a0
        public override void Dispose()
        {
            if (_initialized)
            {
                _initialized = false;
                _petsSelection.Selected -= OnSelected;
                SelectButton.onClick.RemoveListener(Select);
            }

            if (Root.activeSelf)
            {
                Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4efe3bc
        public PetsBreedingStackController()
        {
        }
    }
}
