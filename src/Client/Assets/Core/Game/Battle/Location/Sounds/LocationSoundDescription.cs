// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.LocationSoundDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds
{
    public class LocationSoundDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Location.Sounds.SoundTriggerViewDescription> Triggers;

        // PORTED_RVA: 0x4ac410c
        public LocationSoundDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Triggers = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Location.Sounds.SoundTriggerViewDescription>();
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kvp in descrNode)
            {
                Triggers.Add(kvp.Key, new global::Assets.Core.Game.Battle.Location.Sounds.SoundTriggerViewDescription(kvp.Key, (global::System.Collections.Generic.IDictionary<string, object>)kvp.Value));
            }
        }
    }
}
