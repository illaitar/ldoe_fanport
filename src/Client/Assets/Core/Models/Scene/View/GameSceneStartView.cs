// PORTED_CLASS: Assets.Core.Models.Scene.View.GameSceneStartView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Scene.View
{
    public class GameSceneStartView : GameSceneView
    {
        // PORTED_RVA: 0x5c0a82c
        public List<string> PreloadDialogs { get; }

        // PORTED_RVA: 0x5c0a834
        public GameSceneStartView(string id, IDictionary<string, object> node) : base(id, node)
        {
            PreloadDialogs = node.GetStringList("preload_dialogs");
        }
    }
}
