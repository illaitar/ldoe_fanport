// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.MiniMapPointerComponentController
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public sealed class MiniMapPointerComponentController : ObjectComponentControllerBase<MiniMapPointerComponentDescription, ILocationObject>
    {
        private readonly List<IRequirementObserver> _iconRequirementObservers = new List<IRequirementObserver>();
        private BattleController _battleController;
        private bool _isExploredCached;
        private IRequirementObserver _visibilityRequirementObserver;

        // PORTED_RVA: 0x4b12678
        // PORTED_RVA: 0x4b12728
        public event Action<MiniMapPointerComponentController> ActiveIconChanged;

        // PORTED_RVA: 0x4b127d8
        // PORTED_RVA: 0x4b12888
        public event Action<MiniMapPointerComponentController> ExploredChanged;

        // PORTED_RVA: 0x4b12938
        // PORTED_RVA: 0x4b129e8
        public event Action<MiniMapPointerComponentController> VisibilityChanged;

        // PORTED_RVA: 0x4b12a98
        // PORTED_RVA: 0x4b12b48
        public event Action<MiniMapPointerComponentController> Destroyed;

        // PORTED_RVA: 0x4b12bf8
        public string Id => ComponentDescription.Id;

        // PORTED_RVA: 0x4b12c10
        // PORTED_RVA: 0x4b12c18
        public string ActiveIcon { get; private set; }

        // PORTED_RVA: 0x4b12c20
        public string MapPointerPrefabAddressable => ComponentDescription.MapPointerPrefabAddressable;

        // PORTED_RVA: 0x4b12c38
        public bool CanBeArea => ComponentDescription.CanBeArea;

        // PORTED_RVA: 0x4b12c50
        public float AreaRadius => ComponentDescription.AreaRadius;

        // PORTED_RVA: 0x4b12c68
        public bool IsExplored => ComponentDescription.IsExplored(_context.LocationModel, _locationObject);

        // PORTED_RVA: 0x4b12c98
        public bool HasPointerPositionOffset => ComponentDescription.HasPointerPositionOffset;

        // PORTED_RVA: 0x4b12cb0
        public int Rarity => ComponentDescription.Rarity;

        // PORTED_RVA: 0x4b12cc8
        // PORTED_RVA: 0x4b12cd0
        public bool IsVisibleByRequirement { get; private set; } = true;

        // PORTED_RVA: 0x4b12cd8
        public MiniMapPointerComponentController(BattleContext context, ILocationObjectContainer container, ILocationObject locationObject, MiniMapPointerComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b12dac
        protected override void OnInit()
        {
            _battleController = _context.LocationModel.Context.Player.Context.ModelView.ViewContext.SceneController as BattleController;
            _isExploredCached = IsExplored;
            AttachVisibilityRequirementObserver();
            UpdateActiveIcon();
            AttachIconRequirementObservers();
            _locationObject.DataChanged += OnLocationObjectDataChanged;
            if (_battleController != null)
            {
                _battleController.LocationMinimapComponentsManager.AddPointerComponent(this, _locationObjectContainer.GetTransform());
            }
        }

        // PORTED_RVA: 0x4b134b4
        private void AttachIconRequirementObservers()
        {
            foreach ((string icon, IRequirement requirement) in ComponentDescription.Icons)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, _context.Player, requirement);
                observer.Changed += OnIconRequirementChanged;
                observer.Attach();
                _iconRequirementObservers.Add(observer);
            }
        }

        // PORTED_RVA: 0x4b130e0
        private void AttachVisibilityRequirementObserver()
        {
            IRequirement requirement = ComponentDescription.VisibilityRequirement;
            _visibilityRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, _locationObject, requirement);
            _visibilityRequirementObserver.Changed += OnVisibilityRequirementChanged;
            _visibilityRequirementObserver.Attach();
            IsVisibleByRequirement = _visibilityRequirementObserver.Check();
        }

        // PORTED_RVA: 0x4b13970
        private void DetachVisibilityRequirementObserver()
        {
            if (_visibilityRequirementObserver == null)
            {
                return;
            }

            _visibilityRequirementObserver.Changed -= OnVisibilityRequirementChanged;
            _visibilityRequirementObserver.Detach();
            _visibilityRequirementObserver = null;
        }

        // PORTED_RVA: 0x4b13aec
        private void OnVisibilityRequirementChanged(IRequirementObserver observer)
        {
            bool isVisible = observer.Check();
            if (isVisible != IsVisibleByRequirement)
            {
                IsVisibleByRequirement = isVisible;
                VisibilityChanged?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x4b13bd4
        private void OnIconRequirementChanged(IRequirementObserver observer)
        {
            UpdateActiveIcon();
        }

        // PORTED_RVA: 0x4b13444
        private void UpdateActiveIcon()
        {
            string activeIcon = GetActiveIcon();
            if (ActiveIcon != activeIcon)
            {
                ActiveIcon = activeIcon;
                ActiveIconChanged?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x4b13e04
        private void OnLocationObjectDataChanged()
        {
            bool isExplored = IsExplored;
            if (_isExploredCached != isExplored)
            {
                _isExploredCached = isExplored;
                ExploredChanged?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x4b13bd8
        private string GetActiveIcon()
        {
            foreach ((string icon, IRequirement requirement) in ComponentDescription.Icons)
            {
                if (requirement.Check(_context.Player, _context.Player.Context.Arguments))
                {
                    return icon;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x4b13e4c
        public Vector3 GetPointerWorldPosition(Transform targetObject)
        {
            if (!ComponentDescription.HasPointerPositionOffset)
            {
                return targetObject.position;
            }

            Vector2 offset = ComponentDescription.PointerPositionOffset;
            return targetObject.position + Quaternion.Euler(0f, targetObject.eulerAngles.y, 0f) * new Vector3(offset.x, 0f, offset.y);
        }

        // PORTED_RVA: 0x4b13f40
        public void MarkAsExplored()
        {
            if (IsExplored)
            {
                return;
            }

            ComponentDescription.MarkAsExplored(_context.LocationModel, _locationObject);
            _isExploredCached = true;
            _locationObject.CallDataChanged();
            ExploredChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x4b14040
        protected override void OnDispose()
        {
            DetachIconRequirementObservers();
            DetachVisibilityRequirementObserver();
            _locationObject.DataChanged -= OnLocationObjectDataChanged;
            if (_battleController != null)
            {
                _battleController.LocationMinimapComponentsManager.RemovePointerComponent(this);
            }

            Destroyed?.Invoke(this);
        }

        // PORTED_RVA: 0x4b141c8
        private void DetachIconRequirementObservers()
        {
            foreach (IRequirementObserver observer in _iconRequirementObservers)
            {
                observer.Changed -= OnIconRequirementChanged;
                observer.Detach();
            }

            _iconRequirementObservers.Clear();
        }
    }
}
