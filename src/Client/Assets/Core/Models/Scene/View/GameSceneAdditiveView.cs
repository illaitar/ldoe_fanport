// PORTED_CLASS: Assets.Core.Models.Scene.View.GameSceneAdditiveView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Scene.View
{
    public class GameSceneAdditiveView : GameSceneView
    {
        // PORTED_RVA: 0x5c09d2c
        public Dictionary<string, string> Scenes { get; private set; }

        // PORTED_RVA: 0x5c09d3c
        public string PreloadDialogsId { get; }

        // PORTED_RVA: 0x5c09d44
        public GameSceneAdditiveView(string id, IDictionary<string, object> node) : base(id, node)
        {
            Scenes = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in (IDictionary<string, object>)node["scenes"])
            {
                Scenes.Add(pair.Key, pair.Value.ToString());
            }
            PreloadDialogsId = node.GetString("preload_dialogs_id", "");
        }
    }
}
