using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class RewardInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly IReward _reward;

        public RewardInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            _reward = FactoryManager.Factory.Build<IReward>(
                rewardNode.GetString("type", "empty"),
                new object[] { rewardNode });
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", player);
            arguments.AddEntity("character", character);
            arguments.AddEntity("location", location);
            _reward.Award(player, arguments);
        }
    }
}
