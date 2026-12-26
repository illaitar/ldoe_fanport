// PORTED_CLASS: Assets.Core.Game.Dialogs.Drones.ClientDroneDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.Drones
{
    public class ClientDroneDescription : Description
    {
        // PORTED_RVA: 0x51f23cc
        public string DroneStack { get; }

        // PORTED_RVA: 0x51f23d4
        public string WeaponStack { get; }

        // PORTED_RVA: 0x51f23dc
        public DroneChargeDescription ChargeDescription { get; }

        // PORTED_RVA: 0x51f23e4
        public IAmount BoostDurability { get; }

        // PORTED_RVA: 0x51f23ec
        public IAmount DroneLifetimeState { get; }

        // PORTED_RVA: 0x51f23f4
        public ClientDroneDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DroneStack = descrNode.GetString("drone_stack", string.Empty);
            WeaponStack = descrNode.GetString("weapon_stack", string.Empty);
            ChargeDescription = new DroneChargeDescription(string.Empty, descrNode.GetNode("charge_description"));
            BoostDurability = BuildTypedDescription<IAmount>(descrNode.GetValue("boost_durability", 1));
            DroneLifetimeState = BuildTypedDescription<IAmount>(descrNode.GetValue("drone_lifetime_state", 0));
        }
    }
}
