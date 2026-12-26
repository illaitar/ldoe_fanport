// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.MiniMapIconComponentController
using Assets.Core.Any.Addressable;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class MiniMapIconComponentController : ObjectComponentControllerBase<MiniMapIconComponentDescription, ILocationObject>
    {
        private GameObject _miniMapIconGo;
        private MinimapIconController _controller;
        private IAmountObserver _minimapIconStateObserver;
        private readonly IEntity _entityLocationObject;

        // PORTED_RVA: 0x4b11dcc
        public MiniMapIconComponentController(BattleContext context, ILocationObjectContainer container, ILocationObject locationObject, MiniMapIconComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _entityLocationObject = locationObject as IEntity;
        }

        // PORTED_RVA: 0x4b11e88
        protected override void OnInit()
        {
            AddMinimapIcon();
            _minimapIconStateObserver = FactoryManager.Factory.Build<IAmountObserver>(ComponentDescription.UnityStateAmount.Type, GetEntity(), ComponentDescription.UnityStateAmount);
            _minimapIconStateObserver.Changed += OnMinimapIconStateChanged;
            _minimapIconStateObserver.Attach();
        }

        // PORTED_RVA: 0x4b12198
        private void AddMinimapIcon()
        {
            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(ComponentDescription.MinimapIconPrefabAddressable);
            _miniMapIconGo = Object.Instantiate(prefab, _locationObjectContainer.GetTransform());
            _controller = _miniMapIconGo.GetComponent<MinimapIconController>();
            _controller.DepthLayer = ComponentDescription.DepthLayer;
            _controller.Angle = ComponentDescription.Angle;
            _controller.Init();
            UpdateMinimapIconState();
        }

        // PORTED_RVA: 0x4b124b0
        private void OnMinimapIconStateChanged(IAmountObserver observer)
        {
            UpdateMinimapIconState();
        }

        // PORTED_RVA: 0x4b1239c
        private void UpdateMinimapIconState()
        {
            double value = ComponentDescription.UnityStateAmount.Generate(GetEntity(), _context.Player.Context.Arguments);
            int state = double.IsInfinity(value) ? int.MinValue : (int)value;
            _controller.SetUnityState(state);
        }

        // PORTED_RVA: 0x4b12364
        private IEntity GetEntity()
        {
            if (ComponentDescription.UseLocationObjectAsEntityForStateAmount && _entityLocationObject != null)
            {
                return _entityLocationObject;
            }

            return _context.Player;
        }

        // PORTED_RVA: 0x4b124b4
        protected override void OnDispose()
        {
            _minimapIconStateObserver.Detach();
            _minimapIconStateObserver.Changed -= OnMinimapIconStateChanged;
            if (_miniMapIconGo != null)
            {
                Object.Destroy(_miniMapIconGo);
            }
        }
    }
}
