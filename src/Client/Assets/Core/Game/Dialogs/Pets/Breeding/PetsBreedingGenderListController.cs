// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Breeding.PetsBreedingGenderListController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.Breeding
{
    public class PetsBreedingGenderListController : ControllerBase
    {
        [Space]
        public RectTransform LayoutTransform;

        [Space]
        public List<PetsBreedingStackController> PetsList;

        [Space]
        public Transform CellsRoot;

        private GameManager _manager;
        private List<IInventoryCell> _cells;
        private Selection<IInventoryCell> _petsSelection;
        private List<PetsBreedingStackController> _instantiatedCells;

        // PORTED_RVA: 0x4efcb14
        public void Init(GameManager manager, List<IInventoryCell> stacks, Selection<IInventoryCell> petsSelection, string dogBreedingCellPrefab)
        {
            _cells = stacks;
            _manager = manager;
            _petsSelection = petsSelection;
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(dogBreedingCellPrefab);

            int index = 0;
            while (index < _cells.Count && index < PetsList.Count)
            {
                PetsList[index].Init(_manager, _cells[index], _petsSelection);
                index++;
            }

            while (index < _cells.Count)
            {
                PetsBreedingStackController cellController = Object.Instantiate(prefab, CellsRoot).GetComponent<PetsBreedingStackController>();
                cellController.Init(_manager, _cells[index], _petsSelection);
                PetsList.Add(cellController);
                _instantiatedCells.Add(cellController);
                index++;
            }

            while (index < PetsList.Count)
            {
                PetsList[index].Dispose();
                index++;
            }
        }

        // PORTED_RVA: 0x4efc300
        public void SetFilter(int rang, string type)
        {
            foreach (PetsBreedingStackController controller in PetsList)
            {
                controller.SetRangFilter(rang, type);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
        }

        // PORTED_RVA: 0x4efd8d0
        public override void Dispose()
        {
            foreach (PetsBreedingStackController controller in PetsList)
            {
                controller.Dispose();
            }

            foreach (PetsBreedingStackController cell in _instantiatedCells)
            {
                PetsList.Remove(cell);
                Object.Destroy(cell.gameObject);
            }

            _instantiatedCells.Clear();
        }

        // PORTED_RVA: 0x4efdb6c
        public PetsBreedingGenderListController()
        {
            _instantiatedCells = new List<PetsBreedingStackController>();
        }
    }
}
