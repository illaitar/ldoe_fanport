// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.MapRadiusComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class MapRadiusComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb3178
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5fb3180
        public float Radius { get; }

        // PORTED_RVA: 0x5fb3188
        public float AddDepth { get; }

        // PORTED_RVA: 0x5fb3190
        public int State { get; }

        // PORTED_RVA: 0x5fb3198
        public string MapPointerPrefabAddressable { get; }

        // PORTED_RVA: 0x5fb31a0
        public string MapRadiusPrefabAddressable { get; }

        // PORTED_RVA: 0x5fb31a8
        public float PointerEnableDistance { get; }

        // PORTED_RVA: 0x5fb31b0
        public bool IsUpdatableCheck { get; }

        // PORTED_RVA: 0x5fb31b8
        public bool MapRadiusActive { get; }

        // PORTED_RVA: 0x5fb31c0
        public MapRadiusComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Radius = descrNode.GetFloat("radius", 0f);
            AddDepth = descrNode.GetFloat("add_depth", 0f);
            State = descrNode.GetInt("state", 0);
            MapPointerPrefabAddressable = descrNode.GetString("map_pointer_prefab_addressable", string.Empty);
            MapRadiusPrefabAddressable = descrNode.GetString("map_radius_prefab_addressable", string.Empty);
            PointerEnableDistance = descrNode.GetFloat("pointer_enable_distance", 0f);
            IsUpdatableCheck = descrNode.GetBool("is_updatable_check", false);
            MapRadiusActive = descrNode.GetBool("map_radius_active", true);
        }

        // PORTED_RVA: 0x5fb342c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb3430
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
