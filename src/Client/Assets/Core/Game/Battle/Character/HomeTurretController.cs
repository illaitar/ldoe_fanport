// PORTED_CLASS: Assets.Core.Game.Battle.Character.HomeTurretController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class HomeTurretController : CharacterController
    {
        private readonly int _deathTrigger;
        private readonly int _readyTrigger;
        private IResource _fuel;
        private Coroutine _outOfFuelCoroutine;
        private bool _active;
        private HomeTurretContainer _turretContainer;

        // PORTED_RVA: 0x4bbef48
        protected override void OnInit()
        {
            base.OnInit();
            if (Model.AvatarDescription.Stats.ContainsKey("fuel_ts"))
            {
                _fuel = Model.Stats["fuel_ts"];
                _fuel.AmountChanged += ResourceAmountChanged;
            }
            _health.AmountChanged += ResourceAmountChanged;
            _turretContainer = (HomeTurretContainer)CharacterContainer;
            Model.Stats["base_angle"].SetAmount(Model.Rotation.y);
            UpdateMinimapIcon();
            UpdateByResources();
            Vector3 localPosition = CharacterContainer.Transfrom.localPosition;
            localPosition.y = 0.2f;
            CharacterContainer.Transfrom.localPosition = localPosition;
            StartCoroutine(FreezeLegsWhenPlaced());
        }

        // PORTED_RVA: 0x4bbf884
        private IEnumerator FreezeLegsWhenPlaced()
        {
            while (!StartPositionIsSet)
            {
                yield return null;
            }
            yield return null;
            _turretContainer.FreezeTransform.FreezeRotation = true;
        }

        // PORTED_RVA: 0x4bbf40c
        private void UpdateMinimapIcon()
        {
            if (_turretContainer.MiniMapIconEnemyBase == null)
            {
                return;
            }
            double health = _health.GetAmount();
            bool isFriend = IsFriendIcon();
            if (isFriend)
            {
                _turretContainer.MiniMapIconEnemyBase.SetSafeActive(false);
                if (health <= 0.0)
                {
                    return;
                }
                if (_turretContainer.MiniMapIconCustom != null)
                {
                    _turretContainer.MiniMapIconCustom.SetSafeActive(true);
                }
                else
                {
                    _turretContainer.MiniMapIconLive.SetSafeActive(true);
                }
            }
            else
            {
                if (health > 0.0)
                {
                    _turretContainer.MiniMapIconEnemyBase.SetSafeActive(true);
                }
                _turretContainer.MiniMapIconLive.SetSafeActive(false);
                if (_turretContainer.MiniMapIconCustom != null)
                {
                    _turretContainer.MiniMapIconCustom.SetSafeActive(false);
                }
            }
        }

        // PORTED_RVA: 0x4bbf9d0
        private IEnumerator OutOfFuelCheck()
        {
            yield return new WaitForSeconds((float)(_fuel.GetAmount() - _manager.TsNow.Now + 0.1f));
            UpdateByResources();
            _outOfFuelCoroutine = null;
        }

        // PORTED_RVA: 0x4bbfa64
        private void ResourceAmountChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateByResources();
        }

        // PORTED_RVA: 0x4bbf60c
        private void UpdateByResources()
        {
            if (_health.GetAmount() > 0.0 && (_fuel == null || _fuel.GetAmount() >= _manager.TsNow.Now))
            {
                if (!_active)
                {
                    CharacterContainer.Animator.SetTrigger(_readyTrigger);
                    CharacterContainer.Animator.ResetTrigger(_deathTrigger);
                    _active = true;
                }
            }
            else if (_active)
            {
                CharacterContainer.Animator.ResetTrigger(_readyTrigger);
                CharacterContainer.Animator.SetTrigger(_deathTrigger);
                _active = false;
            }
            if (_fuel != null && _outOfFuelCoroutine == null)
            {
                _outOfFuelCoroutine = StartCoroutine(OutOfFuelCheck());
            }
            UpdateMinimapIcon();
        }

        // PORTED_RVA: 0x4bbf918
        private bool IsFriendIcon()
        {
            return _avatarViewDescription.FriendIconLocations.Contains("*")
                || _avatarViewDescription.FriendIconLocations.Contains(_battleController.Location.Description.Id);
        }

        // PORTED_RVA: 0x4bbfa68
        public void DestructionSfx()
        {
            Model.States["lock_attack"].Activate(Model);
            _turretContainer.SetCharacterMoveActive(false);
            CharacterContainer.MiniMapIconLive.SetSafeActive(false);
            if (CharacterContainer.MiniMapIconCustom != null)
            {
                CharacterContainer.MiniMapIconCustom.SetSafeActive(false);
            }
            _turretContainer.DestructionSfx.Play();
            _turretContainer.DeathTransfrom.position = new Vector3(
                _turretContainer.DeathTransfrom.position.x,
                0f,
                _turretContainer.DeathTransfrom.position.z);
            Model.Move(Model.Position, Model.Rotation, true, false, false);
            string selfSound = _manager.References.WeaponViews[Model.Weapon.Id].SelfSound;
            if (!string.IsNullOrEmpty(selfSound))
            {
                _manager.SoundManager.PlaySound(selfSound, CharacterContainer.Transfrom);
            }
        }

        // PORTED_RVA: 0x4bbfdb4
        public override void Dispose()
        {
            base.Dispose();
            if (_fuel != null)
            {
                _fuel.AmountChanged -= ResourceAmountChanged;
            }
            _health.AmountChanged -= ResourceAmountChanged;
        }

        // PORTED_RVA: 0x4bbff40
        public HomeTurretController()
        {
            _deathTrigger = Animator.StringToHash("Death");
            _readyTrigger = Animator.StringToHash("ActionAttackMeleeFists");
            _active = true;
        }
    }
}
