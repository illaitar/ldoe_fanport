// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ConeSpawnLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ConeSpawnLocationAction : ConeWeaponAttackLocationAction
    {
        private double _delay;
        private bool _spawned;
        private readonly ConeSpawnLocationActionDescription _coneSpawnDescription;

        // PORTED_RVA: 0x454139c
        public ConeSpawnLocationAction(ConeSpawnLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _coneSpawnDescription = description;
        }

        // PORTED_RVA: 0x4541440
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            _delay += deltaTime;
            if (_delay > _coneSpawnDescription.Delay && !_spawned)
            {
                LocationActionDescriptionBase description = _context.References.LocationActions[_coneSpawnDescription.ActionId];
                ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, _context, Character, Target);
                _context.LocationModel.Actions.AddAction(action);
                _spawned = true;
            }
        }
    }
}
