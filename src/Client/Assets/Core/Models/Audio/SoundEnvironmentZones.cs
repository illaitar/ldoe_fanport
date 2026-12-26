// PORTED_CLASS: Assets.Core.Models.Audio.SoundEnvironmentZones
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Audio
{
    public class SoundEnvironmentZones : DebugDictionary<int, SoundEnvironmentZone>
    {
        // PORTED_RVA: 0x5f431d8
        public Dictionary<string, SoundEnvironmentZone> NamesCache { get; }

        // PORTED_RVA: 0x5f431e0
        public SoundEnvironmentZones(IDictionary<string, object> descrNode)
        {
            NamesCache = new Dictionary<string, SoundEnvironmentZone>();
            int index = 0;
            while (descrNode.ContainsKey(index.ToString()))
            {
                string name = descrNode.GetString(index.ToString(), "");
                SoundEnvironmentZone zone = new SoundEnvironmentZone(name, descrNode.GetNode(name));
                NamesCache.Add(name, zone);
                Add(index, zone);
                index++;
            }
        }
    }
}
