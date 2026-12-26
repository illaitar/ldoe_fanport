// PORTED_CLASS: Assets.Core.Game.Scenes.SimpleSceneUnloadResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Scene;

namespace Assets.Core.Game.Scenes
{
    public class SimpleSceneUnloadResolver : SceneUnloadResolver
    {
        // PORTED_RVA: 0x482a044
        public SimpleSceneUnloadResolver(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x482a04c
        public override ICollection<string> GetUnloadSceneIds(GameSceneModelBase prevScene, GameSceneModelBase newScene)
        {
            return prevScene.SceneModelIDs;
        }
    }
}
