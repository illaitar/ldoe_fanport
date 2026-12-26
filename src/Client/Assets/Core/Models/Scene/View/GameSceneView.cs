// PORTED_CLASS: Assets.Core.Models.Scene.View.GameSceneView
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Scene.View
{
    public class GameSceneView : TypedDescription
    {
        // PORTED_RVA: 0x5c0a8b0
        public SceneInfo MainScene { get; }

        // PORTED_RVA: 0x5c0a8b8
        public string SceneUnloadResolverId { get; }

        // PORTED_RVA: 0x5c0a1e8
        public GameSceneView(string id, IDictionary<string, object> node) : base(id, node)
        {
            MainScene = new SceneInfo(node.GetString("name", ""), node.GetString("controller_name", ""));
            SceneUnloadResolverId = node.GetString("resolver_id", "");
        }

        // PORTED_RVA: 0x5c0a904
        private void DebugAddressables()
        {
        }
    }
}
