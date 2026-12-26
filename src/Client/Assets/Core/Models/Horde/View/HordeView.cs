// PORTED_CLASS: Assets.Core.Models.Horde.View.HordeView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Horde.View
{
    public class HordeView
    {
        // PORTED_RVA: 0x5dc1f34
        public string Id { get; private set; }

        // PORTED_RVA: 0x5dc1f44
        public bool IsHuman { get; private set; }

        // PORTED_RVA: 0x5dc1f54
        public HordeView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            IsHuman = descrNode.GetBool("is_human");
        }
    }
}
