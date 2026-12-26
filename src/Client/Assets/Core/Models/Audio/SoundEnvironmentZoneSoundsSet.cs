// PORTED_CLASS: Assets.Core.Models.Audio.SoundEnvironmentZoneSoundsSet
using System.Collections.Generic;
using Assets.Core.Models.Avatar.View;
using Extensions;

namespace Assets.Core.Models.Audio
{
    public class SoundEnvironmentZoneSoundsSet : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5f431d0
        public StepSoundView StepSoundView { get; }

        // PORTED_RVA: 0x5f430ec
        public SoundEnvironmentZoneSoundsSet(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            StepSoundView = new StepSoundView(descrNode.GetStringList("step_sound"), descrNode.GetStringList("run_sound"));
        }
    }
}
