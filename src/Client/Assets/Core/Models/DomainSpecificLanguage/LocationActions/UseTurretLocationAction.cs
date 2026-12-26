// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseTurretLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseTurretLocationAction : SimpleCharacterLocationActionBase<SimpleLocationActionDescription>
    {
        private readonly TurretBuilding _turret;

        public TurretBuilding Turret
        {
            // PORTED_RVA: 0x45cbd28
            get => _turret;
        }

        // PORTED_RVA: 0x45cbd30
        public UseTurretLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _turret = (TurretBuilding)target;
        }
    }
}
