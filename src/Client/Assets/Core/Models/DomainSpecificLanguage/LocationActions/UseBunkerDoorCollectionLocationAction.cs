// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseBunkerDoorCollectionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseBunkerDoorCollectionLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private BattleContext _context;
        private ILocationObject _owner;
        private IBuilding _building;

        public IBuilding Building
        {
            // PORTED_RVA: 0x45bfca4
            get => _building;
        }

        // PORTED_RVA: 0x45bfcac
        public UseBunkerDoorCollectionLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _building = (IBuilding)target;
            _context = context;
        }

        // PORTED_RVA: 0x45bfdc0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45bfdc4
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45bfe0c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bfe10
        protected override void Disposed()
        {
        }
    }
}
