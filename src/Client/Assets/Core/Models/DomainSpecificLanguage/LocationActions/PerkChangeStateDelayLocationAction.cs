// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PerkChangeStateDelayLocationAction
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PerkChangeStateDelayLocationAction : CharacterStateActivateDelayDeactivateLocationAction
    {
        private IPlayerPerkSlot _playerPerkSlotLeft;
        private IPlayerPerkSlot _playerPerkSlotRight;

        // PORTED_RVA: 0x4584738
        public PerkChangeStateDelayLocationAction(ChracterActivateDelayDeactivateLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _playerPerkSlotLeft = context.Player.PerkSlots["left"];
            _playerPerkSlotRight = context.Player.PerkSlots["right"];
        }

        // PORTED_RVA: 0x4584824
        public PerkChangeStateDelayLocationAction(ChracterActivateDelayDeactivateLocationActionDescription description, BattleContext context, IDictionary<string, object> initNode)
            : base(description, context, initNode)
        {
            _playerPerkSlotLeft = context.Player.PerkSlots["left"];
            _playerPerkSlotRight = context.Player.PerkSlots["right"];
        }

        // PORTED_RVA: 0x4584900
        protected override void OnInit()
        {
            base.OnInit();
            _playerPerkSlotLeft.Set += OnPerkSet;
            _playerPerkSlotRight.Set += OnPerkSet;
        }

        // PORTED_RVA: 0x4584a8c
        protected override void Disposed()
        {
            _playerPerkSlotLeft.Set -= OnPerkSet;
            _playerPerkSlotRight.Set -= OnPerkSet;
            base.Disposed();
        }

        // PORTED_RVA: 0x4584c18
        private void OnPerkSet(IPlayerPerkSlot playerPerkSlot, string s)
        {
            Complete();
        }
    }
}
