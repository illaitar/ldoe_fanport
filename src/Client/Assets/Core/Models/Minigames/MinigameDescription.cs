// PORTED_CLASS: Assets.Core.Models.Minigames.MinigameDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Minigames
{
    public abstract class MinigameDescription : TypedDescription
    {
        // PORTED_RVA: 0x5ccce54
        protected MinigameDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
