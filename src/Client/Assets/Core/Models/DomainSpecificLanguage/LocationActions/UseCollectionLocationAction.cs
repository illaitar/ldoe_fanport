// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseCollectionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseCollectionLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private readonly IBuilding _building;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45c0f50
            get => _character;
        }

        public IBuilding Building
        {
            // PORTED_RVA: 0x45c0f58
            get => _building;
        }

        // PORTED_RVA: 0x45c0f60
        public UseCollectionLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
            _building = (IBuilding)target;
        }

        // PORTED_RVA: 0x45c10a4
        protected override void OnInit()
        {
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45c116c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45c11b4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45c11b8
        protected override void Disposed()
        {
        }
    }
}
