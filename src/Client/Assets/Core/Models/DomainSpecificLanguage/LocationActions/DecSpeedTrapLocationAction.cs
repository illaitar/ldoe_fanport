// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DecSpeedTrapLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DecSpeedTrapLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private CharacterModel _character;

        // PORTED_RVA: 0x454a0fc
        public DecSpeedTrapLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x454a1c4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x454a1c8
        protected override void OnStart()
        {
            _character.DecSpeedTrapState();
            Complete();
        }

        // PORTED_RVA: 0x454a224
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x454a228
        protected override void Disposed()
        {
        }
    }
}
