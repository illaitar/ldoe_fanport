// PORTED_CLASS: Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DragBoxObjects.Views
{
    public sealed class DragBoxObjectView
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string LootTitleSprite { get; private set; }
        public string LidIcon { get; private set; }
        public bool ShowMinimapPointer { get; private set; }
        public Vector2 RotationRandom { get; private set; }
        public float TranslateRandom { get; private set; }
        public string PoolId { get; private set; }
        public string HysteresisZoneLocationActionId { get; private set; }
        public bool IsInfection { get; private set; }
        public string DropSound { get; private set; }
        public Vector3 Size { get; private set; }
        public string PrefabBundle { get; }
        public int Rarity { get; }

        // PORTED_RVA: 0x5dfc768
        public DragBoxObjectView(string id, IDictionary<string, object> node)
        {
            Id = id;
            Name = node.GetString("title_name", "");
            LootTitleSprite = node.GetString("title_icon", "");
            LidIcon = node.GetString("lid_icon", "");
            ShowMinimapPointer = node.GetBool("show_minimap_pointer", false);
            PrefabBundle = node.GetString("prefab_bundle", "");
            PoolId = node.GetString("pool_id", "");
            RotationRandom = GetVector2(node.GetFloatList("rotation_random"));
            TranslateRandom = node.GetFloat("translate_random", 0f);
            IsInfection = node.GetBool("is_infection", false);
            HysteresisZoneLocationActionId = node.GetString("hysteresis_zone_location_action_id", "");
            DropSound = node.GetString("drop_sound", "");
            Size = node.GetVector3("size", default);
            Rarity = node.GetInt("rarity", -1);
        }

        // PORTED_RVA: 0x5dfcb10
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5dfca94
        private Vector2 GetVector2(List<float> list)
        {
            return new Vector2(list[0], list[1]);
        }

        // PORTED_RVA: 0x5dfcb14
        public bool ShouldShowMinimapPointer(bool arePointersEnabledOnCurrentLocation, bool isIconRequired)
        {
            if (!ShowMinimapPointer || !arePointersEnabledOnCurrentLocation)
            {
                return false;
            }
            if (isIconRequired)
            {
                return !string.IsNullOrEmpty(LidIcon);
            }
            return true;
        }
    }
}
