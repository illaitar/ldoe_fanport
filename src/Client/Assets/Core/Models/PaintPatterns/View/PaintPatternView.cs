// PORTED_CLASS: Assets.Core.Models.PaintPatterns.View.PaintPatternView
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PaintPatterns.View
{
    public class PaintPatternView : global::Assets.Core.Models.Description.Description
    {
        public HashSet<Vector3> GetOnBikeDirections = new HashSet<Vector3> { Vector3.left, Vector3.right };

        // PORTED_RVA: 0x5e354d0
        public IRequirement ShowRequirement { get; }

        // PORTED_RVA: 0x5e354d8
        public string Icon { get; }

        // PORTED_RVA: 0x5e354e0
        public string NotificationSprite { get; }

        // PORTED_RVA: 0x5e354e8
        public List<KeyValuePair<string, int>> Paints { get; }

        // PORTED_RVA: 0x5e354f0
        public string TextureKey { get; }

        // PORTED_RVA: 0x5e354f8
        public int RareNumber { get; }

        // PORTED_RVA: 0x5e35500
        public string Name { get; }

        // PORTED_RVA: 0x5e35508
        public string PaintDescription { get; }

        // PORTED_RVA: 0x5e35510
        public string ShortName { get; }

        // PORTED_RVA: 0x5e35518
        public string ViewKey { get; }

        // PORTED_RVA: 0x5e35520
        public string SoundSet { get; }

        // PORTED_RVA: 0x5e35528
        public string StaticPrefabAddressables { get; }

        // PORTED_RVA: 0x5e35530
        public string DynamicPrefabAddressables { get; }

        // PORTED_RVA: 0x5e35538
        public string PreviewPrefabAddressables { get; }

        // PORTED_RVA: 0x5e35540
        public string NotificationMessage { get; }

        // PORTED_RVA: 0x5e35548
        public bool AutoNotification { get; }

        // PORTED_RVA: 0x5e35550
        public float GetOnBikeDistance { get; }

        // PORTED_RVA: 0x5e35558
        public float TooltipPreviewScale { get; }

        // PORTED_RVA: 0x5e35560
        public bool IsScaleInPaintDialog { get; }

        // PORTED_RVA: 0x5e35568
        public PaintPatternView(IDictionary<string, object> node)
            : base(node.GetString("name", string.Empty), node)
        {
            Paints = new List<KeyValuePair<string, int>>();
            foreach (IDictionary<string, object> paintNode in node.GetNodeList("paints"))
            {
                Paints.Add(new KeyValuePair<string, int>(paintNode.GetString("paint_id", string.Empty), paintNode.GetInt("count", 0)));
            }
            TextureKey = node.GetString("texture_key", string.Empty);
            Icon = node.GetString("icon", string.Empty);
            NotificationSprite = node.GetString("notification_sprite", string.Empty);
            Name = node.GetString("name", string.Empty);
            RareNumber = node.GetInt("rare_number", 0);
            PaintDescription = node.GetString("description", string.Empty);
            ViewKey = node.GetString("view_key", string.Empty);
            ShortName = node.GetString("short_name", string.Empty);
            SoundSet = node.GetString("sound_set", "motorcycle_sounds");
            StaticPrefabAddressables = node.GetString("static_prefab_addressables", string.Empty);
            DynamicPrefabAddressables = node.GetString("dynamic_prefab_addressables", string.Empty);
            PreviewPrefabAddressables = node.GetString("preview_prefab_addressables", string.Empty);
            ShowRequirement = BuildTypedDescription<IRequirement>(node.TryGetNode("show_requirement"));
            AutoNotification = node.GetBool("auto_notification", true);
            NotificationMessage = node.GetString("notification_message", "ui_reward_notify_new_bike_skin_label");
            if (node.ContainsKey("get_on_bike_directions"))
            {
                GetOnBikeDirections.Clear();
                foreach (string direction in node.GetStringList("get_on_bike_directions"))
                {
                    GetOnBikeDirections.Add(GetDirection(direction));
                }
            }
            GetOnBikeDistance = node.GetFloat("get_on_bike_distance", 0.6f);
            TooltipPreviewScale = node.GetFloat("tooltip_preview_scale", 1f);
            IsScaleInPaintDialog = node.GetBool("is_scale_in_paint_dialog", false);
        }

        // PORTED_RVA: 0x5e36190
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5e360ac
        private Vector3 GetDirection(string direction)
        {
            return direction.Equals("right") ? Vector3.right : Vector3.left;
        }
    }
}
