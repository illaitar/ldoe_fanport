// PORTED_CLASS: Assets.Core.Models.Audio.AudioViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Audio
{
    public class AudioViews : DebugDictionary<string, AudioView>
    {
        // PORTED_RVA: 0x5f42954
        public AudioViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                Add(pair.Key, new AudioView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
