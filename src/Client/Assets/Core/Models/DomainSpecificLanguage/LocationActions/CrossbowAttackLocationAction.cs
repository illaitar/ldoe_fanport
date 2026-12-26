// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CrossbowAttackLocationAction
using System;
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CrossbowAttackLocationAction : WeaponAttackLocationAction<CrossbowAttackLocationActionDescription>
    {
        private double _sqrRangeWeapon;
        private bool _missShoot;

        // PORTED_RVA: 0x45438ac
        public event ArrowLaunchHandler OnArrowLaunched;

        public bool ShotComplete
        {
            // PORTED_RVA: 0x45439e4
            get;
            // PORTED_RVA: 0x45439ec
            private set;
        }

        public double LocalElapsedTime
        {
            // PORTED_RVA: 0x45439f4
            get;
            // PORTED_RVA: 0x45439fc
            private set;
        }

        // PORTED_RVA: 0x4543a04
        public CrossbowAttackLocationAction(CrossbowAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4543a7c
        protected override void OnInit()
        {
            base.OnInit();
            LocalElapsedTime = 0.0;
            ShotComplete = false;
            _missShoot = false;
            float attackRange = _context.References.WeaponStatAmounts["attack_range"].Generate(_context.Player, Character.Weapon, _weaponStack);
            _sqrRangeWeapon = (attackRange + 0.5) * (attackRange + 0.5);
        }

        // PORTED_RVA: 0x4543bf4
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            LocalElapsedTime += deltaTime;
            CallOnUpdate(deltaTime);
            LookAtTarget();
            if (!ShotComplete)
            {
                if (_elapsedTime < _attackDamageTime)
                {
                    return;
                }

                bool miss = !HasTarget() || CheckWalls(GetTargetPosition(), Character.Position);
                _missShoot = _missShoot || TargetIsOutOfRange();
                ArrowLocationAction arrow;
                if (!miss)
                {
                    int damage = (int)Math.Round((double)CalculateDamage(Weapon, Target, HasCritical()));
                    ArrowLocationActionDescription arrowDescription = _context.References.LocationActions.Get<ArrowLocationActionDescription>(Description.ArrowHitAction);
                    arrow = new HitArrowLocationAction(arrowDescription, _player, _location, Character, Target, Description.ArrowSpeed, damage, HitState, _isPlayer, Weapon, _weaponStack, _context.AnalyticsManager);
                    if (_weaponStack != null)
                    {
                        DecreaseDurability();
                    }
                }
                else
                {
                    ArrowLocationActionDescription arrowDescription = _context.References.LocationActions.Get<ArrowLocationActionDescription>(Description.ArrowMissAction);
                    arrow = new MissArrowLocationAction(arrowDescription, _player, _location, Character, Description.ArrowSpeed);
                    if (_missShoot && HasAnyTarget)
                    {
                        CallMissRound();
                    }
                }

                _location.Actions.AddAction(arrow);
                CallLaunch(arrow);
                Weapon.WeaponFatigueReward.Award(Character, WeaponAttackArguments);
                double prevElapsed = _elapsedTime;
                ShotComplete = true;
                CastCompleted = true;
                LocalElapsedTime = 0.0;
                _elapsedTime -= _attackDamageTime;
                if (prevElapsed < _attackDamageTime)
                {
                    return;
                }
            }

            if (_elapsedTime >= _attackEndingTime)
            {
                _elapsedTime -= _attackEndingTime;
                Character.SetNextAttackTs(Character.NextAttackTs - _elapsedTime);
                Complete();
            }
        }

        // PORTED_RVA: 0x45441fc
        private bool TargetIsOutOfRange()
        {
            double sqrDist = 0.0;
            if (HasAnyTarget)
            {
                sqrDist = (GetTargetPosition() - Character.Position).sqrMagnitude;
            }
            return sqrDist > _sqrRangeWeapon;
        }

        // PORTED_RVA: 0x45442d8
        private void CallLaunch(ArrowLocationAction arrow)
        {
            OnArrowLaunched?.Invoke(arrow);
        }
    }
}
