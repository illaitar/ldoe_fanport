// PORTED_CLASS: Assets.Core.Models.Content.ContentView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Content
{
    public class ContentView
    {
        public string Name { get; }
        public string Description { get; }
        public string Prefab { get; }
        public string VideoView { get; }
        public string Sprite { get; }
        public string Sound { get; }
        public float Alpha { get; }
        public IDictionary<string, object> ParamsNode { get; private set; }

        // PORTED_RVA: 0x5e339f0
        public ContentView(IDictionary<string, object> node)
        {
            Name = node.GetString("name", string.Empty);
            Description = node.GetString("description", string.Empty);
            Prefab = node.GetString("prefab", string.Empty);
            Sprite = node.GetString("sprite", string.Empty);
            VideoView = node.GetString("video_view", string.Empty);
            Sound = node.GetString("sound", string.Empty);
            Alpha = node.GetFloat("alpha", 1f);
            ParamsNode = RawNodeDetacher.DetachRawNode(node.TryGetNode("params"));
        }
    }
}
