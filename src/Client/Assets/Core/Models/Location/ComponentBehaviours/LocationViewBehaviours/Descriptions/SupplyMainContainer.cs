// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.SupplyMainContainer
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Builder.BuilderGridHelpers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public sealed class SupplyMainContainer : MonoBehaviour
    {
        [SerializeField]
        private SupplyLocationItemContainer _containerTemplate;
        [SerializeField]
        private List<PipeTypes> _meshPresets;
        [SerializeField]
        private Transform _root;
        private readonly IDictionary<int, SupplyLocationItemContainer> _savedItems;

        // PORTED_RVA: 0x5d22b18
        public GameObject Root => _root.gameObject;

        // PORTED_RVA: 0x5d2203c
        public void CreateItems(PipesLocationViewComponent viewComponent, IBuildingGridHelper helper, LocationDescription locationDescription)
        {
            foreach (int existIndex in viewComponent.GetExistIndexes())
            {
                AddItem(helper, viewComponent, locationDescription, existIndex);
            }
        }

        // PORTED_RVA: 0x5d23c8c
        private SupplyLocationItemContainer AddItem(IBuildingGridHelper helper, PipesLocationViewComponent viewComponent, LocationDescription locationDescription, int index)
        {
            SupplyLocationItemContainer item = Object.Instantiate(_containerTemplate, GetPipePosition(helper, locationDescription, index), Quaternion.identity, _root);
            item.Root.gameObject.SetSafeActive(false);
            item.Root.localPosition += GetPipeSettings(viewComponent, index).PipeOffset;
            _savedItems.Add(index, item);
            return item;
        }

        // PORTED_RVA: 0x5d228c8
        public PipeSettings GetPipeSettings(PipesLocationViewComponent viewComponent, int index)
        {
            return _meshPresets[viewComponent.GetPipeGrade(index)].GetPipeSettings(viewComponent.GetPipeType(index));
        }

        // PORTED_RVA: 0x5d2405c
        public PipeTypes GetPipeTypes(PipesLocationViewComponent viewComponent, int index)
        {
            return _meshPresets[viewComponent.GetPipeGrade(index)];
        }

        // PORTED_RVA: 0x5d226f4
        public SupplyLocationItemContainer GetItemForIndex(IBuildingGridHelper helper, PipesLocationViewComponent viewComponent, LocationDescription locationDescription, int index)
        {
            if (!_savedItems.TryGetValue(index, out SupplyLocationItemContainer item))
            {
                item = AddItem(helper, viewComponent, locationDescription, index);
            }
            return item;
        }

        // PORTED_RVA: 0x5d23ec0
        private static Vector3 GetPipePosition(IBuildingGridHelper helper, LocationDescription locationDescription, int i)
        {
            int gridSizeX = locationDescription.GridSizeX;
            int y = i / gridSizeX;
            int x = i - y * gridSizeX;
            return helper.GetGridCellPosition(new BuilderCellCoords(x, y));
        }

        // PORTED_RVA: 0x5d22bb4
        public void DisposeItems()
        {
            foreach (SupplyLocationItemContainer item in _savedItems.Values)
            {
                Object.Destroy(item.gameObject);
            }
            _savedItems.Clear();
        }

        // PORTED_RVA: 0x5d240d4
        public SupplyMainContainer()
        {
            _savedItems = new Dictionary<int, SupplyLocationItemContainer>();
        }
    }
}
