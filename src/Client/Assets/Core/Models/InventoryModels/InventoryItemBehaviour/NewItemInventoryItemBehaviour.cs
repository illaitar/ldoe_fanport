// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryItemBehaviour.NewItemInventoryItemBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class NewItemInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly string _item;
        private readonly IDictionary<string, object> _data;

        // PORTED_RVA: 0x5db270c
        public NewItemInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _item = descrNode.GetString("item", "");
            _data = descrNode.TryGetNode("data");
        }

        // PORTED_RVA: 0x5db27d4
        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            IInventories characterInventories = character.Inventories;
            InventoryStackDescription stackDescr = player.References.InventoryStacks[_item];
            IInventoryStack newStack = FactoryManager.Instance.Build<IInventoryStack>(stackDescr.Type, _item, stackDescr, _data);
            InventoriesAddInfo addInfo = inventories.Add(newStack);
            if (characterInventories != inventories && !addInfo.Added)
            {
                characterInventories.Add(newStack);
            }
            NewInventoryStackAnalyticsDescription analytics = stack.GetDescription().NewInventoryStackAnalytics;
            if (analytics != null)
            {
                Dictionary<string, object> additionalFields = null;
                if (analytics.SendAmount)
                {
                    additionalFields = new Dictionary<string, object>();
                    additionalFields.Add("value_1", _data.GetInt("amount", 1));
                }
                player.Context.AnalyticsManager.CustomTrack(true, true, analytics.Category, analytics.Action, stack.Id, analytics.Value, _item, additionalFields);
            }
        }
    }
}
