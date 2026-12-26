// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackObjectLocationAction
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AttackObjectLocationAction : ObjectLocationActionBase
    {
        private readonly CharacterModel _characterOwner;

        // PORTED_RVA: 0x451f40c
        public AttackObjectLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _characterOwner = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x451f4c0
        protected override bool Interact()
        {
            ILocationObject target = GetTarget();
            if (target != null && _characterOwner.IsWeaponActivated)
            {
                if (target.CallAttack(_owner))
                {
                    _context.ManagerModelView.GameEventsManager.TriggerEvent(
                        new LocationObjectInteractedEventData(target.LocationObjectId, "attack"));
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x451f67c
        private bool IsTimeToAttack()
        {
            return _context.TsNow.Now >= _characterOwner.NextAttackTs;
        }

        // PORTED_RVA: 0x451f73c
        protected override Vector3 GetTargetPosition(Vector3 characterPosition, ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x451f880
        protected override string GetActionStateId()
        {
            return "attacking";
        }

        // PORTED_RVA: 0x451f8c0
        protected override string GetPressedStateId()
        {
            return "attack_pressed";
        }

        // PORTED_RVA: 0x451f900
        protected virtual float GetAttackRange(BattleContext context, CharacterModel character)
        {
            return context.References.WeaponStatAmounts["attack_range"].Generate(
                context.Player,
                character.Weapon,
                character.WeaponStack);
        }

        // PORTED_RVA: 0x451fa2c
        protected override bool CheckNeedToMove()
        {
            Vector3 charPos = _characterOwner.Position;
            ILocationObject target = GetTarget();
            Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            float attackRange = GetAttackRange(_context, _characterOwner);
            Vector3 delta = charPos - targetPos;
            float sqrDist = delta.sqrMagnitude;
            if (sqrDist <= attackRange * attackRange)
            {
                return false;
            }

            float dist = Mathf.Sqrt(sqrDist);
            float t = (dist - attackRange) / dist;
            Vector3 checkPoint = targetPos + delta * t;
            Bounds bounds = target.GetProperty<ActualProperty<Bounds>>("bounds").Value;
            return !bounds.Contains(checkPoint);
        }

        // PORTED_RVA: 0x451fd88
        protected override ILocationObject GetTarget()
        {
            return _characterOwner.CurrentTarget.Item;
        }
    }
}
