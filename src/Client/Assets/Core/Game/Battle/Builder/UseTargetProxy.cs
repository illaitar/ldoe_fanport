// PORTED_CLASS: Assets.Core.Game.Battle.Builder.UseTargetProxy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class UseTargetProxy : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        public global::UnityEngine.GameObject ControllerGo;
        private global::Assets.Core.Game.Battle.Target.IUseTargetController _controller;

        // PORTED_RVA: 0x4c4f370
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c4f4d0
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => Controller.LocationObject;
        }

        // PORTED_RVA: 0x4c4f5ec
        public float Radius
        {
            get => Controller.Radius;
        }

        // PORTED_RVA: 0x4c4f698
        public string ControllerTag
        {
            get => Controller.ControllerTag;
        }

        // PORTED_RVA: 0x4c4f744
        public global::UnityEngine.Transform Transform
        {
            get => Controller.Transform;
        }

        // PORTED_RVA: 0x4c4f7f0
        public bool IsInitialized
        {
            get => Controller.IsInitialized;
        }

        // PORTED_RVA: 0x4c4f89c
        public global::UnityEngine.Collider Collider
        {
            get => Controller.Collider;
        }

        // PORTED_RVA: 0x4c4f578
        private global::Assets.Core.Game.Battle.Target.IUseTargetController Controller
        {
            get
            {
                if (_controller == null)
                {
                    _controller = ControllerGo.GetComponent<global::Assets.Core.Game.Battle.Target.IUseTargetController>();
                }

                return _controller;
            }
        }

        // PORTED_RVA: 0x4c4f948
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return Controller.CheckUse(model);
        }

        // PORTED_RVA: 0x4c4f9fc
        private void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(Controller);
        }

        // PORTED_RVA: 0x4c4fa2c
        public UseTargetProxy()
        {
        }
    }
}
