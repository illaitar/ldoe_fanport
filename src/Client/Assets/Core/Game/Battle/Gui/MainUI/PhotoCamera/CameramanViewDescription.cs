// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.CameramanViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera
{
    public class CameramanViewDescription
    {
        public readonly global::System.Collections.Generic.List<global::System.Tuple<string, int>> Emotions;

        // PORTED_RVA: 0x4ccff2c
        public CameramanViewDescription(global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            var emotionsNode = initNode.GetNodeList("emotions");
            Emotions = new global::System.Collections.Generic.List<global::System.Tuple<string, int>>(emotionsNode.Count);
            foreach (var emotionNode in emotionsNode)
            {
                string sprite = emotionNode.GetString("sprite", "");
                int animationIndex = emotionNode.GetInt("animation_index", 0);
                Emotions.Add(new global::System.Tuple<string, int>(sprite, animationIndex));
            }
        }
    }
}
