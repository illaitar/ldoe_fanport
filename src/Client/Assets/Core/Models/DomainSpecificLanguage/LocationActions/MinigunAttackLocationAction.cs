// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MinigunAttackLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MinigunAttackLocationAction : OverheatWeaponLocationAction<WeaponAttackLocationActionDescription>
    {
        // PORTED_RVA: 0x45721dc
        public MinigunAttackLocationAction(WeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4572254
        protected override void Shoot(double deltaTime)
        {
            _localElapsedTime += deltaTime;
            if (IsCanHit())
            {
                CallShooting();
                bool critical = false;
                bool blankShot = false;
                CheckHitFlags(ref critical, ref blankShot);
                AcceptHit(critical, blankShot);
                FinalHit();
            }

            if (WeaponSwitchedState != WeaponState.Broken)
            {
                _overheatStack.AddHeat(deltaTime);
            }
        }

        // PORTED_RVA: 0x4572380
        private void CheckHitFlags(ref bool critical, ref bool blankShot)
        {
            bool hasTargetAndSight = HasAnyTarget &&
                !(IsObjectTarget ? DamageableTarget.IsDead : Target.IsDead) &&
                !CheckWalls(GetTargetPosition(), Character.Position);

            if (!CheckHitTheTarget() && hasTargetAndSight)
            {
                if (_weaponStack != null)
                {
                    DecreaseDurability();
                }

                WeaponsFatigue();
                CallMissRound();
                blankShot = true;
                return;
            }

            if (hasTargetAndSight)
            {
                if (_weaponStack != null)
                {
                    DecreaseDurability();
                }

                critical = MakeHit();
                _weaponDescription.WeaponFatigueReward.Award(Character, WeaponAttackArguments);
                return;
            }

            blankShot = true;
        }

        // PORTED_RVA: 0x4572620
        private bool MakeHit()
        {
            if (IsObjectTarget)
            {
                bool critical = HasCritical();
                HitObjectBehaviour(Character.Position, _weaponDescription, critical);
                return critical;
            }

            bool isCritical = _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments) &&
                              _weaponDescription.CriticalTargetRequirement.Check(Target, WeaponAttackArguments);
            HitBehaviour(Character.Position, _weaponDescription, HitState, isCritical);
            return isCritical;
        }

        // PORTED_RVA: 0x4572844
        protected override bool CheckActionCancel()
        {
            float sqrDist = HasAnyTarget ? (GetTargetPosition() - Character.Position).sqrMagnitude : 0f;
            bool notAttacking = _isFollowTargetRotation && !_autoState.Activated && !_attackPressedState.Activated;
            bool shouldCancel = Character.IsDead ||
                                _sqrRangeWeapon < sqrDist ||
                                (WeaponSwitchedState != WeaponState.Broken &&
                                 (_overheatStack == null || _defecate.GetAmount() >= _defecate.Maximum));

            return shouldCancel || notAttacking || _initHasTarget != _hasTargetState.Activated;
        }
    }
}
