// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterSpeedUpLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterSpeedUpLocationAction : LocationActionBase<CharacterSpeedUpLocationActionDescription>
    {
        private double _stopDelay;
        private double _timer;
        private ILocationObject _owner;
        private IResource _speedResource;
        private IState _state;
        private IPlayerPerkSlot _playerPerkSlotLeft;
        private IPlayerPerkSlot _playerPerkSlotRight;

        // PORTED_RVA: 0x4536b4c
        public CharacterSpeedUpLocationAction(
            CharacterSpeedUpLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = owner;
            _stopDelay = context.References.Amounts[Description.TimeAmountId].Amount.Generate((IEntity)owner);
            _state = _owner.GetProperty<IStates>("states")["speed_up"];
            _playerPerkSlotLeft = context.Player.PerkSlots["left"];
            _playerPerkSlotRight = context.Player.PerkSlots["right"];
        }

        // PORTED_RVA: 0x4536f24
        protected override void OnInit()
        {
            _state.Activate((IEntity)_owner);
            _playerPerkSlotLeft.Set += OnPerkSet;
            _playerPerkSlotRight.Set += OnPerkSet;
        }

        // PORTED_RVA: 0x4537168
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453716c
        public override void Update(double deltaTime)
        {
            _timer += deltaTime;
            if (_timer >= _stopDelay)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45371e4
        private void OnPerkSet(IPlayerPerkSlot playerPerkSlot, string s)
        {
            Complete();
        }

        // PORTED_RVA: 0x453722c
        protected override void Disposed()
        {
            _playerPerkSlotLeft.Set -= OnPerkSet;
            _playerPerkSlotRight.Set -= OnPerkSet;
            _state.Deactivate((IEntity)_owner);
        }
    }
}
