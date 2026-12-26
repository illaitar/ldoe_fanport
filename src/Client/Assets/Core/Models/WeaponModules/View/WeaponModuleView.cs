// PORTED_CLASS: Assets.Core.Models.WeaponModules.View.WeaponModuleView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.WeaponModules.View
{
    public class WeaponModuleView
    {
        public string Icon { get; }
        public string VideoView { get; }
        public string BlueprintIcon { get; }
        public string Caption { get; }
        public string Description { get; }
        public string ModuleDescription { get; }
        public string LockedDescription { get; }
        public string PlayerCollectionId { get; }
        public string CompleteCollectionFailTerm { get; }
        public string Rarity { get; }
        public string CustomHitSound { get; private set; }
        public string CustomHitEmptySound { get; private set; }
        public bool HasPerk { get; private set; }
        public bool AvoidToDraw { get; private set; }
        public bool AvoidToShop { get; private set; }
        public Dictionary<string, string> Stats { get; private set; }

        // PORTED_RVA: 0x5b77878
        public WeaponModuleView(IDictionary<string, object> node)
        {
            AvoidToDraw = node.GetBool("avoid_to_draw");
            AvoidToShop = node.GetBool("avoid_to_shop");
            Rarity = node.GetString("rarity");
            Icon = node.GetString("icon");
            VideoView = node.GetString("video_view");
            BlueprintIcon = node.GetString("blueprint_icon");
            Caption = node.GetString("caption");
            Description = node.GetString("description");
            ModuleDescription = node.GetString("module_description");
            LockedDescription = node.GetString("locked_description");
            PlayerCollectionId = node.GetString("player_collection_id");
            CompleteCollectionFailTerm = node.GetString("complete_collection_fail_term", "sync_error_reload_description");
            CustomHitSound = node.GetString("custom_hit_sound");
            CustomHitEmptySound = node.GetString("custom_hit_empty_sound");
            HasPerk = node.GetBool("has_perk");
            Stats = new Dictionary<string, string>();
            IDictionary<string, object> statsNode = node.TryGetNode("stats");
            foreach (KeyValuePair<string, object> pair in statsNode)
            {
                Stats.Add(pair.Key, statsNode.GetString(pair.Key));
            }
        }
    }
}
