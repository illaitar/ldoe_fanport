// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.StartPoseCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class StartPoseCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private const string AnimationKey = "start_pose_anim";
        private const string IndexKey = "start_pose_index";

        // PORTED_RVA: 0x4bd5730
        public StartPoseCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd57a8
        protected override void OnActivate()
        {
            global::Kefir.Blackboard.Blackboard blackboard = _controller.Model.Blackboard;
            if (blackboard == null)
            {
                return;
            }

            if (!blackboard.TryGetBoxed(AnimationKey, out object animObj) || !(animObj is string anim) || string.IsNullOrEmpty(anim))
            {
                return;
            }

            int index = blackboard.TryGetBoxed(IndexKey, out object indexObj) && indexObj is int i ? i : 0;
            _controller.CharacterContainer.AnimatorController.StartAction(global::UnityEngine.Animator.StringToHash(anim), index, 1f);
        }

        // PORTED_RVA: 0x4bd58f4
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd58f8
        protected override void OnDeactivate()
        {
        }
    }
}
