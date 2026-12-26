// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ObjectActionEntry
using System.Collections.Generic;
using Extensions;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public sealed class ObjectActionEntry
    {
        // PORTED_RVA: 0x44e7cb0
        public string Id { get; }

        // PORTED_RVA: 0x44e7cb8
        public ObjectActionMode Mode { get; }

        // PORTED_RVA: 0x44e7cc0
        public float Duration { get; }

        // PORTED_RVA: 0x44e7cc8
        public string AnimationId { get; }

        // PORTED_RVA: 0x44e7cd0
        public string Sound { get; }

        // PORTED_RVA: 0x44e7cd8
        public List<string> AvailableIn { get; }

        // PORTED_RVA: 0x44e7ce0
        public string ThenState { get; }

        // PORTED_RVA: 0x44e7ce8
        public ObjectActionEntry(IDictionary<string, object> data)
        {
            Id = data.GetString("id", string.Empty);
            Mode = data.GetEnum<ObjectActionMode>("mode").GetValueOrDefault();
            Duration = data.GetFloat("duration", 2.5f);
            AnimationId = data.GetString("animation_id", "ActionUseContainer");
            Sound = data.GetString("sound", string.Empty);
            AvailableIn = data.GetStringList("available_in");
            ThenState = data.GetString("then_state", string.Empty);
        }
    }
}
