// PORTED_CLASS: Assets.Core.Models.Minigames.Views.MinigameViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Minigames.Views
{
    public class MinigameViewDescription : TypedDescription
    {
        // PORTED_RVA: 0x5cce0a8
        public MinigameViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
