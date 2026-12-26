// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.GatheringToolDurabilityPrice
using System.Collections.Generic;
using Assets.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class GatheringToolDurabilityPrice : Price
    {
        private readonly string _toolTag;

        // PORTED_RVA: 0x4508520
        public GatheringToolDurabilityPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _toolTag = descrNode.GetString("tool_tag");
        }

        // PORTED_RVA: 0x45085ac
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return FindStack(GetPlayerCharacter(entity), _toolTag) != null;
        }

        // PORTED_RVA: 0x4508af4
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IDurabilityInventoryStack durabilityInventoryStack = FindStack(GetPlayerCharacter(entity), _toolTag);
            GatheringItemDescription gatheringItemDescription = References.Instance.Items.Get<GatheringItemDescription>(durabilityInventoryStack.Id);
            durabilityInventoryStack.ChangeDurability(-gatheringItemDescription.ToolDescription.DurabilityPrice);
            return new PaymentResult(true);
        }

        // PORTED_RVA: 0x45085d4
        private CharacterModel GetPlayerCharacter(IEntity entity)
        {
            return entity.Get<CharacterModel>("character");
        }

        // PORTED_RVA: 0x45086a4
        private IDurabilityInventoryStack FindStack(CharacterModel playerCharacter, string tag)
        {
            IEnumerable<IDurabilityInventoryStack> stacksByTag = playerCharacter.Inventories.GetStacksByTag<IDurabilityInventoryStack>(tag);
            IEnumerable<IDurabilityInventoryStack> stacksByTag2 = playerCharacter.Equip.GetStacksByTag<IDurabilityInventoryStack>(tag);
            foreach (IDurabilityInventoryStack item in new MergeEnumerable<IDurabilityInventoryStack>(stacksByTag2, stacksByTag))
            {
                if (item.Durability > 0)
                {
                    return item;
                }
            }

            return null;
        }
    }
}
