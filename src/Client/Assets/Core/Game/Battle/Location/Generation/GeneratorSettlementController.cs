// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.GeneratorSettlementController
using Assets.Core.Models.Property;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class GeneratorSettlementController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;

        // PORTED_RVA: 0x4ace688
        // PORTED_RVA: 0x4ace738
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ace0b8
        // PORTED_RVA: 0x4ace0c0
        public string TriggerId { get; private set; }

        // PORTED_RVA: 0x4ace0c8
        public float Radius => 1f;

        // PORTED_RVA: 0x4ace0d0
        public string ControllerTag => "wave_event_generator";

        // PORTED_RVA: 0x4ace110
        public global::UnityEngine.Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ace128
        // PORTED_RVA: 0x4ace130
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ace138
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4ace150
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            TriggerId = "generator_repair";
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ace640
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4ace7e8
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return LocationModel.CheckTrigger(TriggerId);
        }

        // PORTED_RVA: 0x4ace808
        public override void Dispose()
        {
            IsInitialized = false;
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ace8e0
        public GeneratorSettlementController()
        {
        }
    }
}
