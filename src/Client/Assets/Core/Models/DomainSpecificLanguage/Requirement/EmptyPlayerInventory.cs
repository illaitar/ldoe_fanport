// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EmptyPlayerInventory
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerInventories;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EmptyPlayerInventory : Requirement
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x475a95c
        public string Inventory => _inventory;

        // PORTED_RVA: 0x475a964
        public EmptyPlayerInventory(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
        }

        // PORTED_RVA: 0x475aa18
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory).IsEmpty();
        }

        // PORTED_RVA: 0x475ab7c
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
