// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.DamageWithPushResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class DamageWithPushResolverDescription : LocationActionResolverDescription
    {
        private readonly string _damageAction;
        private readonly string _pushAction;
        private readonly string _tsPropertyId;
        private readonly double _cooldown;

        // PORTED_RVA: 0x6070ec4
        public DamageWithPushResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _damageAction = descrNode.GetString("damage_action", "");
            _pushAction = descrNode.GetString("push_action", "");
            _tsPropertyId = descrNode.GetString("ts_property_id", "last_damage_with_push_ts");
            _cooldown = descrNode.GetDouble("cooldown", 0.0);
        }

        // PORTED_RVA: 0x6071028
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (!CheckCooldown(context, target))
            {
                return;
            }

            SetCooldown(context, target);
            AddActionToLocation(_damageAction, context, owner, target);

            if (!string.IsNullOrEmpty(_pushAction) && target is CharacterModel character && character.CanBeStunned())
            {
                AddActionToLocation(_pushAction, context, owner, target);
            }
        }

        // PORTED_RVA: 0x6071118
        private bool CheckCooldown(BattleContext context, ILocationObject target)
        {
            if (target.TryGetProperty(_tsPropertyId, out IPrimitiveProperty<double> prop))
            {
                return prop.Value < context.TsNow.Now;
            }

            return true;
        }

        // PORTED_RVA: 0x6071304
        private void SetCooldown(BattleContext context, ILocationObject target)
        {
            double nextTs = context.TsNow.Now + _cooldown;
            if (target.TryGetProperty(_tsPropertyId, out IPrimitiveProperty<double> prop))
            {
                prop.Value = nextTs;
            }
            else
            {
                target.SetProperty(_tsPropertyId, new NonSerializableProperty<double>(nextTs));
            }
        }

        // PORTED_RVA: 0x60715bc
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return string.Empty;
        }
    }
}
