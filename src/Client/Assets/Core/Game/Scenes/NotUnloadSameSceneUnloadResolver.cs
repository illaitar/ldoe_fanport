// PORTED_CLASS: Assets.Core.Game.Scenes.NotUnloadSameSceneUnloadResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Scene;

namespace Assets.Core.Game.Scenes
{
    public class NotUnloadSameSceneUnloadResolver : SceneUnloadResolver
    {
        // PORTED_RVA: 0x4827e5c
        public NotUnloadSameSceneUnloadResolver(string id, IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x4827e64
        public override ICollection<string> GetUnloadSceneIds(GameSceneModelBase prevScene, GameSceneModelBase newScene)
        {
            if (newScene == null)
            {
                return prevScene.SceneModelIDs;
            }

            HashSet<string> unloadSceneIds = new HashSet<string>();
            foreach (string id in prevScene.SceneModelIDs)
            {
                if (!newScene.SceneModelIDs.Contains(id))
                {
                    unloadSceneIds.Add(id);
                }
            }

            unloadSceneIds.Add(prevScene.View.MainScene.Name);
            return unloadSceneIds;
        }
    }
}
