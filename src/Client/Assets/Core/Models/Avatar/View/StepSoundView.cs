// PORTED_CLASS: Assets.Core.Models.Avatar.View.StepSoundView
using System.Collections.Generic;

namespace Assets.Core.Models.Avatar.View
{
    public class StepSoundView
    {
        // PORTED_RVA: 0x5f417b0
        public List<string> Step { get; private set; }

        // PORTED_RVA: 0x5f417c0
        public List<string> Run { get; private set; }

        // PORTED_RVA: 0x5f417d0
        public StepSoundView(List<string> step, List<string> run)
        {
            Step = step;
            Run = run;
        }
    }
}
