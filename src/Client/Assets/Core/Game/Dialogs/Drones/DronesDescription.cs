// PORTED_CLASS: Assets.Core.Game.Dialogs.Drones.DronesDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Drones
{
    public class DronesDescription : Description
    {
        // PORTED_RVA: 0x51f32c8
        public Descriptions<ClientDroneDescription> Drones { get; }

        // PORTED_RVA: 0x51f32d0
        public IDictionary<string, string> WeaponStackToDroneMap { get; }

        // PORTED_RVA: 0x51f32d8
        public DronesDescription(IDictionary<string, object> descrNode)
            : base("drones", descrNode)
        {
            Drones = CreateDescriptions<ClientDroneDescription>(descrNode.GetNode("drones"));
            WeaponStackToDroneMap = descrNode.TryGetDictionary("weapon_stack_to_drone_map");
        }

        // PORTED_RVA: 0x51f33ac
        public ClientDroneDescription GetDroneDescriptionByWeaponStackId(string stackId)
        {
            return Drones[WeaponStackToDroneMap[stackId]];
        }
    }
}
