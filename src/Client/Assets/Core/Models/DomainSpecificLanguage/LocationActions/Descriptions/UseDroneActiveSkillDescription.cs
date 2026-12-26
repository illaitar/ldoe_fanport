// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.UseDroneActiveSkillDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class UseDroneActiveSkillDescription : LocationActionDescriptionBase
    {
        public string ItemSlot
        {
            // PORTED_RVA: 0x45e6a6c
            get;
        }

        public string ActivateState
        {
            // PORTED_RVA: 0x45e6a74
            get;
        }

        public bool Inverted
        {
            // PORTED_RVA: 0x45e6a7c
            get;
        }

        public float SneakThrowBoundTime
        {
            // PORTED_RVA: 0x45e6a84
            get;
        }

        public string PointOfInterestId
        {
            // PORTED_RVA: 0x45e6a8c
            get;
        }

        public IAmount MaxDistance
        {
            // PORTED_RVA: 0x45e6a94
            get;
        }

        public float MaxOffsetFromNavmesh
        {
            // PORTED_RVA: 0x45e6a9c
            get;
        }

        public string[] RaycastLayers
        {
            // PORTED_RVA: 0x45e6aa4
            get;
        }

        public bool IsSneakThrowSupported
        {
            // PORTED_RVA: 0x45e6aac
            get => SneakThrowBoundTime > 0f;
        }

        public string DroneAvatarId
        {
            // PORTED_RVA: 0x45e6abc
            get;
        }

        // PORTED_RVA: 0x45e6ac4
        public UseDroneActiveSkillDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ItemSlot = descrNode.GetString("item_slot");
            ActivateState = descrNode.GetString("activate_state");
            Inverted = descrNode.GetBool("inverted");
            SneakThrowBoundTime = descrNode.GetFloat("sneak_throw_bound_time");
            PointOfInterestId = descrNode.GetString("point_of_interest_id");
            RaycastLayers = descrNode.GetStringList("raycast_layers").ToArray();
            MaxDistance = BuildTypedDescription<IAmount>(descrNode.GetValue("max_distance", 0));
            MaxOffsetFromNavmesh = descrNode.GetFloat("max_offset_from_navmesh", 0.4f);
            DroneAvatarId = descrNode.GetString("drone_avatar_id");
        }
    }
}
