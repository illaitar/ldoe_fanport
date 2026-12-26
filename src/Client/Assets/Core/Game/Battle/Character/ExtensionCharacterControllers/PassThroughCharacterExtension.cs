// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.PassThroughCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class PassThroughCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private const string NonCollisionLayer = "CharacterNonCollision";
        private global::UnityEngine.GameObject _body;
        private int _layer;
        private global::UnityEngine.Collider _decorCollider;
        private bool _decorColliderEnabled;

        // PORTED_RVA: 0x4bd4194
        public PassThroughCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd420c
        protected override void OnActivate()
        {
            LetCharactersThrough();
            LetTransportThrough();
        }

        // PORTED_RVA: 0x4bd43dc
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd43e0
        protected override void OnDeactivate()
        {
            RestoreBodyLayer();
            RestoreDecorCollider();
        }

        // PORTED_RVA: 0x4bd4224
        private void LetCharactersThrough()
        {
            global::UnityEngine.CharacterController characterMove = _controller.CharacterContainer.CharacterMove;
            if (characterMove == null)
            {
                return;
            }

            _body = characterMove.gameObject;
            _layer = _body.layer;
            _body.layer = global::UnityEngine.LayerMask.NameToLayer(NonCollisionLayer);
        }

        // PORTED_RVA: 0x4bd431c
        private void LetTransportThrough()
        {
            global::UnityEngine.Collider decorCollider = _controller.CharacterContainer.DecorPhysicsCollider;
            if (decorCollider == null)
            {
                return;
            }

            _decorCollider = decorCollider;
            _decorColliderEnabled = decorCollider.enabled;
            decorCollider.enabled = false;
        }

        // PORTED_RVA: 0x4bd43f8
        private void RestoreBodyLayer()
        {
            if (_body == null)
            {
                return;
            }

            _body.layer = _layer;
            _body = null;
        }

        // PORTED_RVA: 0x4bd4494
        private void RestoreDecorCollider()
        {
            if (_decorCollider == null)
            {
                return;
            }

            _decorCollider.enabled = _decorColliderEnabled;
            _decorCollider = null;
        }
    }
}
