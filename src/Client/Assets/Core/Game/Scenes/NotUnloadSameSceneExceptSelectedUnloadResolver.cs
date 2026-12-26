// PORTED_CLASS: Assets.Core.Game.Scenes.NotUnloadSameSceneExceptSelectedUnloadResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Scene;
using Assets.Core.Models.Scene.View;
using Extensions;

namespace Assets.Core.Game.Scenes
{
    public class NotUnloadSameSceneExceptSelectedUnloadResolver : SceneUnloadResolver
    {
        private readonly HashSet<string> _alwaysUnloadSceneIds;

        // PORTED_RVA: 0x4827a04
        public NotUnloadSameSceneExceptSelectedUnloadResolver(string id, IDictionary<string, object> node)
            : base(id, node)
        {
            _alwaysUnloadSceneIds = node.GetHashSetString("always_unload_scene_ids");
        }

        // PORTED_RVA: 0x4827a8c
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

            if (prevScene.View is GameSceneAdditiveView additiveView)
            {
                foreach (string id in _alwaysUnloadSceneIds)
                {
                    unloadSceneIds.Add(additiveView.Scenes[id]);
                }
            }

            unloadSceneIds.Add(prevScene.View.MainScene.Name);
            return unloadSceneIds;
        }
    }
}
