// PORTED_CLASS: Assets.Core.Models.Minigames.FishingWithChestMinigameDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Minigames
{
    public class FishingWithChestMinigameDescription : FishingMinigameDescription
    {
        public IAmount ChestPosition { get; private set; }
        public IAmount ChestOpenTime { get; private set; }
        public IAmount ChestShowHealth { get; private set; }
        public IAmount ChestTimeShow { get; private set; }

        // PORTED_RVA: 0x5ccd69c
        public FishingWithChestMinigameDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ChestPosition = BuildTypedDescription<IAmount>(descrNode.GetValue("chest_position", 0.5f));
            ChestOpenTime = BuildTypedDescription<IAmount>(descrNode.GetValue("chest_open_time", 3f));
            ChestShowHealth = BuildTypedDescription<IAmount>(descrNode.GetValue("chest_show_health", 1));
            ChestTimeShow = BuildTypedDescription<IAmount>(descrNode.GetValue("chest_time_show", 2));
        }
    }
}
