// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.ShieldArmedCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class ShieldArmedCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.ShieldCharacterExtensionContainer _container;

        // PORTED_RVA: 0x4bd4cb0
        public ShieldArmedCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _container = _controller.GetComponent<global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.ShieldCharacterExtensionContainer>();
        }

        // PORTED_RVA: 0x4bd4d60
        protected override void OnActivate()
        {
            _controller.Model.OnHit += OnHit;
        }

        // PORTED_RVA: 0x4bd4e3c
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd4e40
        private void OnHit(global::Assets.Core.Models.Characters.CharacterModel character, int damage, global::UnityEngine.Vector3 sourceposition, global::Assets.Core.Models.Weapon.WeaponDescription weaponDescription, int hitstate, string avatarid)
        {
            if (weaponDescription == null)
            {
                return;
            }

            if (!_manager.References.WeaponViews[weaponDescription.Id].HitMarkFx)
            {
                return;
            }

            global::UnityEngine.Vector3 pos = _controller.Model.Position;
            global::UnityEngine.Vector3 forward = global::UnityEngine.Quaternion.Euler(_controller.Model.Rotation) * global::UnityEngine.Vector3.forward;
            if (damage <= 0 && global::UnityEngine.Vector3.Dot(sourceposition - pos, forward) > 0f)
            {
                _container.ReflectBulletSfx.Play();
                _manager.SoundManager.PlaySound("sounds_police_station_shield_damage");
            }
        }

        // PORTED_RVA: 0x4bd5058
        protected override void OnDeactivate()
        {
            if (_controller != null)
            {
                _controller.Model.OnHit -= OnHit;
            }
        }
    }
}
