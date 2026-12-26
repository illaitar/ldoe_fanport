// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SingleSyncSwithScreenDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SingleSyncSwithScreenDescription
    {
        public readonly Color AnimationColor;
        public readonly float AnimationTime;
        public readonly float WaitAnimationTime;
        public readonly float AnimationBlockerAlpha;
        private readonly IDictionary<string, object> _weaponPlaceOffsets;

        // PORTED_RVA: 0x481fdbc
        public string SingleManPrefabAddressables { get; }

        // PORTED_RVA: 0x481fdc4
        public string SingleWomanPrefabAddressables { get; }

        // PORTED_RVA: 0x481df2c
        public SingleSyncSwithScreenDescription(IDictionary<string, object> node)
        {
            AnimationColor = node.GetColor("animation_color");
            AnimationTime = node.GetFloat("animation_time");
            WaitAnimationTime = node.GetFloat("wait_animation_time");
            AnimationBlockerAlpha = node.GetFloat("animation_blocker_alpha");
            SingleManPrefabAddressables = node.GetString("single_man_prefab_addressables", string.Empty);
            SingleWomanPrefabAddressables = node.GetString("single_woman_prefab_addressables", string.Empty);
            _weaponPlaceOffsets = RawNodeDetacher.DetachRawNode(node.GetNode("weapon_place_offsets"));
        }

        // PORTED_RVA: 0x481fdcc
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x481fdd0
        public Vector3 GetPlaceOffset(string weaponId, string gender)
        {
            IDictionary<string, object> genderNode = _weaponPlaceOffsets.TryGetNode(weaponId).TryGetNode(gender);
            if (genderNode.GetFloatList("place_offset").Count > 0)
            {
                return genderNode.GetVector3("place_offset");
            }
            return Vector3.zero;
        }

        // PORTED_RVA: 0x481fe84
        public Vector3 GetRotationOffset(string weaponId, string gender)
        {
            IDictionary<string, object> genderNode = _weaponPlaceOffsets.TryGetNode(weaponId).TryGetNode(gender);
            if (genderNode.GetFloatList("rotation_offset").Count > 0)
            {
                return genderNode.GetVector3("rotation_offset");
            }
            return Vector3.zero;
        }
    }
}
