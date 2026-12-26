// PORTED_CLASS: Assets.Core.Models.DecorObjects.Views.FarmBarnGateView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DecorObjects.Views
{
    public sealed class FarmBarnGateView : LocationDecorObjectView
    {
        public string OpenTriggerId { get; }
        public string SoundDoubleHit { get; }

        // PORTED_RVA: 0x5e222d8
        public FarmBarnGateView(string id, IDictionary<string, object> node) : base(id, node)
        {
            OpenTriggerId = node.GetString("open_trigger_id", "");
            SoundDoubleHit = node.GetString("sound_double_hit", "");
        }
    }
}
