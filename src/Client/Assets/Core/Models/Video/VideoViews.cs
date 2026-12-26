// PORTED_CLASS: Assets.Core.Models.Video.VideoViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Video
{
    public class VideoViews : DebugDictionary<string, VideoViewDescription>
    {
        // PORTED_RVA: 0x5b7bdc0
        public VideoViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> kvp in descrNode)
            {
                Add(kvp.Key, new VideoViewDescription(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }
        }
    }
}
