// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.MiniMapPointerComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public sealed class MiniMapPointerComponentDescription : ObjectComponentDescription, IBuildingComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private const string DefaultPointerPrefabAddressable = "prefab_MiniMapDragBoxPointer";
        private const string PointerPositionOffsetKey = "pointer_position_offset";
        private const string VisibilityRequirementKey = "visibility_requirement";
        private const string ExploredProperty = "explored";
        private const int ExploredValue = 1;

        // PORTED_RVA: 0x5fb3664
        public string MapPointerPrefabAddressable { get; }

        // PORTED_RVA: 0x5fb366c
        public List<(string icon, IRequirement requirement)> Icons { get; }

        // PORTED_RVA: 0x5fb3674
        public bool CanBeArea { get; }

        // PORTED_RVA: 0x5fb367c
        public float AreaRadius { get; }

        // PORTED_RVA: 0x5fb3684
        public bool HasPointerPositionOffset { get; }

        // PORTED_RVA: 0x5fb368c
        public Vector2 PointerPositionOffset { get; }

        // PORTED_RVA: 0x5fb3694
        public int Rarity { get; }

        // PORTED_RVA: 0x5fb369c
        public IRequirement VisibilityRequirement { get; }

        // PORTED_RVA: 0x5fb36a4
        public MiniMapPointerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MapPointerPrefabAddressable = descrNode.GetString("map_pointer_prefab_addressable", DefaultPointerPrefabAddressable);
            AreaRadius = descrNode.GetFloat("area_radius", 0f);
            Rarity = descrNode.GetInt("rarity", -1);
            VisibilityRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode(VisibilityRequirementKey));
            CanBeArea = AreaRadius > 0f;
            HasPointerPositionOffset = descrNode.ContainsKey(PointerPositionOffsetKey);
            PointerPositionOffset = HasPointerPositionOffset
                ? descrNode.GetVector2(PointerPositionOffsetKey, default(Vector2))
                : Vector2.zero;
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("icons");
            Icons = new List<(string, IRequirement)>(nodeList.Count);
            foreach (IDictionary<string, object> item in nodeList)
            {
                string icon = item.GetString("icon", string.Empty);
                IRequirement requirement = BuildTypedDescription<IRequirement>(item.TryGetNode("requirement"));
                Icons.Add((icon, requirement));
            }
        }

        // PORTED_RVA: 0x5fb3d94
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
            SetPropertyId(locationModel, objectModel, ExploredProperty);
        }

        // PORTED_RVA: 0x5fb3df4
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.IntDataItems.Remove(RemovePropertyId(locationModel, objectModel, ExploredProperty));
        }

        // PORTED_RVA: 0x5fb3e88
        public bool IsExplored(LocationModel locationModel, ILocationObject objectModel)
        {
            return GetExploredData(locationModel, objectModel).GetValue() == ExploredValue;
        }

        // PORTED_RVA: 0x5fb3f74
        public void MarkAsExplored(LocationModel locationModel, ILocationObject objectModel)
        {
            GetExploredData(locationModel, objectModel).SetValue(ExploredValue);
        }

        // PORTED_RVA: 0x5fb3ef4
        private DataItem<int> GetExploredData(LocationModel locationModel, ILocationObject objectModel)
        {
            return locationModel.IntDataItems.GetItem(GetExploredPropertyId(locationModel, objectModel), 0);
        }

        // PORTED_RVA: 0x5fb3fe4
        private string GetExploredPropertyId(LocationModel locationModel, ILocationObject objectModel)
        {
            return GetPropertyId(locationModel, objectModel, ExploredProperty);
        }
    }
}
