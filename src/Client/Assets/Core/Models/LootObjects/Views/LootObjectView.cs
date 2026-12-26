// PORTED_CLASS: Assets.Core.Models.LootObjects.Views.LootObjectView
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LootObjects.Views
{
    public class LootObjectView : TypedDescription
    {
        private const string DefaultTitleIcon = "UI/Icon_loot";
        private const float DefaultLootProgressBarScale = 0.75f;
        // PORTED_RVA: 0x5cd23d4
        private static readonly Vector3 DefaultLootProgressBarOffset = new Vector3(0f, 70f, 0f);

        public string TitleName { get; }
        public string TitleIcon { get; }
        public List<string> Prefabs { get; }
        public List<string> Addressables { get; }
        public List<string> LootSounds { get; }
        public List<string> UnlockSounds { get; }
        public Vector2 RotationRandom { get; }
        public float TranslateRandom { get; }
        public float LootProgressBarScale { get; }
        public Vector3 LootProgressBarOffset { get; }
        public Dictionary<string, string> MinimapMeshes { get; }
        public int OverridenLockCountForOpenGo { get; }

        // PORTED_RVA: 0x5cd1d2c
        public LootObjectView(string id, IDictionary<string, object> node) : base(id, node)
        {
            TitleName = node.GetString("title_name", "");
            TitleIcon = node.GetString("title_icon", DefaultTitleIcon);
            Prefabs = node.GetStringList("prefabs");
            Addressables = node.GetStringList("addressables");
            LootSounds = node.GetStringList("loot_sounds");
            UnlockSounds = node.GetStringList("unlock_sounds");
            RotationRandom = node.GetVector2("rotation_random", default);
            TranslateRandom = node.GetFloat("translate_random", 0f);
            LootProgressBarScale = node.GetFloat("loot_progress_bar_scale", DefaultLootProgressBarScale);
            LootProgressBarOffset = node.GetVector3("loot_progress_bar_offset", DefaultLootProgressBarOffset);
            OverridenLockCountForOpenGo = node.GetInt("overriden_lock_count_for_open_go", -1);
            IDictionary<string, object> minimapNode = node.TryGetNode("minimap_meshes");
            MinimapMeshes = new Dictionary<string, string>(minimapNode.Count);
            foreach (KeyValuePair<string, object> pair in minimapNode)
            {
                MinimapMeshes[pair.Key] = pair.Value.ToString();
            }
        }

        // PORTED_RVA: 0x5cd23d0
        private void DebugAddressables()
        {
        }
    }
}
