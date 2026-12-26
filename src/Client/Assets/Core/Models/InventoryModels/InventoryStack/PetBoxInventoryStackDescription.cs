// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.PetBoxInventoryStackDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class PetBoxInventoryStackDescription : InventoryStackDescription
    {
        // PORTED_RVA: 0x5d80794, 0x5d8079c
        public string Stack { get; private set; }

        // PORTED_RVA: 0x5d807a4, 0x5d807ac
        public IAmount GenderAmount { get; private set; }

        // PORTED_RVA: 0x5d807b4, 0x5d807bc
        public IAmount RankAmount { get; private set; }

        // PORTED_RVA: 0x5d807c4, 0x5d807cc
        public IAmount MaxRankAmount { get; private set; }

        // PORTED_RVA: 0x5d807d4, 0x5d807dc
        public IReward Reward { get; private set; }

        // PORTED_RVA: 0x5d807e4
        public PetBoxInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stack = descrNode.GetString("stack", "");
            GenderAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("gender_amount"));
            RankAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("rank_amount"));
            MaxRankAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("max_rank_amount"));
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
        }
    }
}
