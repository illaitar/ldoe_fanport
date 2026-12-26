// PORTED_CLASS: Assets.Core.Game.Battle.Builder.EquipmentSetWardrobeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class EquipmentSetWardrobeController : global::Assets.Core.Game.Battle.Builder.FurnitureStructureController
    {
        private global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding _wardrobeBuilding;
        private global::Assets.Core.Game.Battle.Builder.EquipmentSetWardrobeContainer _container;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Builder.EquipmentSetContainer> _equipmentSetContainers = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Builder.EquipmentSetContainer>();

        // PORTED_RVA: 0x4c34528
        protected override void OnInit()
        {
            base.OnInit();
            _container = (global::Assets.Core.Game.Battle.Builder.EquipmentSetWardrobeContainer)Container;
        }

        // PORTED_RVA: 0x4c345e8
        protected override void OnAttach()
        {
            base.OnAttach();
            _wardrobeBuilding = (global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding)FurnitureBuilding;
            UpdateCurrentSet();
            _wardrobeBuilding.Changed += OnWardrobeChanged;
        }

        // PORTED_RVA: 0x4c34f60
        public override void Dispose()
        {
            if (_wardrobeBuilding != null)
            {
                _wardrobeBuilding.Changed -= OnWardrobeChanged;
            }

            foreach (var container in _equipmentSetContainers.Values)
            {
                global::UnityEngine.Object.Destroy(container.gameObject);
            }

            _equipmentSetContainers.Clear();
            base.Dispose();
        }

        // PORTED_RVA: 0x4c351e0
        private void OnWardrobeChanged(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            UpdateCurrentSet();
        }

        // PORTED_RVA: 0x4c34768
        private void UpdateCurrentSet()
        {
            foreach (var container in _equipmentSetContainers.Values)
            {
                container.SetActive(false);
            }

            global::Assets.Core.Models.Equip.SetDescription set = null;
            bool showHat = false;
            bool showShirt = false;
            bool showPants = false;
            bool showBoots = false;
            foreach (var cell in _wardrobeBuilding.Inventories.Cells)
            {
                if (cell.IsEmpty())
                {
                    continue;
                }

                if (Manager.References.EquipSets.TryGetSet(cell.Stack.Id, out set) && cell is global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell tagCell)
                {
                    var tag = tagCell.Tag;
                    if (tag == "head")
                    {
                        showHat = true;
                    }
                    else if (tag == "chest")
                    {
                        showShirt = true;
                    }
                    else if (tag == "legs")
                    {
                        showPants = true;
                    }
                    else if (tag == "boots")
                    {
                        showBoots = true;
                    }
                }
            }

            if (set != null)
            {
                UpdateSetView(set, showHat, showShirt, showPants, showBoots);
            }
        }

        // PORTED_RVA: 0x4c351e4
        private void UpdateSetView(global::Assets.Core.Models.Equip.SetDescription set, bool showHat, bool showShirt, bool showPants, bool showBoots)
        {
            if (!_equipmentSetContainers.TryGetValue(set.Id, out var container))
            {
                var prefab = Manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::UnityEngine.GameObject>(set.WardrobeAddressable);
                container = global::UnityEngine.Object.Instantiate(prefab, _container.SetsRoot).GetComponent<global::Assets.Core.Game.Battle.Builder.EquipmentSetContainer>();
                _equipmentSetContainers.Add(set.Id, container);
            }

            container.SetActive(true);
            container.SetView(showHat, showShirt, showPants, showBoots);
        }

        // PORTED_RVA: 0x4c35398
        public override void TransparentStructure()
        {
            base.TransparentStructure();
            foreach (var container in _equipmentSetContainers.Values)
            {
                container.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4c354fc
        public override void ShowStructure()
        {
            base.ShowStructure();
            UpdateCurrentSet();
        }

        // PORTED_RVA: 0x4c35518
        public EquipmentSetWardrobeController()
        {
        }
    }
}
