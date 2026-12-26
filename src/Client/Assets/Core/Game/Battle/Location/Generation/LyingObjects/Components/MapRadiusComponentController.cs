// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.MapRadiusComponentController
using System;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class MapRadiusComponentController : LocationObjectModelComponentController<MapRadiusComponentDescription>
    {
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private BattleController _battleController;
        private GameObject _miniMapRadiusGo;

        // PORTED_RVA: 0x4b11630
        // PORTED_RVA: 0x4b116cc
        public event EventHandler UpdateVisibleEvent;

        // PORTED_RVA: 0x4b11768
        // PORTED_RVA: 0x4b11804
        public event EventHandler OnDestroyEvent;

        // PORTED_RVA: 0x4b11628
        public MapRadiusComponentDescription MapRadiusComponentDescription => ComponentDescription;

        // PORTED_RVA: 0x4b11c30
        // PORTED_RVA: 0x4b11c38
        public bool IsActive { get; private set; }

        // PORTED_RVA: 0x4b10f74
        public MapRadiusComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, MapRadiusComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b11084
        protected override void OnInit()
        {
            _battleController = _context.Player.Context.ModelView.ViewContext.SceneController as BattleController;
            AddMinimapIcon((MonoBehaviour)_locationObjectContainer);
            UpdateMinimapIconVisible();
            if (CheckUpdatable())
            {
                _context.ManagerModelView.SecondsRate.OnTick += OnTick;
            }
        }

        // PORTED_RVA: 0x4b11c14
        protected virtual bool CheckUpdatable()
        {
            return ComponentDescription.IsUpdatableCheck;
        }

        // PORTED_RVA: 0x4b118a0
        private void AddMinimapIcon(MonoBehaviour container)
        {
            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(ComponentDescription.MapRadiusPrefabAddressable);
            _miniMapRadiusGo = Object.Instantiate(prefab, container.transform);
            RadiusContainer radiusContainer = _miniMapRadiusGo.GetComponent<RadiusContainer>();
            if (radiusContainer != null && ComponentDescription.State >= 0 && ComponentDescription.State < radiusContainer.RadiusColors.Count)
            {
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                radiusContainer.RadiusRenderer.GetPropertyBlock(block);
                block.SetColor(ColorId, radiusContainer.RadiusColors[ComponentDescription.State]);
                radiusContainer.RadiusRenderer.SetPropertyBlock(block);
            }

            MinimapIconController icon = _miniMapRadiusGo.AddComponent<MinimapIconController>();
            if (ComponentDescription.Radius != 0f)
            {
                icon.Scale = ComponentDescription.Radius;
            }

            icon.GameObject = _miniMapRadiusGo;
            icon.AddDepth = ComponentDescription.AddDepth;
            icon.Init();
            icon.SetState(ComponentDescription.State);
            _miniMapRadiusGo.SetSafeActive(ComponentDescription.MapRadiusActive && Check());
            if (_battleController != null)
            {
                _battleController.LocationMinimapComponentsManager.AddComponent(this, container.transform);
            }
        }

        // PORTED_RVA: 0x4b11c2c
        private void OnTick()
        {
            UpdateMinimapIconVisible();
        }

        // PORTED_RVA: 0x4b113e8
        protected void UpdateMinimapIconVisible()
        {
            bool previous = IsActive;
            bool current = Check();
            IsActive = current;
            if (previous == current)
            {
                return;
            }

            _miniMapRadiusGo.SetSafeActive(current && ComponentDescription.MapRadiusActive);
            UpdateVisibleEvent?.Invoke(this, EventArgs.Empty);
            _battleController.LocationMinimapComponentsManager.UpdateVisible(this);
        }

        // PORTED_RVA: 0x4b11310
        protected virtual bool Check()
        {
            return ComponentDescription.Requirement.Check(_context.Player, _context.Player.Context.Arguments);
        }

        // PORTED_RVA: 0x4b11574
        protected override void OnDispose()
        {
            if (CheckUpdatable())
            {
                _context.ManagerModelView.SecondsRate.OnTick -= OnTick;
            }

            DestroyMiniMapRadius();
        }

        // PORTED_RVA: 0x4b11c40
        private void DestroyMiniMapRadius()
        {
            if (_miniMapRadiusGo != null)
            {
                Object.Destroy(_miniMapRadiusGo);
            }

            if (_battleController != null)
            {
                _battleController.LocationMinimapComponentsManager.RemoveComponent(this);
            }

            OnDestroyEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
