// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EnterSyncHomeLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class EnterSyncHomeLocationAction : ProxyLocationActionBase<ProxyLocationActionDescription>, ICharacterAndTargetLocationAction, ICharacterLocationAction, ILocationAction, Models.SerializableModels.ISerializableObject, ITargetLocationAction
    {
        private readonly CharacterModel _character;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4557154
            get => _character;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x455715c
            get => _target;
        }

        // PORTED_RVA: 0x4557164
        public EnterSyncHomeLocationAction(ProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x455722c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4557230
        protected override void OnStart()
        {
            _character.States.Deactivate("default");
            _character.States.Activate("busy");
        }

        // PORTED_RVA: 0x4557388
        public override void Update(double deltaTime)
        {
            _character.ChangeSpeed(0f);
            _character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x45573bc
        public void Ack()
        {
            _context.LocationModel.StopOnLeave();
            _context.Player.GlobalMapMovement.SetToSyncLocation();
            Complete();
        }

        // PORTED_RVA: 0x4557440
        public void Fail()
        {
            _context.LocationModel.StopOnLeave();
            _context.Player.GlobalMapMovement.SetToGlobalMap();
            Complete();
        }

        // PORTED_RVA: 0x45574c4
        protected override void Disposed()
        {
        }
    }
}
