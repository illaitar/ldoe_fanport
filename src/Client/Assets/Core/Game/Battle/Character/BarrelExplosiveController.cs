// PORTED_CLASS: Assets.Core.Game.Battle.Character.BarrelExplosiveController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class BarrelExplosiveController : CharacterController
    {
        private BarrelExplosiveContainer _container;
        private bool _isBurn;

        private BarrelExplosiveContainer BarrelContainer
        {
            // PORTED_RVA: 0x4b92834
            get
            {
                if (_container == null)
                {
                    _container = (BarrelExplosiveContainer)CharacterContainer;
                }
                return _container;
            }
        }

        // PORTED_RVA: 0x4b92928
        protected override void OnInit()
        {
            base.OnInit();
            if (Model.IsDead)
            {
                HideBarrel();
            }
            else
            {
                BarrelContainer.SetState(0);
            }
        }

        // PORTED_RVA: 0x4b92bd4
        protected override Bounds GetBounds()
        {
            Vector3 extents = BarrelContainer.Bounds.extents;
            Vector3 position = Model.Position;
            return new Bounds
            {
                center = new Vector3(position.x, 0f, position.z),
                extents = extents
            };
        }

        // PORTED_RVA: 0x4b92c54
        public void DestructionSfx()
        {
            Model.States["lock_attack"].Activate(Model);
            BarrelContainer.SetCharacterMoveActive(false);
            CharacterContainer.MiniMapIconLive.SetSafeActive(false);
            if (CharacterContainer.MiniMapIconCustom != null)
            {
                CharacterContainer.MiniMapIconCustom.SetSafeActive(false);
            }
            BarrelContainer.DestructionSfx.Play();
            BarrelContainer.DeathTransfrom.position = new Vector3(
                BarrelContainer.DeathTransfrom.position.x,
                0f,
                BarrelContainer.DeathTransfrom.position.z);
            Model.Move(Model.Position, Model.Rotation, true, false, false);
            string selfSound = _manager.References.WeaponViews[Model.Weapon.Id].SelfSound;
            _manager.SoundManager.PlaySound(selfSound, CharacterContainer.Transfrom);
        }

        // PORTED_RVA: 0x4b92f98
        protected override void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            base.OnHealthChanged(resource, oldValue, newValue);
            if (IsDead || oldValue <= newValue || _isBurn)
            {
                return;
            }
            _isBurn = true;
            if (BarrelContainer.BurnSfx != null)
            {
                BarrelContainer.BurnSfx.Play();
            }
        }

        // PORTED_RVA: 0x4b93090
        protected override void OnChangeRotation(Vector3 rotation)
        {
            if (!_inited)
            {
                base.OnChangeRotation(rotation);
            }
        }

        // PORTED_RVA: 0x4b930a4
        protected override void CallOnDead()
        {
            base.CallOnDead();
            HideBarrel();
        }

        // PORTED_RVA: 0x4b9297c
        private void HideBarrel()
        {
            Model.States["lock_attack"].Activate(Model);
            Model.States["hidden"].Activate(Model);
            BarrelContainer.SetState(1);
        }

        // PORTED_RVA: 0x4b930c0
        public BarrelExplosiveController()
        {
        }
    }
}
