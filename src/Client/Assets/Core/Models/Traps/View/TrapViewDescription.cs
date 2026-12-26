// PORTED_CLASS: Assets.Core.Models.Traps.View.TrapViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Traps.View
{
    public class TrapViewDescription : global::Assets.Core.Models.Description.Description
    {
        private string _soundId;

        // PORTED_RVA: 0x5b81018
        public string SoundId => _soundId;

        // PORTED_RVA: 0x5b80f78
        public TrapViewDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _soundId = descrNode.GetString("sound", "");
        }
    }
}
