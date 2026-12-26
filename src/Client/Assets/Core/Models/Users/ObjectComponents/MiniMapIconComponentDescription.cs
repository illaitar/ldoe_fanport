// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.MiniMapIconComponentDescription
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class MiniMapIconComponentDescription : ObjectComponentDescription, IBuildingComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5fb3434
        public string MinimapIconPrefabAddressable { get; }

        // PORTED_RVA: 0x5fb343c
        public MinimapDepthLayer DepthLayer { get; }

        // PORTED_RVA: 0x5fb3444
        public float Angle { get; }

        // PORTED_RVA: 0x5fb344c
        public IAmount UnityStateAmount { get; }

        // PORTED_RVA: 0x5fb3454
        public bool UseLocationObjectAsEntityForStateAmount { get; }

        // PORTED_RVA: 0x5fb345c
        public MiniMapIconComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MinimapIconPrefabAddressable = descrNode.GetString("minimap_icon_prefab_addressable", string.Empty);
            Enum.TryParse(descrNode.GetString("depth_layer", string.Empty), out MinimapDepthLayer depthLayer);
            DepthLayer = depthLayer;
            Angle = descrNode.GetFloat("angle", 0f);
            UnityStateAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("unity_state_amount"));
            UseLocationObjectAsEntityForStateAmount = descrNode.GetBool("use_location_object_as_entity_for_state_amount", false);
        }

        // PORTED_RVA: 0x5fb365c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb3660
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
