// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.TerminalWatchTowerDecorController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class TerminalWatchTowerDecorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Resources.IResource _resource;
        private global::Assets.Core.Game.Battle.Location.Generation.TerminalWatchTowerDecorContainer TerminalWatchTowerDecorContainer;
        private float _terminalDuration = 120f;
        private global::System.Collections.Generic.Dictionary<string, object> _dict;
        private global::Assets.Core.Models.Property.PrimitiveProperty<bool> _usable;
        private global::Assets.Core.Models.Property.PrimitiveProperty<bool> _loadingComplete;
        private global::Assets.Core.Models.Property.PrimitiveProperty<bool> _disableUse;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;

        // PORTED_RVA: 0x4ae0710
        // PORTED_RVA: 0x4ae07c0
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4adf9f0
        public float Radius => 1f;

        // PORTED_RVA: 0x4adf9f8
        public string ControllerTag => "terminal_watch_tower";

        // PORTED_RVA: 0x4adfa38
        public global::UnityEngine.Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4adfa50
        // PORTED_RVA: 0x4adfa58
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4adfa60
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4adfa78
        public bool LoadingComplete => _loadingComplete.Value;

        // PORTED_RVA: 0x4adfa94
        public bool Usable => _usable.Value;

        // PORTED_RVA: 0x4adfab0
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _dict = new Dictionary<string, object>();
            base.Init(manager, battleController, location, view);
            TerminalWatchTowerDecorContainer = (TerminalWatchTowerDecorContainer)Container;
            _resource = GameManager.Player.Resources["tier"];
            _resource.AmountChanged += ResourceOnAmountChanged;
            if (_resource.GetAmount() >= 1.0)
            {
                foreach (Transform transform in TerminalWatchTowerDecorContainer.TerminalProgressTransform)
                {
                    Vector3 localScale = transform.localScale;
                    localScale.z = 1f;
                    transform.localScale = localScale;
                }
            }
            SimpleLocationObject simpleLocationObject = (SimpleLocationObject)LocationObject;
            _usable = simpleLocationObject.SetAsPrimitiveProperty("usable", false);
            _loadingComplete = simpleLocationObject.SetAsPrimitiveProperty("loading_complete", false);
            _disableUse = simpleLocationObject.SetAsPrimitiveProperty("disable_use", false);
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            _disableUse.Changed += OnDisableChanged;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ae01cc
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4ae0214
        protected override string GetLocationObjectId()
        {
            return "terminal_watch_tower";
        }

        // PORTED_RVA: 0x4ae0254
        private void OnDisableChanged(global::Assets.Core.Models.Property.IProperty property)
        {
            _usable.Value = false;
        }

        // PORTED_RVA: 0x4ae0294
        private void ResourceOnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            if (GameManager.References.Requirements["watch_tower_decor_usability"].Requirement.Check(GameManager.Player, GameManager.EntityContext.Arguments))
            {
                _usable.Value = true;
            }
            StartCoroutine(PlayFx());
        }

        // PORTED_RVA: 0x4ae0478
        // PORTED_RVA: 0x4ae08a0
        private global::System.Collections.IEnumerator PlayFx()
        {
            foreach (ScaleAnimation scaleAnimation in TerminalWatchTowerDecorContainer.TerminalProgress)
            {
                scaleAnimation.Duration = _terminalDuration;
                scaleAnimation.Play();
            }
            yield return new WaitForSeconds(_terminalDuration);
            _loadingComplete.Value = true;
        }

        // PORTED_RVA: 0x4ae0274
        public void DusableUse()
        {
            _usable.Value = false;
        }

        // PORTED_RVA: 0x4ae050c
        public override void Dispose()
        {
            if (IsInitialized)
            {
                IsInitialized = false;
                DisposeLocationObject();
                _resource.AmountChanged -= ResourceOnAmountChanged;
                _disableUse.Changed -= OnDisableChanged;
                if (_actualBounds != null)
                {
                    _actualBounds.UpdateProperty -= OnUpdateBounds;
                }
            }
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ae0870
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _usable.Value;
        }

        // PORTED_RVA: 0x4ae088c
        public TerminalWatchTowerDecorController()
        {
        }
    }
}
