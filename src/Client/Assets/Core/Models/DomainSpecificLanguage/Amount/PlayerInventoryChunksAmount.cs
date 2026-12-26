// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerInventoryChunksAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerInventoryChunksAmount : Amount
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x47dee1c
        public PlayerInventoryChunksAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", string.Empty);
        }

        // PORTED_RVA: 0x47deeac
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.PlayerInventories.Get(_inventory).InventoryParts.Count;
        }
    }
}
