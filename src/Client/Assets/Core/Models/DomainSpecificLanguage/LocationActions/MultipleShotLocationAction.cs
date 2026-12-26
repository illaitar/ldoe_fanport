// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MultipleShotLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MultipleShotLocationAction : WeaponPerkAttackLocationAction
    {
        private MultipleShotLocationActionDescription _multipleShotDescription;
        private int _shotCount;

        // PORTED_RVA: 0x4576f34
        public MultipleShotLocationAction(MultipleShotLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _multipleShotDescription = description;
        }

        // PORTED_RVA: 0x4576f64
        public override void Update(double deltaTime)
        {
            LookAtTarget();
            _elapsedTime += deltaTime;
            if (_elapsedTime >= _attackDamageTime)
            {
                bool hasSight = HasTarget() && !CheckWalls(GetTargetPosition(), Character.Position);
                bool critical;
                bool blankShot;
                if (!CheckHitTheTarget() && hasSight)
                {
                    if (_weaponStack != null)
                    {
                        DecreaseDurability();
                    }

                    WeaponsFatigue();
                    CallMissRound();
                    critical = false;
                    blankShot = true;
                }
                else if (!hasSight)
                {
                    critical = false;
                    blankShot = true;
                }
                else
                {
                    critical = HasCritical();
                    HitBehaviour(Character.Position, _weaponDescription, HitState, critical);
                    if (_weaponStack != null)
                    {
                        DecreaseDurability();
                    }

                    WeaponsFatigue();
                    blankShot = false;
                    _isFollowTargetRotation = false;
                }

                _avatarDescription.AttackReward.Award(Character, WeaponAttackArguments);
                CallHit(critical, blankShot);
                _shotCount++;
                _elapsedTime -= _multipleShotDescription.ShotDelay;
                if (WeaponSwitchedState == WeaponState.Broken)
                {
                    Complete();
                }
            }

            if (_shotCount >= _multipleShotDescription.ShotCount)
            {
                Character.SetNextAttackTs(Character.NextAttackTs - _elapsedTime);
                Complete();
            }

            CallOnUpdate(deltaTime);
        }
    }
}
