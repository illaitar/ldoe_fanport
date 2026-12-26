// PORTED_CLASS: Assets.Core.Game.Battle.Target.DoorTriggerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class DoorTriggerController : global::UnityEngine.MonoBehaviour
    {
        private global::Assets.Core.Models.Avatar.View.AvatarViewDescription _avatarView;

        // PORTED_RVA: 0x4a72e20
        // PORTED_RVA: 0x4a72e28
        public bool Inited { get; private set; }

        // PORTED_RVA: 0x4a72e30
        // PORTED_RVA: 0x4a72e38
        public string ControllerTag { get; private set; }

        // PORTED_RVA: 0x4a72e40
        // PORTED_RVA: 0x4a72e48
        public global::Assets.Core.Models.Characters.CharacterModel CharacterModel { get; private set; }

        // PORTED_RVA: 0x4a72e50
        // PORTED_RVA: 0x4a72e58
        public global::Assets.Core.Game.Battle.Character.CharacterController CharacterController { get; private set; }

        // PORTED_RVA: 0x4a72e60
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            if (Inited)
            {
                return;
            }

            CharacterController = controller;
            CharacterModel = CharacterController.Model;
            _avatarView = manager.References.AvatarsView[CharacterModel.AvatarDescription.Id];
            ControllerTag = _avatarView.UseControllerTag;
            Inited = true;
        }

        // PORTED_RVA: 0x4a72f58
        public void Dispose()
        {
            if (Inited)
            {
                Inited = false;
            }
        }

        // PORTED_RVA: 0x4a72f68
        public DoorTriggerController()
        {
        }
    }
}
