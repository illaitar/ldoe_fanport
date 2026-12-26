// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerInventoryRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.PlayerInventories;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerInventoryRequirement : Requirement
    {
        private readonly Dictionary<string, IntPrivate> _stacks;
        private readonly string _inventory;

        // PORTED_RVA: 0x476eab4
        public string Inventory => _inventory;

        // PORTED_RVA: 0x476e61c
        public PlayerInventoryRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _stacks = new Dictionary<string, IntPrivate>();
            IDictionary<string, object> stacksNode = descrNode.GetNode("stacks");
            foreach (string key in stacksNode.Keys)
            {
                _stacks.Add(key, new IntPrivate(stacksNode.GetInt(key, 0)));
            }
        }

        // PORTED_RVA: 0x476eabc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            foreach (KeyValuePair<string, IntPrivate> pair in _stacks)
            {
                if (inventories.GetStackAmount(pair.Key) < pair.Value.GetValue())
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x476ed90
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool exists = references.PlayerInventoryDescriptions.ContainsKey(_inventory);
            if (!exists)
            {
                logFunc(this, "There is no " + _inventory + " player inventory");
            }
            return exists;
        }
    }
}
