// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationRecipeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions
{
    public class ZombieExplorationRecipeDescription : global::Assets.Core.Models.Description.Description
    {
        public int Max { get; }
        public int Percent { get; }
        public bool Shop { get; }

        // PORTED_RVA: 0x5b713f8
        public ZombieExplorationRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Max = descrNode.GetInt("max", 0);
            Percent = descrNode.GetInt("percent", 0);
            Shop = descrNode.GetBool("shop", false);
        }
    }
}
