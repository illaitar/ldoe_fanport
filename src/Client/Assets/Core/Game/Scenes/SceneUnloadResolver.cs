// PORTED_CLASS: Assets.Core.Game.Scenes.SceneUnloadResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Scene;

namespace Assets.Core.Game.Scenes
{
    public abstract class SceneUnloadResolver : TypedDescription
    {
        // PORTED_RVA: 0x4827a84
        protected SceneUnloadResolver(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        public abstract ICollection<string> GetUnloadSceneIds(GameSceneModelBase prevScene, GameSceneModelBase newScene);
    }
}
