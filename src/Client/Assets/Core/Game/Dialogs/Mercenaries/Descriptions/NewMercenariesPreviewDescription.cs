// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesPreviewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenariesPreviewDescription : Description
    {
        public int MinAvailableLevel { get; }
        public string PreviewPrefab { get; }
        public string PreviewWeaponStack { get; }
        public IDictionary<string, string> WeaponSlots { get; }
        public Vector3 DualWeaponPosition { get; }
        public Vector3 DualWeaponRotation { get; }

        // PORTED_RVA: 0x4fc8454
        public NewMercenariesPreviewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            MinAvailableLevel = descrNode.GetInt("min_available_level", 0);
            PreviewPrefab = descrNode.GetString("preview_prefab", "");
            PreviewWeaponStack = descrNode.GetString("preview_weapon_stack", "");
            WeaponSlots = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("slots"))
            {
                WeaponSlots.Add(pair.Key, pair.Value.ToString());
            }
            DualWeaponPosition = descrNode.GetVector3("dual_weapon_position", Vector3.zero);
            DualWeaponRotation = descrNode.GetVector3("dual_weapon_rotation", Vector3.zero);
        }
    }
}
