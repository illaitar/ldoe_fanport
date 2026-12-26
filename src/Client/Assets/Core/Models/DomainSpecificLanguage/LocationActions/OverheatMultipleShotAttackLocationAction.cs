// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OverheatMultipleShotAttackLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OverheatMultipleShotAttackLocationAction : OverheatWeaponLocationAction<OverheatMultipleShotAttackLocationActionDescription>
    {
        private int _shotCount;
        private bool _startActionWithOverheat;

        // PORTED_RVA: 0x4583610
        public OverheatMultipleShotAttackLocationAction(OverheatMultipleShotAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4583688
        protected override void OnStart()
        {
            base.OnStart();
            if (_overheatStack.CheckTemperatureMin())
            {
                _overheatStack.SetCurrentOverheatState(false);
            }

            if (_overheatStack.IsOverheat)
            {
                _startActionWithOverheat = true;
            }
        }

        // PORTED_RVA: 0x4583718
        protected override void OnOverheatInventoryStack()
        {
            base.OnOverheatInventoryStack();
            Complete();
        }

        // PORTED_RVA: 0x4583788
        protected override void Shoot(double deltaTime)
        {
            if (_startActionWithOverheat)
            {
                Complete();
                return;
            }

            _localElapsedTime += deltaTime;
            LookAtTarget();
            if ((_shotCount == 0 && _localElapsedTime >= _attackDamageTime) || IsCanHit())
            {
                CallShooting();
                bool critical = false;
                bool blankShot = false;
                CheckHitFlags(ref critical, ref blankShot);
                AcceptHit(critical, blankShot);
                UpdateShotCount();
                FinalHit();
                if (WeaponSwitchedState != WeaponState.Broken)
                {
                    _overheatStack.AddHeat(Description.HeatPerShot);
                }
            }
        }

        // PORTED_RVA: 0x4583948
        private void CheckHitFlags(ref bool critical, ref bool blankShot)
        {
            bool hasTargetAndSight = HasTarget() && !CheckWalls(GetTargetPosition(), Character.Position);

            if (!CheckHitTheTarget() && hasTargetAndSight)
            {
                if (_weaponStack != null)
                {
                    DecreaseDurability();
                }

                WeaponsFatigue();
                CallMissRound();
            }
            else if (hasTargetAndSight)
            {
                critical = HasCritical();
                HitBehaviour(Character.Position, _weaponDescription, HitState, critical);
                if (_weaponStack != null)
                {
                    DecreaseDurability();
                }

                WeaponsFatigue();
                _isFollowTargetRotation = false;
                return;
            }

            blankShot = true;
        }

        // PORTED_RVA: 0x4583b54
        private void UpdateShotCount()
        {
            _shotCount++;
            if (_shotCount >= Description.ShotCount)
            {
                Character.SetNextAttackTs(Character.NextAttackTs - _elapsedTime);
            }
        }

        // PORTED_RVA: 0x4583be0
        protected override bool CheckOverheatCondition()
        {
            return base.CheckOverheatCondition() || _shotCount >= Description.ShotCount;
        }

        // PORTED_RVA: 0x4583c60
        protected override bool CheckActionCancel()
        {
            float sqrDist = HasAnyTarget ? (GetTargetPosition() - Character.Position).sqrMagnitude : 0f;
            return Character.IsDead ||
                   _sqrRangeWeapon < sqrDist ||
                   WeaponSwitchedState == WeaponState.Broken ||
                   _overheatStack == null ||
                   _defecate.GetAmount() >= _defecate.Maximum ||
                   _initHasTarget != _hasTargetState.Activated ||
                   _shotCount >= Description.ShotCount;
        }
    }
}
