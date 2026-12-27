// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubMapController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubMapController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly TransportHubMapDescription _description;
        private readonly TransportHubMapContainer _container;
        private readonly Selection<TransportHubChestDescription> _chestSelection;

        // PORTED_RVA: 0x4dd0c98
        public TransportHubMapController(
            GameManager manager,
            TransportHubMapDescription description,
            TransportHubMapContainer container,
            Selection<TransportHubChestDescription> chestSelection)
        {
            _manager = manager;
            _description = description;
            _container = container;
            _chestSelection = chestSelection;
        }

        // PORTED_RVA: 0x4dd0d0c
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x4dd0d10
        private void Attach()
        {
            _chestSelection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4dd0db4
        private void Detach()
        {
            _chestSelection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x4dd0e58
        private void OnSelected(
            Selection<TransportHubChestDescription> self,
            TransportHubChestDescription olditem,
            TransportHubChestDescription newitem)
        {
            if (newitem == null)
            {
                _container.SetPointerActive(false);
                return;
            }
            ShowMapPoint(newitem.LocationObject);
        }

        // PORTED_RVA: 0x4dd0e84
        private void ShowMapPoint(string locationObjectId)
        {
            if (!TryGetLocationObjectPosition(locationObjectId, out Vector2 position))
            {
                _container.SetPointerActive(false);
                return;
            }

            bool unlocked = _chestSelection.Item.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.SetUnlockPointerState(unlocked);
            _container.SetPointerActive(true);
            UpdateCanvasPoint(GetCanvasPosition(position));
        }

        // PORTED_RVA: 0x4dd1384
        private void UpdateCanvasPoint(Vector2 position)
        {
            float width = _container.MapRect.GetWidth();
            float height = _container.MapRect.GetHeight();
            _container.PointRect.localPosition = new Vector3(
                position.x * width - width * 0.5f,
                position.y * height - height * 0.5f,
                0f);
        }

        // PORTED_RVA: 0x4dd1350
        private Vector2 GetCanvasPosition(Vector2 position)
        {
            return new Vector2(
                (position.x - _description.MinX) / (_description.MaxX - _description.MinX),
                (position.y - _description.MinY) / (_description.MaxY - _description.MinY));
        }

        // PORTED_RVA: 0x4dd1018
        private bool TryGetLocationObjectPosition(string locationObjectId, out Vector2 position)
        {
            foreach (LocationObjectModel obj in _manager.LocationsManager.Current.LocationObjects)
            {
                if (obj.Id == locationObjectId)
                {
                    position = new Vector2(obj.Position.x, obj.Position.z);
                    return true;
                }
            }

            position = Vector2.zero;
            return false;
        }

        // PORTED_RVA: 0x4dd1414
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
