// PORTED_CLASS: Assets.Core.Models.Companions.CompanionAttackWeaponTask
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionAttackWeaponTask : ProducerValueTask<CompanionAttackWeaponTaskDescription>
    {
        // PORTED_RVA: 0x44f99ac
        public CompanionAttackWeaponTask(CompanionAttackWeaponTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x44f9a0c
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            value = null;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }
            IEntityContext entityContext = Context?.EntityContext;
            if (entityContext == null)
            {
                return false;
            }
            Player player = entityContext.Player;
            if (player == null)
            {
                return false;
            }
            CompanionService companions = player.Companions;
            if (companions == null)
            {
                return false;
            }
            if (!companions.TryResolveId(Context.Get<string>(CompanionBlackboard.CompanionIdKey), Context.Entity, out string companionId))
            {
                return false;
            }
            value = companions.PickAttackWeapon(companionId);
            return value != null;
        }
    }
}
