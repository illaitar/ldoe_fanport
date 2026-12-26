// PORTED_CLASS: Assets.Core.Game.Battle.Target.UsePointLyingObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class UsePointLyingObjectController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        [global::UnityEngine.SpaceAttribute]
        public float UseRadius;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Collider UseCollider;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform UseTransform;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _battleContext;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectModel _locationObjectModel;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;
        private bool _isActive;

        // PORTED_RVA: 0x4a771ac
        // PORTED_RVA: 0x4a7725c
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a7730c
        // PORTED_RVA: 0x4a77314
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4a7731c
        public global::UnityEngine.Collider Collider
        {
            get => UseCollider;
        }

        // PORTED_RVA: 0x4a77324
        public float Radius
        {
            get => UseRadius;
        }

        // PORTED_RVA: 0x4a7732c
        public string ControllerTag
        {
            get => _locationObjectModel?.LocationObjectId;
        }

        // PORTED_RVA: 0x4a77344
        public global::UnityEngine.Transform Transform
        {
            get => UseTransform;
        }

        // PORTED_RVA: 0x4a7734c
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => _locationObjectModel;
        }

        // PORTED_RVA: 0x4a77354
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel)
        {
            _battleContext = context;
            _locationObjectModel = locationObjectModel;
            _usePoint = new global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>(UseTransform.position);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4a774b8
        public void SetActive(bool active)
        {
            _isActive = active;
            if (!active)
            {
                return;
            }

            _locationObjectModel.SetProperty("use_point", _usePoint);
            global::Assets.Core.Models.Property.IPrimitiveProperty<global::UnityEngine.Bounds> boundsProperty =
                _locationObjectModel.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<global::UnityEngine.Bounds>>("bounds");
            boundsProperty.Value = UseCollider.bounds;
        }

        // PORTED_RVA: 0x4a7763c
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!IsInitialized || !_isActive)
            {
                return false;
            }

            global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObjectChecker.ILocationObjectChecker> checkers =
                _battleContext.References.LocationObjectCheckers;
            global::System.Collections.Generic.List<string> checkerIds =
                global::Assets.Core.Models.Users.LocationObject.ProducerInteractionUse.UseSelectCheckers(_battleContext, _locationObjectModel, _locationObjectModel.Description);
            foreach (string checkerId in checkerIds)
            {
                if (!checkers[checkerId].Check(_battleContext, _battleContext.Player.Character, _locationObjectModel, global::Assets.Core.Models.Users.Reasoner.EmptyReasoner.Default))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x4a77928
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return UseTransform.position;
        }

        // PORTED_RVA: 0x4a77940
        public override void Dispose()
        {
            IsInitialized = false;
            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }
            _usePoint = null;
            _locationObjectModel = null;
            if (OnDestroyObject != null)
            {
                OnDestroyObject(this);
            }
        }

        // PORTED_RVA: 0x4a77a38
        public UsePointLyingObjectController()
        {
        }
    }
}
