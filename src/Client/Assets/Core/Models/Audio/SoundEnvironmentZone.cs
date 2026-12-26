// PORTED_CLASS: Assets.Core.Models.Audio.SoundEnvironmentZone
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Audio
{
    public class SoundEnvironmentZone : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5f42cdc
        public DebugDictionary<string, SoundEnvironmentZoneSoundsSet> SoundsSets { get; }

        // PORTED_RVA: 0x5f42ce4
        public SoundEnvironmentZone(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            SoundsSets = new DebugDictionary<string, SoundEnvironmentZoneSoundsSet>();
            foreach (string key in descrNode.Keys)
            {
                SoundsSets.Add(key, new SoundEnvironmentZoneSoundsSet(key, descrNode.TryGetNode(key)));
            }
        }
    }
}
